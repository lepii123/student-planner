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
- Node.js 22 LTS
- MySQL 9.1 (Windows servis `MySQL91` pokrenut), baze `studentplanner` i `studentplanner_test`
  i korisnik `studentplanner`@`localhost` (vidi [PLAN, Faza 1](docs/PLAN.md))

### Backend
```powershell
cd backend
dotnet tool restore          # lokalni alati iz dotnet-tools.json (dotnet-ef, ista verzija kao EF Core)
cd StudentPlanner.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=studentplanner;User=studentplanner;Password=<lozinka>"
dotnet user-secrets set "DemoUsers:Password" "<lozinka demo računa: 8+ znakova, slovo i broj>"
dotnet ef database update    # primijeni migracije (tablice + uloge Student/Urednik/Admin)
dotnet run --launch-profile http
```
- Health: http://localhost:5282/api/v1/health
- API dokumentacija (Scalar): http://localhost:5282/scalar
- Zahtjevi koji mijenjaju podatke (POST/PUT/PATCH/DELETE) moraju imati header
  `X-Requested-With: XMLHttpRequest` (zaštita od CSRF-a); u Scalaru/Brunu ga treba dodati ručno.

### Demo računi
Pri pokretanju u razvoju aplikacija stvara demo račune (ako ne postoje), s lozinkom iz
user-secrets `DemoUsers:Password`:

| E-mail | Uloga |
|---|---|
| `admin@studentplanner.hr` | Admin |
| `urednik@studentplanner.hr` | Urednik |
| `student@studentplanner.hr` | Student |

### Testovi
```powershell
cd backend/StudentPlanner.Tests
dotnet user-secrets set "ConnectionStrings:Test" "Server=localhost;Port=3306;Database=studentplanner_test;User=studentplanner;Password=<lozinka>"
cd ..
dotnet test                  # unit + integracijski (baza studentplanner_test, MySQL91 mora raditi)
```
- Varijabla okruženja `ConnectionStrings__Test` (npr. u CI-ju) nadjačava user-secret.
- Testovi odbijaju raditi ako connection string ne pokazuje na bazu `studentplanner_test`.

`dotnet-ef` se **ne** instalira globalno: verzija je zapisana u `backend/dotnet-tools.json`
i mora odgovarati EF Core paketima u projektu. Popis potrebnih postavki je u
`backend/StudentPlanner.Api/appsettings.Example.json`; tajne idu samo u user-secrets.

### Frontend
Preduvjet: Node.js 22 LTS (22.12 ili noviji).
```powershell
cd frontend
npm install
npm run dev                  # http://localhost:5173 (backend mora biti pokrenut)
```
- Vite prosljeđuje `/api/*` backendu na `http://localhost:5282`, pa su frontend i API na istoj adresi.
- Provjera prije commita: `npm run build`, `npm run lint`, `npm run test` (Vitest), `npm run format:check`
  (`npm run format` sam preformatira kod prema `.prettierrc`).

## Korišteni alati
Claude Code korišten je kao pomoć pri postavljanju projekta, objašnjavanju koncepata i code reviewu.