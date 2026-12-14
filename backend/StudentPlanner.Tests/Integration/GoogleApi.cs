using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Integrations;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za Google vezu u testovima (Google je FakeGoogleOAuthClient).</summary>
public static class GoogleApi
{
    public const string Url = "/api/v1/integrations/google";
    public const string ConnectUrl = Url + "/connect";
    public const string CallbackUrl = Url + "/callback";

    /// <summary>Prolazi connect pa callback s pravim state-om i dodatnim parametrima (npr. "code=ok-1").</summary>
    public static async Task<HttpResponseMessage> CallbackAsync(HttpClient client, string query)
    {
        var state = StateOf(await client.GetAsync(ConnectUrl));
        var separator = query.Length == 0 ? "" : "&";
        return await client.GetAsync($"{CallbackUrl}?{query}{separator}state={state}");
    }

    /// <summary>Povezuje prijavljenog korisnika s lažnim Google računom za dani kod.</summary>
    public static async Task ConnectAsync(HttpClient client, string code)
    {
        var response = await CallbackAsync(client, $"code={code}");
        if (response.Headers.Location?.OriginalString != "/app/settings?google=connected")
        {
            throw new InvalidOperationException($"Connecting failed: {response.Headers.Location}");
        }
    }

    public static async Task<GoogleConnectionResponse> GetStatusAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<GoogleConnectionResponse>(Url))!;

    public static string StateOf(HttpResponseMessage connectResponse) =>
        QueryHelpers.ParseQuery(connectResponse.Headers.Location!.Query)["state"].ToString();

    /// <summary>Jedinstven kod za uspješno povezivanje (lažni Google iz njega izvodi token i e-mail).</summary>
    public static string UniqueCode(string prefix = "ok") => $"{prefix}-{Guid.NewGuid():N}";

    public static async Task<GoogleCalendarConnection?> ConnectionOfAsync(IServiceProvider services, string userId)
    {
        using var scope = services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>()
            .GoogleCalendarConnections.AsNoTracking().SingleOrDefaultAsync(c => c.UserId == userId);
    }

    /// <summary>Upisuje vezu izravno u bazu (bez toka), npr. za API bez Google postavki.</summary>
    public static async Task InsertConnectionAsync(IServiceProvider services, string userId, string refreshToken)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.GoogleCalendarConnections.Add(new GoogleCalendarConnection
        {
            UserId = userId,
            GoogleEmail = "upisano@gmail.com",
            EncryptedRefreshToken = services.GetRequiredService<GoogleTokenProtector>().Protect(refreshToken),
            Status = GoogleConnectionStatus.Connected,
            ConnectedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();
    }

    public static async Task ChangeConnectionAsync(
        IServiceProvider services, string userId, Action<GoogleCalendarConnection> change)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        change(await db.GoogleCalendarConnections.SingleAsync(c => c.UserId == userId));
        await db.SaveChangesAsync();
    }
}
