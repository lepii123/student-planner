using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Google izvor za GET /calendar (PLAN 11.2, 11.5, D58). Kalendar nikad ne pada zbog Googlea:
/// svaka greška daje stanje (needsReconnect / unavailable) i praznu listu, ostali izvori rade.
/// Događaji se pamte 5 min po korisniku, vezi, rasponu i zoni; "nedostupan" 1 min po korisniku i vezi.
/// </summary>
public sealed class GoogleCalendarSource(
    AppDbContext db,
    IGoogleEventsClient google,
    GoogleTokenProtector tokenProtector,
    IMemoryCache cache,
    TimeProvider timeProvider,
    ILogger<GoogleCalendarSource> logger)
{
    public static readonly TimeSpan EventsCacheDuration = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan UnavailableCacheDuration = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Stanje Google izvora i njegove stavke za lokalne datume [from, to) u zoni korisnika; uz "ok" i
    /// trenutak dohvata s Googlea (iz cachea ostaje izvorni trenutak, D65).
    /// </summary>
    public sealed record Result(
        GoogleSourceStatus Status, IReadOnlyList<CalendarItems.Entry> Entries, DateTime? FetchedAtUtc = null);

    /// <summary>Događaji u cacheu zajedno s trenutkom kad su dohvaćeni.</summary>
    private sealed record CachedEvents(IReadOnlyList<GoogleEvent> Events, DateTime FetchedAtUtc);

    public async Task<Result> GetAsync(
        string userId, DateOnly from, DateOnly to, TimeZoneInfo zone, CancellationToken cancellationToken)
    {
        var connection = await db.GoogleCalendarConnections.AsNoTracking()
            .SingleOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        if (connection is null)
        {
            return Empty(GoogleSourceStatus.NotConnected);
        }
        if (connection.Status == GoogleConnectionStatus.NeedsReconnect)
        {
            return Empty(GoogleSourceStatus.NeedsReconnect); // trajno do ponovnog povezivanja (D58)
        }

        // Ključevi uključuju vrijeme povezivanja: ponovno povezivanje (možda drugog računa) ne vidi stari cache.
        var unavailableKey = (Kind: "google-unavailable", userId, connection.ConnectedAtUtc);
        if (cache.TryGetValue(unavailableKey, out _))
        {
            return Empty(GoogleSourceStatus.Unavailable);
        }

        var eventsKey = (Kind: "google-events", userId, connection.ConnectedAtUtc, from, to, zone.Id);
        if (!cache.TryGetValue(eventsKey, out CachedEvents? cached) || cached is null)
        {
            // Dešifriranje odvojeno od poziva Googlea: samo nečitljiv zapis (npr. izgubljeni ključevi)
            // znači "poveži ponovno", a ne i neka slična greška iz mrežnog sloja.
            if (!TryUnprotect(connection, out var refreshToken))
            {
                await MarkNeedsReconnectAsync(connection, cancellationToken);
                return Empty(GoogleSourceStatus.NeedsReconnect);
            }

            IReadOnlyList<GoogleEvent> events;
            try
            {
                events = await google.ListEventsAsync(
                    refreshToken,
                    LocalTimeConverter.ToUtc(from, TimeOnly.MinValue, zone),
                    LocalTimeConverter.ToUtc(to, TimeOnly.MinValue, zone),
                    cancellationToken);
            }
            catch (GoogleTokenRevokedException ex)
            {
                logger.LogWarning(ex, "Google je odbio refresh token (opozvan ili istekao); traži ponovno povezivanje.");
                await MarkNeedsReconnectAsync(connection, cancellationToken);
                return Empty(GoogleSourceStatus.NeedsReconnect);
            }
            // Sve ostalo (Google nedostupan, timeout, neočekivan odgovor) ne smije srušiti kalendar.
            // Propušta se samo prekid od strane klijenta (zatvorio stranicu).
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Google Calendar nije dostupan; kalendar se prikazuje bez Googlea.");
                cache.Set(unavailableKey, true, UnavailableCacheDuration);
                return Empty(GoogleSourceStatus.Unavailable);
            }
            cached = new CachedEvents(events, timeProvider.GetUtcNow().UtcDateTime);
            cache.Set(eventsKey, cached, EventsCacheDuration);
        }

        return new Result(
            GoogleSourceStatus.Ok, GoogleCalendarItems.ToEntries(cached.Events, from, to, zone), cached.FetchedAtUtc);
    }

    private bool TryUnprotect(GoogleCalendarConnection connection, out string refreshToken)
    {
        try
        {
            refreshToken = tokenProtector.Unprotect(connection.EncryptedRefreshToken);
            return true;
        }
        catch (CryptographicException ex)
        {
            logger.LogWarning(ex, "Refresh token se ne može dešifrirati; traži ponovno povezivanje.");
            refreshToken = string.Empty;
            return false;
        }
    }

    /// <summary>
    /// Veza → NeedsReconnect jednim UPDATE-om, i to samo ako je i dalje ista veza (isto vrijeme
    /// povezivanja): ako se korisnik u međuvremenu ponovno povezao ili odspojio, ne mijenja se ništa.
    /// </summary>
    private Task MarkNeedsReconnectAsync(GoogleCalendarConnection read, CancellationToken cancellationToken) =>
        db.GoogleCalendarConnections
            .Where(c => c.Id == read.Id && c.ConnectedAtUtc == read.ConnectedAtUtc)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(c => c.Status, GoogleConnectionStatus.NeedsReconnect),
                cancellationToken);

    private static Result Empty(GoogleSourceStatus status) => new(status, []);
}
