using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Integrations;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Postojeća Google veza prijavljenog korisnika (PLAN 11.4, D57): čitanje stanja i odspajanje.
/// Odspajanje opoziva token kod Googlea kao "najbolji pokušaj" — veza se briše i kad opoziv ne
/// uspije, jer korisnik ne smije ostati zaglavljen s vezom koju ne može ukloniti.
/// </summary>
public sealed class GoogleConnectionStatusService(
    AppDbContext db,
    IGoogleOAuthClient google,
    GoogleTokenProtector tokenProtector,
    IOptions<GoogleOptions> options,
    ILogger<GoogleConnectionStatusService> logger)
{
    public async Task<GoogleConnectionResponse> GetStatusAsync(string userId, CancellationToken cancellationToken)
    {
        var connection = await db.GoogleCalendarConnections.AsNoTracking()
            .SingleOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        var configured = options.Value.IsConfigured;

        return connection is null
            ? new GoogleConnectionResponse(GoogleConnectionState.NotConnected, null, null, configured)
            : new GoogleConnectionResponse(
                connection.Status == GoogleConnectionStatus.Connected
                    ? GoogleConnectionState.Connected
                    : GoogleConnectionState.NeedsReconnect,
                connection.GoogleEmail,
                connection.ConnectedAtUtc,
                configured);
    }

    /// <summary>Opoziva token kod Googlea (ako može) i briše vezu. Bez veze ne radi ništa (idempotentno).</summary>
    public async Task DisconnectAsync(string userId, CancellationToken cancellationToken)
    {
        var connection = await db.GoogleCalendarConnections
            .SingleOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        if (connection is null)
        {
            return;
        }

        // Prvo opoziv, pa brisanje: ako brisanje u bazi ne uspije, ponovni pokušaj opet opoziva
        // (već opozvan token Google tiho prihvaća), a token nikad ne ostane bez zapisa kod nas.
        await TryRevokeAsync(connection.EncryptedRefreshToken, cancellationToken);

        db.GoogleCalendarConnections.Remove(connection);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Istodobno odspajanje (npr. dvostruki klik) je zapis već obrisalo — cilj je postignut.
        }
    }

    private async Task TryRevokeAsync(string encryptedRefreshToken, CancellationToken cancellationToken)
    {
        string refreshToken;
        try
        {
            refreshToken = tokenProtector.Unprotect(encryptedRefreshToken);
        }
        catch (CryptographicException ex)
        {
            // Npr. izgubljeni ključevi Data Protectiona: token se ne može ni opozvati ni koristiti.
            logger.LogWarning(ex, "Refresh token se ne može dešifrirati; veza se briše bez opoziva.");
            return;
        }

        if (!options.Value.IsConfigured)
        {
            logger.LogWarning("Google nije konfiguriran; veza se briše bez opoziva.");
            return;
        }

        try
        {
            await google.RevokeAsync(refreshToken, cancellationToken);
        }
        // Najbolji pokušaj (D57): bilo koja greška opoziva (Google nedostupan, ali i neočekivan odgovor,
        // npr. HTML stranica umjesto JSON-a) ne smije spriječiti brisanje. Propušta se samo prekid
        // od strane klijenta (zatvorio preglednik) — tada se ni brisanje ne radi.
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Opoziv tokena kod Googlea nije uspio; veza se svejedno briše.");
        }
    }
}
