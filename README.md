# StudentPlanner

Web aplikacija za organizaciju studentskih obaveza: semestri, kolegiji, raspored predavanja,
zadaci i rokovi, ispiti, ocjene i kalendar s prikazom Google Calendara.

Samostalni projekt za kolegij *Napredno web projektiranje web servisa*.

## Tehnologije
- Frontend: React + TypeScript + Vite, Tailwind CSS, shadcn/ui, FullCalendar
- Backend: ASP.NET Core Web API (.NET 10), Entity Framework Core, ASP.NET Core Identity
- Baza: MySQL 9.1

## Dokumentacija
- [Plan projekta](docs/PLAN.md)

## Pokretanje

### Preduvjeti
- .NET 10 SDK
- MySQL 9.1 (Windows servis `MySQL91` pokrenut), baze `studentplanner` i `studentplanner_test`
  i korisnik `studentplanner`@`localhost` (vidi [PLAN, Faza 1](docs/PLAN.md))

### Backend
```powershell
cd backend
dotnet tool restore          # lokalni alati iz dotnet-tools.json (dotnet-ef, ista verzija kao EF Core)
cd StudentPlanner.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=studentplanner;User=studentplanner;Password=<lozinka>"
dotnet ef database update    # primijeni migracije (lokalni dotnet-ef; od Faze 2)
dotnet run --launch-profile http
```
- Health: http://localhost:5282/api/v1/health
- API dokumentacija (Scalar): http://localhost:5282/scalar

`dotnet-ef` se **ne** instalira globalno: verzija je zapisana u `backend/dotnet-tools.json`
i mora odgovarati EF Core paketima u projektu. Popis potrebnih postavki je u
`backend/StudentPlanner.Api/appsettings.Example.json`; tajne idu samo u user-secrets.

*Frontend: upute slijede.*

## Korišteni alati
Claude Code korišten je kao pomoć pri postavljanju projekta, objašnjavanju koncepata i code reviewu.