namespace StudentPlanner.Api.Models;

/// <summary>
/// Vlastiti događaj u kalendaru: trening, posao, druženje… (PLAN 8.1). Za razliku od roka
/// zadatka (lokalni datum, 7.1) ovo je stvarni trenutak, pa se početak i kraj spremaju u UTC-u.
/// </summary>
public sealed class CalendarEvent
{
    public int Id { get; set; }

    /// <summary>Vlasnik; uvijek iz claimsa, nikad iz zahtjeva (8.4).</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Kolegij istog korisnika ili null. Brisanje kolegija postavlja null (8.3).</summary>
    public int? CourseId { get; set; }

    public Course? Course { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public EventCategory Category { get; set; }

    /// <summary>Početak u UTC-u, na minutu (EventRules).</summary>
    public DateTime StartAtUtc { get; set; }

    /// <summary>Kraj u UTC-u, na minutu; uvijek poslije početka, najviše 14 dana kasnije (D42).</summary>
    public DateTime EndAtUtc { get; set; }

    public string? Location { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
