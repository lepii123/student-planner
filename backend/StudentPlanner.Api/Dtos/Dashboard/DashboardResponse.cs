using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Dtos.Calendar;

namespace StudentPlanner.Api.Dtos.Dashboard;

/// <summary>
/// Odgovor GET /dashboard (PLAN 6.2, 7.2–7.4, 9.2, D45): sve što početna stranica prijavljenog
/// korisnika prikazuje, u jednom pozivu, uz najnoviju objavljenu obavijest (Faza 5).
/// </summary>
/// <param name="HasSemesters">false → prazno stanje „Napravi prvi semestar“ (7.6).</param>
/// <param name="Schedule">Današnje stavke kalendara, isti oblik kao GET /calendar.</param>
/// <param name="LatestAnnouncement">Najnovija objavljena obavijest (traka, 6.2) ili null.</param>
public sealed record DashboardResponse(
    bool HasSemesters,
    UrgentTasksResponse Urgent,
    IReadOnlyList<ExamCountdownResponse> Exams,
    TodayProgressResponse Today,
    IReadOnlyList<WeekDayResponse> Week,
    OnTimeResponse OnTime,
    IReadOnlyList<CalendarItemResponse> Schedule,
    AnnouncementListItemResponse? LatestAnnouncement);
