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
        (string Title, bool Done)[]? Subtasks = null,
        // Za završene: prije koliko dana (najranije ponedjeljak ovog tjedna); null = na dan roka, prije roka.
        int? CompletedDaysAgo = null);

    public sealed record EventSeed(
        string Title,
        EventCategory Category,
        int Day, // dan od ponedjeljka tekućeg tjedna (0 = ponedjeljak, 7 = idući ponedjeljak)
        string Start,
        string End,
        int EndDay = -1, // za višednevne; -1 = isti dan kao početak
        string? Course = null, // kratica kolegija tekućeg semestra
        string? Location = null);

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

    /// <summary>Kolegiji prošlog (završenog) semestra s ocjenama (7.7): položeni, jedan pao i jedan neocijenjen.</summary>
    public static readonly CourseSeed[] PastCourses =
    [
        new("Programiranje 2", "P2", "#F97316", 7, [], FinalGrade: 4),
        new("Matematika 2", "MAT2", "#EF4444", 7, [], FinalGrade: 3),
        new("Digitalna logika", "DL", "#22C55E", 5, [], FinalGrade: 5),
        new("Fizika", "FIZ", "#14B8A6", 6, [], FinalGrade: 1),
        new("Engleski jezik 2", "ENG2", "#EAB308", 2, []),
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
        // Završeni ovaj tjedan (D40): stupci tjedne produktivnosti, „napredak danas“ (1 od 3 s rokom danas)
        // i jedan predan nakon roka, da „predano na vrijeme“ nije uvijek 100 % (7.3)
        new("Prijava teme projekta", "NWP", TaskType.Other, TaskPriority.Medium, 0,
            Status: TaskItemStatus.Completed, CompletedDaysAgo: 0),
        new("Zadaci za vježbe — uvjetna vjerojatnost", "ViS", TaskType.Assignment, TaskPriority.Medium, 2,
            Status: TaskItemStatus.Completed, EstimatedMinutes: 60, CompletedDaysAgo: 1),
        new("Slajdovi za seminar", "OS", TaskType.Seminar, TaskPriority.Medium, 3,
            Status: TaskItemStatus.Completed, CompletedDaysAgo: 2,
            Subtasks: [("Struktura", true), ("Slike i primjeri", true)]),
        new("Izvještaj s vježbi — ER model", "BP", TaskType.Assignment, TaskPriority.Medium, -4,
            Status: TaskItemStatus.Completed, EstimatedMinutes: 90, CompletedDaysAgo: 2,
            Description: "Predano nakon roka."),
        // Završeni ranije i otkazan (ne kasne i nisu hitni, ma koliko im je rok prošao)
        new("Zadaća 3 — sortiranja", "ASP", TaskType.Assignment, TaskPriority.Medium, -10,
            Status: TaskItemStatus.Completed, EstimatedMinutes: 120),
        new("Laboratorijska vježba 2 — SQL upiti", "BP", TaskType.Assignment, TaskPriority.Medium, -17,
            Status: TaskItemStatus.Completed, Subtasks: [("Upiti 1–5", true), ("Upiti 6–10", true)]),
        new("Prvi kolokvij — uvod u OS", "OS", TaskType.Colloquium, TaskPriority.High, -21, "14:00",
            Status: TaskItemStatus.Completed),
        new("Seminar o web sigurnosti", "NWP", TaskType.Seminar, TaskPriority.Low, -5,
            Status: TaskItemStatus.Cancelled, Description: "Otkazano — tema je prebačena u projekt."),
    ];

    /// <summary>
    /// Vlastiti događaji (4.3) u tekućem i idućem tjednu, uglavnom navečer i vikendom, da se vide uz
    /// predavanja; po jedan iz većine kategorija i jedan višednevni.
    /// </summary>
    public static readonly EventSeed[] Events =
    [
        new("Trening", EventCategory.SportHealth, 0, "19:00", "20:30", Location: "Teretana"),
        new("Posao u kafiću", EventCategory.Work, 1, "17:00", "21:00", Location: "Caffe bar Centar"),
        new("Učenje za kolokvij iz BP", EventCategory.Study, 2, "16:00", "18:00", Course: "BP", Location: "Knjižnica"),
        new("Trening", EventCategory.SportHealth, 3, "19:00", "20:30", Location: "Teretana"),
        new("Konzultacije — projekt", EventCategory.University, 4, "12:00", "12:30", Course: "NWP", Location: "Kabinet 214"),
        new("Rođendan — Ana", EventCategory.Social, 5, "20:00", "23:30"),
        new("Ručak kod bake", EventCategory.Family, 6, "13:00", "15:00"),
        new("Posao u kafiću", EventCategory.Work, 8, "17:00", "21:00", Location: "Caffe bar Centar"),
        new("Zubar", EventCategory.Personal, 10, "16:30", "17:00"),
        new("Vikend na moru", EventCategory.Rest, 12, "09:00", "18:00", EndDay: 13, Location: "Split"),
    ];
}
