namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>Početak povezivanja: kamo poslati preglednik i što spremiti u kolačić (do kada).</summary>
public sealed record GoogleConnectStart(Uri AuthorizationUrl, string StateCookie, DateTimeOffset ExpiresAt);
