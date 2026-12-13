using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Povezivanje s Google Calendarom (PLAN 11.4, D56): početak toka (adresa + kolačić sa state-om)
/// i callback (provjera state-a, zamjena koda, provjera dozvole, spremanje enkriptiranog
/// refresh tokena). Ponovno povezivanje zamjenjuje postojeću vezu.
/// </summary>
public sealed class GoogleConnectionService(
    AppDbContext db,
    IGoogleOAuthClient google,
    GoogleOAuthState oauthState,
    GoogleTokenProtector tokenProtector,
    IOptions<GoogleOptions> options,
    TimeProvider timeProvider,
    ILogger<GoogleConnectionService> logger)
{
    /// <summary>ClientId, ClientSecret i RedirectUri postavljeni (11.3); inače se tok ne pokreće.</summary>
    public bool IsConfigured => options.Value.IsConfigured;

    public GoogleConnectStart StartConnect(string userId)
    {
        var state = GoogleOAuthState.CreateState();
        var expiresAt = timeProvider.GetUtcNow() + GoogleOAuthState.Lifetime;
        return new GoogleConnectStart(
            google.BuildAuthorizationUrl(state), oauthState.CreateCookie(userId, state, expiresAt), expiresAt);
    }

    public async Task<GoogleConnectOutcome> CompleteConnectAsync(
        string userId, GoogleCallback callback, CancellationToken cancellationToken)
    {
        if (!oauthState.IsValid(callback.StateCookie, userId, callback.State))
        {
            // Sigurnosni događaj; zapisuje se samo je li što stiglo, nikad same vrijednosti.
            logger.LogWarning(
                "OAuth state ne odgovara: kolačić stigao = {HasCookie}, state u adresi stigao = {HasState}.",
                !string.IsNullOrEmpty(callback.StateCookie), !string.IsNullOrEmpty(callback.State));
            return GoogleConnectOutcome.Error;
        }
        if (callback.Error is not null)
        {
            // access_denied = korisnik je kliknuo "Odustani"; ostalo je greška toka. Google šalje kratak kod
            // (npr. server_error), ali parametar je u adresi i korisnik ga može promijeniti, pa se u log
            // zapisuje skraćen — bez njega se ne bi vidjelo zašto je ishod "error".
            if (callback.Error == "access_denied")
            {
                return GoogleConnectOutcome.Denied;
            }
            logger.LogWarning("Google vratio grešku u callbacku: {Error}.", Shorten(callback.Error));
            return GoogleConnectOutcome.Error;
        }
        if (string.IsNullOrEmpty(callback.Code))
        {
            return GoogleConnectOutcome.Error;
        }

        try
        {
            var token = await google.ExchangeCodeAsync(callback.Code, cancellationToken);
            if (!token.GrantsCalendarRead)
            {
                return GoogleConnectOutcome.Denied; // dozvola za kalendar odznačena na Googleovu ekranu
            }
            if (string.IsNullOrEmpty(token.RefreshToken))
            {
                // Uz prompt=consent ne bi se smjelo dogoditi; bez refresh tokena veza ne bi radila ni sat.
                logger.LogWarning("Google nije izdao refresh token.");
                return GoogleConnectOutcome.Error;
            }

            var email = await google.GetAccountEmailAsync(token.AccessToken, cancellationToken);
            await SaveAsync(userId, email, tokenProtector.Protect(token.RefreshToken), cancellationToken);
            return GoogleConnectOutcome.Connected;
        }
        catch (GoogleCodeRejectedException ex)
        {
            logger.LogWarning(ex, "Google odbio zamjenu koda za token.");
            return GoogleConnectOutcome.Error;
        }
        catch (GoogleUnavailableException ex)
        {
            logger.LogWarning(ex, "Google nije odgovorio ispravno pri povezivanju.");
            return GoogleConnectOutcome.Unavailable;
        }
        catch (Exception ex) when (ex is DbUpdateException or DbException)
        {
            // Callback je navigacija preglednika: umjesto sirovog JSON-a (500) korisnik se vraća na
            // Postavke s ishodom "error" i može pokušati ponovno; uzrok je u logu.
            logger.LogError(ex, "Spremanje Google veze nije uspjelo.");
            return GoogleConnectOutcome.Error;
        }
    }

    private const int MaxLoggedErrorLength = 64;

    private static string Shorten(string value) =>
        value.Length <= MaxLoggedErrorLength ? value : value[..MaxLoggedErrorLength] + "…";

    private async Task SaveAsync(
        string userId, string email, string encryptedRefreshToken, CancellationToken cancellationToken)
    {
        try
        {
            await UpsertAsync(userId, email, encryptedRefreshToken, cancellationToken);
        }
        catch (DbUpdateException ex) when (MySqlErrors.IsDuplicateKey(ex))
        {
            // Dva istodobna callbacka istog korisnika: drugi je naišao na već upisanu vezu — sad je ažurira.
            db.ChangeTracker.Clear();
            await UpsertAsync(userId, email, encryptedRefreshToken, cancellationToken);
        }
    }

    private async Task UpsertAsync(
        string userId, string email, string encryptedRefreshToken, CancellationToken cancellationToken)
    {
        var connection = await db.GoogleCalendarConnections
            .SingleOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        if (connection is null)
        {
            connection = new GoogleCalendarConnection { UserId = userId };
            db.GoogleCalendarConnections.Add(connection);
        }

        connection.GoogleEmail = email;
        connection.EncryptedRefreshToken = encryptedRefreshToken;
        connection.Status = GoogleConnectionStatus.Connected;
        connection.ConnectedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
    }
}
