namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>Google je odbio kod iz callbacka (neispravan, istekao ili već iskorišten).</summary>
public sealed class GoogleCodeRejectedException(Exception innerException)
    : Exception("Google rejected the authorization code.", innerException);

/// <summary>Google nije odgovorio ispravno: greška mreže, timeout (5 s), 5xx ili rate limit (11.5).</summary>
public sealed class GoogleUnavailableException(Exception innerException)
    : Exception("Google is unavailable.", innerException);
