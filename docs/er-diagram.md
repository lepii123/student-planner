# ER dijagram baze — StudentPlanner

Shema baze `studentplanner` (MySQL 9.1) kakvu stvaraju EF Core migracije
(`backend/StudentPlanner.Api/Migrations/AppDbContextModelSnapshot.cs`). Opis entiteta i pravila je u
[PLAN pogl. 8](PLAN.md#8-model-podataka); ovdje je slika stvarnih tablica.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "ima ulogu"
    AspNetRoles ||--o{ AspNetUserRoles : "dodijeljena"
    AspNetUsers ||--o{ Semesters : "vlasnik"
    AspNetUsers ||--o{ Courses : "vlasnik"
    AspNetUsers ||--o{ TaskItems : "vlasnik"
    AspNetUsers ||--o{ CalendarEvents : "vlasnik"
    AspNetUsers ||--o| GoogleCalendarConnections : "najviše jedna veza"
    AspNetUsers ||--o{ Announcements : "autor"
    Semesters ||--o{ Courses : "sadrži"
    Courses ||--o{ CourseScheduleSlots : "raspored"
    Courses |o--o{ TaskItems : "kolegij zadatka"
    Courses |o--o{ CalendarEvents : "kolegij događaja"
    TaskItems ||--o{ Subtasks : "podzadaci"
    AnnouncementCategories ||--o{ Announcements : "kategorija"

    AspNetUsers {
        string Id PK "varchar(255), GUID"
        string UserName "varchar(256), = e-mail, jedinstven preko NormalizedUserName"
        string Email "varchar(256)"
        string PasswordHash "longtext, null = izmišljeni demo student bez prijave"
        string SecurityStamp "longtext, mijenja se kod promjene uloge/aktivnosti"
        string ConcurrencyStamp "longtext, istovremena izmjena profila daje 409"
        string DisplayName "varchar(100)"
        string TimeZoneId "varchar(64), IANA, npr. Europe/Zagreb"
        bool IsActive "tinyint(1)"
        datetime CreatedAtUtc "datetime(6), UTC"
        datetime LockoutEnd "datetime, zaključavanje prijave"
        int AccessFailedCount "neuspjele prijave"
    }
    AspNetRoles {
        string Id PK "varchar(255)"
        string Name "Student, Urednik, Admin (seed u migraciji), jedinstven"
    }
    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }
    Semesters {
        int Id PK
        string UserId FK
        string Name "varchar(100)"
        date StartDate
        date EndDate "CHECK EndDate > StartDate"
        datetime CreatedAtUtc
        datetime UpdatedAtUtc
    }
    Courses {
        int Id PK
        string UserId FK
        int SemesterId FK
        string Name "varchar(100)"
        string Abbreviation "varchar(10), null"
        string Color "varchar(7), hex boja"
        int Ects "CHECK 1-30"
        int FinalGrade "null ili CHECK 1-5"
        datetime CreatedAtUtc
        datetime UpdatedAtUtc
    }
    CourseScheduleSlots {
        int Id PK
        int CourseId FK
        string DayOfWeek "varchar(10), Monday..Sunday"
        time StartTime
        time EndTime "CHECK EndTime > StartTime"
        string Kind "varchar(10), Lecture/Exercise/Lab/Seminar"
        string Recurrence "varchar(10), Weekly/OddWeeks/EvenWeeks"
        string Location "varchar(100), null"
    }
    TaskItems {
        int Id PK
        string UserId FK
        int CourseId FK "null"
        string Title "varchar(200)"
        string Description "varchar(2000), null"
        string Type "varchar(20)"
        string Priority "varchar(20)"
        string Status "varchar(20)"
        date DueDate "null"
        time DueTime "null, CHECK samo uz DueDate"
        int EstimatedMinutes "null ili CHECK 1-10000"
        datetime CompletedAtUtc "null, samo završeni"
        datetime CreatedAtUtc
        datetime UpdatedAtUtc
    }
    Subtasks {
        int Id PK
        int TaskItemId FK
        string Title "varchar(200)"
        bool IsDone
        int Order
    }
    CalendarEvents {
        int Id PK
        string UserId FK
        int CourseId FK "null"
        string Title "varchar(200)"
        string Category "varchar(20)"
        datetime StartAtUtc
        datetime EndAtUtc "CHECK EndAtUtc > StartAtUtc"
        string Location "varchar(100), null"
        string Description "varchar(2000), null"
        datetime CreatedAtUtc
        datetime UpdatedAtUtc
    }
    GoogleCalendarConnections {
        int Id PK
        string UserId FK, UK
        string GoogleEmail "varchar(256)"
        string EncryptedRefreshToken "varchar(2000), Data Protection"
        string Status "varchar(20), Connected/NeedsReconnect"
        datetime ConnectedAtUtc
    }
    AnnouncementCategories {
        int Id PK
        string Name UK "varchar(50)"
        string Slug UK "varchar(60)"
    }
    Announcements {
        int Id PK
        string AuthorId FK
        int CategoryId FK
        string Title "varchar(200)"
        string Slug UK "varchar(220)"
        string Summary "varchar(300)"
        string Content "text, običan tekst"
        string ImagePath "varchar(100), null"
        string Status "varchar(20), Draft/Published/Withdrawn"
        datetime PublishedAtUtc "null"
        datetime CreatedAtUtc
        datetime UpdatedAtUtc
    }
```

## Veze i brisanje

Aplikacija korisničke račune **ne briše**, nego ih deaktivira (PLAN 10.2); pravila za korisnika
vrijede na razini baze (npr. ručni `DELETE` demo studenta iz README-a).

| Veza | Obavezna | Pri brisanju roditelja | Zašto |
|---|---|---|---|
| Korisnik → semestri, kolegiji, zadaci, događaji, Google veza | da | **Cascade** | brisanje računa briše sve njegove privatne podatke |
| Korisnik → Google veza: najviše jedna | — | — | 1:0..1 osigurava jedinstveni indeks na `GoogleCalendarConnections.UserId` |
| Korisnik → uloge (`AspNetUserRoles`) | da | **Cascade** | Identity |
| Korisnik → obavijesti (autor) | da | **Restrict** | obavijest ne smije ostati bez autora; korisnik s obavijestima se ne može obrisati |
| Semestar → kolegiji | da | **Cascade** | kolegij postoji samo unutar semestra |
| Kolegij → termini rasporeda | da | **Cascade** | raspored pripada kolegiju |
| Kolegij → zadaci, događaji | ne | **SetNull** | zadatak i događaj ostaju, samo bez kolegija |
| Zadatak → podzadaci | da | **Cascade** | podzadatak ne postoji bez zadatka |
| Kategorija → obavijesti | da | **Restrict** | kategorija s obavijestima se ne briše (`409`, D48) |

## Napomene

- **Vlasništvo:** svaki privatni zapis ima vlasnika (`UserId`), koji se nikad ne uzima iz zahtjeva;
  svaki upit filtrira po korisniku iz kolačića (PLAN 8.4, 10.3). Kolegij uz `UserId` ima i
  `SemesterId`, a semestar (kao i kolegij zadatka ili događaja) mora biti istog korisnika. Podzadaci i
  termini rasporeda nemaju `UserId`: pripadaju zadatku, odnosno kolegiju, čiji se vlasnik provjerava.
- **Vrijeme:** trenuci su `datetime(6)` u **UTC-u** (`…AtUtc`); rokovi i raspored su lokalni datum i
  vrijeme (`date`, `time` iz `DateOnly`/`TimeOnly`, D20), tumače se u zoni korisnika (`TimeZoneId`).
- **Enumeracije** (`Status`, `Type`, `Priority`, `Kind`, `Recurrence`, `Category`, `DayOfWeek`) spremaju
  se kao **tekst** (npr. `InProgress`), ne kao broj, pa su čitljive u bazi i dumpu.
- **Indeksi** (osim PK i FK): jedinstveni `Announcements.Slug`, `AnnouncementCategories.Name` i `Slug`,
  `GoogleCalendarConnections.UserId`, `AspNetUsers.NormalizedUserName`, `AspNetRoles.NormalizedName`;
  složeni `TaskItems (UserId, DueDate)`, `CalendarEvents (UserId, StartAtUtc)`,
  `Courses (UserId, SemesterId)`, `Announcements (Status, PublishedAtUtc)` za česte upite.
- **Seed u migracijama:** tri uloge i tri početne kategorije obavijesti (`HasData`). Demo korisnici i
  njihovi podaci nisu u migracijama, nego ih stvara backend pri pokretanju u razvoju (D23, D40, D50).
- **Nisu nacrtane** ostale Identity tablice: `AspNetUserClaims`, `AspNetUserLogins`,
  `AspNetUserTokens`, `AspNetRoleClaims` (postoje, ali ih aplikacija ne koristi), ni `__EFMigrationsHistory`.
- U `AspNetUsers` su izostavljeni Identity stupci koje aplikacija ne koristi (telefon, dvofaktorska
  prijava, `EmailConfirmed`, normalizirani e-mail…).
