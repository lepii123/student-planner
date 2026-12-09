using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data;

/// <summary>
/// Primjeri za demo studenta (D40): samo podaci, bez logike — DemoDataSeeder ih pretvara u
/// entitete. Rokovi su u danima od "danas", pa uvijek ima zadataka koji kasne, hitnih (danas,
/// sutra) i onih daleko u budućnosti, bez obzira na to kad se seed pokrene.
/// </summary>
public static class DemoData
{
    public sealed record SlotSeed(
        Weekday Day, string Start, string End, ScheduleKind Kind, string? Location,
        ScheduleRecurrence Recurrence = ScheduleRecurrence.Weekly);

    public sealed record CourseSeed(
        string Name, string Abbreviation, string Color, int Ects, SlotSeed[] Slots, int? FinalGrade = null);

    public sealed record TaskSeed(
        string Title,
        string? Course, // kratica kolegija tekućeg semestra; null = bez kolegija
        TaskType Type,
        TaskPriority Priority,
        int? DueInDays, // null = bez roka; negativno = rok je prošao
        string? DueTime = null,
        TaskItemStatus Status = TaskItemStatus.Todo,
        int? EstimatedMinutes = null,
        string? Description = null,
        (string Title, bool Done)[]? Subtasks = null);

    /// <summary>Kolegiji tekućeg semestra, s rasporedom (uključujući parne i neparne tjedne).</summary>
    public static readonly CourseSeed[] CurrentCourses =
    [
        new("Baze podataka", "BP", "#EC4899", 6,
        [
            new(Weekday.Monday, "08:15", "09:45", ScheduleKind.Lecture, "A-101"),
            new(Weekday.Wednesday, "10:15", "11:45", ScheduleKind.Lab, "PC-lab 2", ScheduleRecurrence.OddWeeks),
        ]),
        new("Algoritmi i strukture podataka", "ASP", "#EAB308", 7,
        [
            new(Weekday.Tuesday, "09:15", "10:45", ScheduleKind.Lecture, "B-2"),
            new(Weekday.Thursday, "12:15", "13:45", ScheduleKind.Exercise, "B-4"),
        ]),
        new("Napredno web programiranje", "NWP", "#6C5DD3", 6,
        [
            new(Weekday.Monday, "12:15", "13:45", ScheduleKind.Lecture, "A-203"),
            new(Weekday.Friday, "08:15", "10:45", ScheduleKind.Lab, "PC-lab 1", ScheduleRecurrence.EvenWeeks),
        ]),
        new("Operacijski sustavi", "OS", "#3B82F6", 5,
        [
            new(Weekday.Wednesday, "14:15", "15:45", ScheduleKind.Lecture, "A-101"),
            new(Weekday.Thursday, "16:15", "17:00", ScheduleKind.Seminar, "C-12"),
        ]),
        new("Vjerojatnost i statistika", "ViS", "#14B8A6", 5,
        [
            new(Weekday.Tuesday, "14:15", "15:45", ScheduleKind.Lecture, "B-1"),
            new(Weekday.Friday, "11:15", "12:00", ScheduleKind.Exercise, "B-3"),
        ]),
    ];

    /// <summary>Kolegiji prošlog (završenog) semestra; ocjene se koriste u Fazi 4 (7.7).</summary>
    public static readonly CourseSeed[] PastCourses =
    [
        new("Programiranje 2", "P2", "#F97316", 7, [], FinalGrade: 4),
        new("Matematika 2", "MAT2", "#EF4444", 7, [], FinalGrade: 3),
        new("Digitalna logika", "DL", "#22C55E", 5, [], FinalGrade: 5),
    ];

    /// <summary>Kolegiji nadolazećeg semestra (još bez rasporeda).</summary>
    public static readonly CourseSeed[] UpcomingCourses =
    [
        new("Računalne mreže", "RM", "#0EA5E9", 6, []),
        new("Programsko inženjerstvo", "PI", "#64748B", 6, []),
    ];

    public static readonly TaskSeed[] Tasks =
    [
        // Kasne (otvoreni, rok je prošao)
        new("Laboratorijska vježba 3 — indeksi", "BP", TaskType.Assignment, TaskPriority.High, -3,
            EstimatedMinutes: 120, Subtasks: [("Napraviti indekse", true), ("Izmjeriti upite", false), ("Predati izvještaj", false)]),
        new("Zadaća 4 — grafovi", "ASP", TaskType.Assignment, TaskPriority.Medium, -1, "23:59",
            Status: TaskItemStatus.InProgress, EstimatedMinutes: 180),
        // Hitni: danas, sutra, prioritet "hitan"
        new("Predaja seminara", "OS", TaskType.Seminar, TaskPriority.High, 0, "12:00",
            Status: TaskItemStatus.InProgress, EstimatedMinutes: 90,
            Description: "Tema: raspoređivanje procesa. Predaja na Moodle.",
            Subtasks: [("Uvod", true), ("Glavni dio", true), ("Zaključak", false), ("Literatura", false)]),
        new("Kviz na predavanju", "ViS", TaskType.Other, TaskPriority.Medium, 0),
        new("Kolokvij — SQL i normalizacija", "BP", TaskType.Colloquium, TaskPriority.Urgent, 1, "10:00",
            EstimatedMinutes: 300, Description: "Gradivo: relacijska algebra, SQL, 1NF–3NF."),
        new("Obnoviti studentsku iskaznicu", null, TaskType.Other, TaskPriority.Urgent, null),
        // Ovaj i idući tjedan
        new("Projekt — prijava, kalendar i zadaci", "NWP", TaskType.Project, TaskPriority.High, 4,
            EstimatedMinutes: 600,
            Subtasks: [("Backend: zadaci", true), ("Frontend: popis zadataka", true), ("Detalj zadatka", false), ("Dashboard", false), ("Video demo", false)]),
        new("Zadaća 5 — dinamičko programiranje", "ASP", TaskType.Assignment, TaskPriority.Medium, 6, "23:59",
            EstimatedMinutes: 150),
        new("Laboratorijska vježba 4 — transakcije", "BP", TaskType.Assignment, TaskPriority.Medium, 9),
        new("Kolokvij — procesi i dretve", "OS", TaskType.Colloquium, TaskPriority.High, 12, "14:00",
            EstimatedMinutes: 240),
        new("Rok za upis izbornih kolegija", null, TaskType.Other, TaskPriority.Low, 10),
        // Dalje u budućnosti i bez roka
        new("Ispit — Vjerojatnost i statistika", "ViS", TaskType.Exam, TaskPriority.High, 35, "09:00",
            EstimatedMinutes: 900),
        new("Ispit — Baze podataka", "BP", TaskType.Exam, TaskPriority.High, 42, "11:00"),
        new("Projekt — završna predaja", "NWP", TaskType.Project, TaskPriority.Medium, 49),
        new("Pročitati poglavlje o B-stablima", "ASP", TaskType.Other, TaskPriority.Low, null, EstimatedMinutes: 45),
        new("Ponoviti rekurziju", null, TaskType.Other, TaskPriority.Low, null),
        // Završeni i otkazan (ne kasne i nisu hitni, ma koliko im je rok prošao)
        new("Zadaća 3 — sortiranja", "ASP", TaskType.Assignment, TaskPriority.Medium, -10,
            Status: TaskItemStatus.Completed, EstimatedMinutes: 120),
        new("Laboratorijska vježba 2 — SQL upiti", "BP", TaskType.Assignment, TaskPriority.Medium, -17,
            Status: TaskItemStatus.Completed, Subtasks: [("Upiti 1–5", true), ("Upiti 6–10", true)]),
        new("Prvi kolokvij — uvod u OS", "OS", TaskType.Colloquium, TaskPriority.High, -21, "14:00",
            Status: TaskItemStatus.Completed),
        new("Seminar o web sigurnosti", "NWP", TaskType.Seminar, TaskPriority.Low, -5,
            Status: TaskItemStatus.Cancelled, Description: "Otkazano — tema je prebačena u projekt."),
    ];
}
