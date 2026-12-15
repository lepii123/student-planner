namespace StudentPlanner.Api.Services;

/// <summary>
/// Prijavljeni Urednik ili Admin u CMS-u obavijesti: ID iz claimsa i je li Admin. Servis po tome
/// odlučuje smije li mijenjati obavijest (AnnouncementRules.CanModify, D64).
/// </summary>
public sealed record CmsUser(string UserId, bool IsAdmin);
