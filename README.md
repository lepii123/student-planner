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
- [API dokumentacija](docs/api/README.md) — svi endpointi s ovlastima, primjerima i greškama
- [ER dijagram baze](docs/er-diagram.md)
- [Testiranje](docs/testing.md) — automatski testovi, Bruno, ručni prolaz i scenariji iz uputa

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
  `X-Requested-With: XMLHttpRequest` (zaštita od CSRF-a); u Scalaru ga treba dodati ručno
  (Bruno kolekcija ga već šalje).

### Google Calendar (povezivanje)
1. U [Google Cloud Consoleu](https://console.cloud.google.com) napraviti projekt, uključiti
   **Google Calendar API**, postaviti OAuth consent screen (External, Testing, svoj račun kao
   test korisnik, scope `calendar.readonly`) i napraviti OAuth klijent (Web application) s
   redirect URI-jem `http://localhost:5173/api/v1/integrations/google/callback` (PLAN 11.3).
   Za pokretanje bez Vitea (vidi „Jedan port“ ispod) dodati i
   `http://localhost:5282/api/v1/integrations/google/callback`.
2. Upisati klijent u user-secrets (u `backend/StudentPlanner.Api`):
   ```powershell
   dotnet user-secrets set "Google:ClientId" "<client-id>.apps.googleusercontent.com"
   dotnet user-secrets set "Google:ClientSecret" "<client-secret>"
   ```
3. Povezivanje: prijavljen u aplikaciju otvoriti
   http://localhost:5173/api/v1/integrations/google/connect (kasnije gumb na Postavkama). Nakon
   Googlea preglednik se vrati na `/app/settings?google=<ishod>` (D56):
   - `connected` — veza je spremljena u tablicu `GoogleCalendarConnections` (refresh token enkriptiran);
   - `denied` — kliknuto „Odustani“ ili odznačena dozvola za kalendar;
   - `error` — istekao ili neispravan pokušaj (npr. povezivanje dulje od 10 min); pokušati ponovno;
   - `unavailable` — Google ne odgovara ili `Google:*` postavke nisu upisane.

   Stanje veze: `GET /api/v1/integrations/google`; odspajanje (opoziv tokena kod Googlea i brisanje
   veze): `DELETE /api/v1/integrations/google` (D57).

U načinu Testing Google poništava dozvolu nakon 7 dana; tada se ponovno poveže.

**Demonstracija greške (11.5):** opozvati dozvolu na https://myaccount.google.com/permissions, pa u
kalendaru prijeći na **drugi tjedan** (isti tjedan je do 5 min u cacheu, D58) — kalendar radi dalje,
a `sources.google` je `needsReconnect` dok se račun ponovno ne poveže.

**Rješavanje problema:** ako je ishod stalno `unavailable`, a postavke su upisane, pogledati log
backenda — čest uzrok je da **Google Calendar API** nije uključen u Cloud Consoleu (Google tada
odgovara 403). Ako je ishod stalno `error`, provjeriti `Google:ClientSecret` u user-secrets (krivi
secret Google odbija kao `invalid_client`) i log backenda. Ako Google ne izda refresh token (`error`),
ukloniti staru dozvolu aplikacije na https://myaccount.google.com/permissions i povezati se ponovno.

### Demo računi
Pri pokretanju u razvoju aplikacija stvara demo račune (ako ne postoje), s lozinkom iz
user-secrets `DemoUsers:Password`:

| E-mail | Uloga |
|---|---|
| `admin@studentplanner.hr` | Admin |
| `urednik@studentplanner.hr` | Urednik |
| `student@studentplanner.hr` | Student |

Uz njih se stvori i šest izmišljenih studenata (npr. `ana.horvat@studentplanner.hr`, jedan
deaktiviran) **bez lozinke**: ne mogu se prijaviti, služe samo da popis korisnika u adminu nije prazan.

Demo student pri prvom pokretanju dobije i **primjere podataka** (prošli, tekući i nadolazeći
semestar, kolegiji s rasporedom i ocjenama, vlastiti događaji, 25-ak zadataka s rokovima relativnim
na današnji dan, od kojih je nekoliko završeno ovaj tjedan, pa dashboard pokazuje produktivnost), ali samo
ako još nema ni semestara ni zadataka. Za svježe primjere obriši demo studenta (njegovi podaci se
brišu s njim) i ponovno pokreni backend, koji ga stvori iznova:
```sql
DELETE FROM AspNetUsers WHERE Email = 'student@studentplanner.hr';
```

Demo urednik dobije **primjere obavijesti** (tri objavljene i jednu skicu), ali samo ako još nema
nijednu. Za svježe primjere obriši njegove obavijesti (korisnika se ne može obrisati dok ima
obavijesti) i ponovno pokreni backend:
```sql
DELETE FROM Announcements
WHERE AuthorId = (SELECT Id FROM AspNetUsers WHERE Email = 'urednik@studentplanner.hr');
```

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

### API testovi (Bruno)
Ručni testovi API-ja su u [`api-tests/`](api-tests/) (Bruno kolekcija; uključuje valjan i nevaljan
zahtjev za JSON Schemu `POST /tasks`, PLAN 9.3, i CRUD vlastitih događaja `/events`, D42).
1. Pokrenuti backend (vidi gore).
2. Napraviti datoteku `api-tests/.env` (u `.gitignore`, ne ide u git) s e-mailom i lozinkom računa
   kojim se prijavljuje u aplikaciju:
   ```
   LOGIN_EMAIL=tvoj@email.hr
   LOGIN_PASSWORD=tvoja-lozinka
   ```
   Račun mora imati ulogu **Student** (obična
   registracija): zahtjevi „… as student (403)“ provjeravaju da Student ne smije u CMS ni u
   upravljanje korisnicima. Mapa „8 Google“ taj račun **odspaja** od Googlea, pa za Bruno ne
   koristiti račun koji si povezao s Google Calendarom.
3. U [Brunu](https://www.usebruno.com) (*Open Collection* → mapa `api-tests`) odabrati okruženje
   `Local` i pokrenuti kolekciju (*Run*), ili iz terminala:
   ```powershell
   cd api-tests
   npx @usebruno/cli run --env Local
   ```
Kolekcija stvara zadatak, događaj, semestar i kolegij; svaka mapa obriše ono što je sama stvorila. Opis testova i popis
sigurnosnih testova je u [`docs/testing.md`](docs/testing.md).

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

### Jedan port: izgrađeni frontend iz backenda (za predaju i demo)
Backend poslužuje izgrađeni React i API na istoj adresi, bez Vitea (D62):
```powershell
cd frontend
npm install
npm run build:wwwroot        # build u backend/StudentPlanner.Api/wwwroot (nije u gitu)
cd ../backend/StudentPlanner.Api
dotnet run --launch-profile wwwroot   # http://localhost:5282
```
- Aplikacija je na http://localhost:5282; osvježavanje bilo koje stranice (npr. `/app/calendar`) radi.
- Profil `wwwroot` je i dalje okruženje Development (čita user-secrets, stvara demo račune), a Google
  callback je na portu 5282 (taj redirect URI mora biti upisan u Google Consoleu, vidi gore).
- Backend provjerava postoji li `wwwroot/index.html` **pri pokretanju**: ako je prvi `npm run build:wwwroot`
  pokrenut dok backend već radi, backend treba ponovno pokrenuti.
- Nakon promjene frontenda ponovno pokrenuti `npm run build:wwwroot`. Dok `wwwroot` postoji, backend ga
  poslužuje i na običnom `http` profilu; za razvoj se svejedno koristi Vite na 5173.

### Baza iz dumpa (umjesto migracija)
[`database/studentplanner.sql`](database/studentplanner.sql) je dump **čiste baze**: sve tablice
(s poviješću migracija), uloge, demo računi i demo podaci, bez ijednog stvarnog računa (D63). Uvoz u
PowerShellu (MySQL `bin` mora biti u `PATH`-u, inače puna putanja do `mysql.exe`):
```powershell
mysql -u root -p -e "CREATE DATABASE studentplanner CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci; GRANT ALL PRIVILEGES ON studentplanner.* TO 'studentplanner'@'localhost';"
mysql -u studentplanner -p studentplanner -e "source database/studentplanner.sql"
```
- Prva naredba traži lozinku **root**-a; isti SQL (`CREATE DATABASE …; GRANT …;`) može se pokrenuti i u
  MySQL Workbenchu spojenom kao root. Druga traži lozinku korisnika `studentplanner`.
- Naredbe se pokreću iz korijena repozitorija, u **novu, praznu** bazu: dump prije svake tablice radi
  `DROP TABLE IF EXISTS`, pa bi uvoz u postojeću bazu obrisao njezine podatke.
- Imena tablica u dumpu su malim slovima (MySQL na Windowsima, `lower_case_table_names=1`), pa je
  dump za MySQL na Windowsima, gdje imena tablica ne razlikuju velika i mala slova.
- `dotnet ef database update` nakon uvoza ne radi ništa (migracije su već zapisane u dumpu).
- Lozinka demo računa iz dumpa **nije u repozitoriju**: predaje se kroz LMS, u `.txt` datoteci s
  poveznicama (upute profesora). Ako je u user-secrets `DemoUsers:Password` drukčija, vrijedi lozinka iz dumpa, jer seed ne
  mijenja postojeće račune.
- Datumi demo podataka su **zamrznuti na dan dumpa** (rokovi više nisu relativni na današnji dan, pa s
  vremenom sve „kasni“). Za svježe podatke obrisati demo studenta i ponovno pokrenuti backend (vidi
  „Demo računi“); novi demo student dobiva lozinku iz user-secrets.
- Nakon nove migracije dump se radi ponovno iz čiste baze (PLAN, Faza 7, korak 7.6).

## Korišteni alati
Claude Code korišten je kao pomoć pri postavljanju projekta, objašnjavanju koncepata i code reviewu.