# StudentPlanner

Web aplikacija za organizaciju studentskih obaveza: semestri, kolegiji, raspored predavanja,
zadaci i rokovi, ispiti, ocjene i kalendar s prikazom Google Calendara. Uz to ima obavijesti
(CMS za urednike) i upravljanje korisnicima za administratora.

Samostalni projekt za kolegij *Napredno web projektiranje web servisa*. Desktop web aplikacija
(ciljana širina 1280 px i više); sve osim javnih stranica traži prijavu.

![Dashboard demo studenta](frontend/src/assets/dashboard.png)

## Sadržaj
- [Mogućnosti i korisničke uloge](#mogućnosti-i-korisničke-uloge)
- [Integracija s Google Calendarom](#integracija-s-google-calendarom)
- [Dokumentacija](#dokumentacija)
- [Pokretanje (za ocjenjivanje)](#pokretanje-za-ocjenjivanje)
- [Razvoj](#razvoj)
- [Testovi](#testovi)
- [Rješavanje problema](#rješavanje-problema)
- [Tehnologije i korišteni alati](#tehnologije-i-korišteni-alati)

## Mogućnosti i korisničke uloge

- **Javno:** početna stranica, „O projektu“ (`/about`), registracija i prijava.
- **Student** (svaki novi račun): dashboard (hitni zadaci, odbrojavanje do ispita, produktivnost,
  današnji raspored), semestri i kolegiji s rasporedom (parni/neparni tjedni), zadaci s
  podzadacima, filtrima i pretragom, kalendar (vlastiti događaji, rokovi, predavanja, Google
  Calendar), ocjene s težinskim prosjekom i ECTS-om, čitanje i pretraga obavijesti, postavke
  (profil, vremenska zona, promjena lozinke, Google povezivanje). Vidi samo **svoje** podatke.
- **Urednik:** sve kao Student, plus CMS obavijesti: piše nove obavijesti, a uređuje, objavljuje,
  povlači i briše **samo svoje**; tuđe vidi samo za čitanje. Kategorije bira, ali ih ne mijenja.
- **Admin:** sve kao Urednik, plus **sve** obavijesti, kategorije obavijesti i upravljanje korisnicima
  (pretraga, promjena uloge, deaktivacija). Ne može promijeniti vlastitu ulogu ni deaktivirati sebe.

Ovlasti se provjeravaju na backendu: kriva uloga → `403`, tuđi privatni zapis → `404`. Detalji su
u [PLAN 10.2](docs/PLAN.md#10-autentifikacija-uloge-i-sigurnost).

## Integracija s Google Calendarom

Korisnik na Postavkama poveže svoj Google račun (OAuth 2.0, dozvola samo za **čitanje**
`calendar.readonly`). Backend sprema enkriptirani refresh token, a pri otvaranju kalendara
dohvaća događaje primarnog Google kalendara za prikazani raspon i prikazuje ih sivo, uz oznaku
„G“, zajedno s vlastitim podacima. Događaji se **ne spremaju u bazu**; dohvat je u cacheu 5 minuta,
a iznad kalendara piše kad su podaci dohvaćeni.

Ako Google ne radi (timeout 5 s, greška, opozvana dozvola), kalendar i dalje radi s ostalim
podacima, a poruka iznad kalendara kaže što se dogodilo (`sources.google`: `unavailable` ili
`needsReconnect`). Pravila su u [PLAN 11](docs/PLAN.md#11-google-calendar-integracija), a
postavljanje u [Google Calendar (povezivanje)](#google-calendar-povezivanje).

## Dokumentacija
- [API dokumentacija](docs/api/README.md) — svi endpointi s ovlastima, primjerima i greškama
- [ER dijagram baze](docs/er-diagram.md)
- [Testiranje](docs/testing.md) — automatski testovi, Bruno, ručni prolaz i scenariji iz uputa
- [Plan projekta](docs/PLAN.md) — opseg, pravila izračuna, model, API, sigurnost i odluke

## Pokretanje (za ocjenjivanje)

Najkraći put: baza iz SQL dumpa s demo podacima, a backend poslužuje i izgrađeni frontend na
jednom portu, **http://localhost:5282**. Sve naredbe su za PowerShell na Windowsima.

### Preduvjeti

| Što | Verzija | Provjera |
|---|---|---|
| .NET SDK | **10.0** (razvijeno na 10.0.405) | `dotnet --list-sdks` |
| Node.js | **22.12 ili noviji** (razvijeno na 22.13.1, npm 10.9) | `node -v` |
| MySQL Server | **9.1** (servis pokrenut; razvijeno na Windows servisu `MySQL91`) | `mysql --version` |
| Git | bilo koja novija | `git --version` |

Dodatne ekstenzije ni globalni alati nisu potrebni: NuGet i npm paketi se instaliraju sami
(`dotnet run`, `npm install`), a `dotnet-ef` je lokalni alat iz `backend/dotnet-tools.json`.

### 1. Kloniranje

```powershell
git clone https://github.com/lepii123/student-planner.git
cd student-planner
```

### 2. Baza i korisnik

Aplikacija ne koristi `root`, nego vlastitog korisnika. Kao root (u terminalu ili MySQL
Workbenchu) pokrenuti, uz vlastitu lozinku umjesto `<lozinka>`:

```sql
CREATE DATABASE studentplanner CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE DATABASE studentplanner_test CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER 'studentplanner'@'localhost' IDENTIFIED BY '<lozinka>';
GRANT ALL PRIVILEGES ON studentplanner.* TO 'studentplanner'@'localhost';
GRANT ALL PRIVILEGES ON studentplanner_test.* TO 'studentplanner'@'localhost';
```

Baza `studentplanner_test` treba samo za automatske testove.

### 3. Uvoz dumpa

[`database/studentplanner.sql`](database/studentplanner.sql) je dump **čiste baze**: sve tablice
(s poviješću migracija), uloge, demo računi i demo podaci, bez ijednog stvarnog računa (D63).
Iz korijena repozitorija (MySQL `bin` mora biti u `PATH`-u, inače puna putanja, npr.
`& "C:\Program Files\MySQL\MySQL Server 9.1\bin\mysql.exe"`):

```powershell
mysql -u studentplanner -p studentplanner -e "source database/studentplanner.sql"
```

- Traži lozinku korisnika `studentplanner` iz koraka 2.
- Uvoziti u **novu, praznu** bazu: dump prije svake tablice radi `DROP TABLE IF EXISTS`.
- Imena tablica su malim slovima (MySQL na Windowsima, `lower_case_table_names=1`).
- Datumi demo podataka su zamrznuti na dan dumpa (15. 12. 2026.), pa s vremenom sve više rokova „kasni“.
  Svježi podaci: vidi [Demo računi](#demo-računi).

### 4. Postavke (user-secrets)

Tajne se ne spremaju u repozitorij, nego u .NET user-secrets (popis svih postavki je u
[`appsettings.Example.json`](backend/StudentPlanner.Api/appsettings.Example.json)):

```powershell
cd backend/StudentPlanner.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=studentplanner;User=studentplanner;Password=<lozinka>"
```

- `<lozinka>` je lozinka korisnika `studentplanner` iz koraka 2.
- Google postavke (`Google:ClientId`, `Google:ClientSecret`) nisu potrebne za pokretanje: bez njih
  sve radi, a na Postavkama piše „Povezivanje s Google Calendarom nije postavljeno na serveru.“ Postavljanje je u
  [Google Calendar (povezivanje)](#google-calendar-povezivanje).
- `dotnet user-secrets list` pokazuje što je upisano.

### 5. Build frontenda i pokretanje

```powershell
cd ../../frontend
npm install
npm run build:wwwroot        # React build u backend/StudentPlanner.Api/wwwroot
cd ../backend/StudentPlanner.Api
dotnet run --launch-profile wwwroot
```

Aplikacija je na **http://localhost:5282** kad se u terminalu pojavi `Now listening on:
http://localhost:5282`. Zaustavlja se s `Ctrl+C`.

- Health: http://localhost:5282/api/v1/health → `{"status":"ok","database":"ok"}`
- Interaktivni opis API-ja (Scalar): http://localhost:5282/scalar/v1

### 6. Prijava

| E-mail | Uloga |
|---|---|
| `student@studentplanner.hr` | Student (s demo podacima) |
| `urednik@studentplanner.hr` | Urednik (s demo obavijestima) |
| `admin@studentplanner.hr` | Admin |

**Lozinka demo računa nije u repozitoriju**: predana je kroz LMS, u `.txt` datoteci s
poveznicama (upute profesora). Uz njih postoji šest izmišljenih studenata **bez lozinke** (ne mogu
se prijaviti), da popis korisnika u adminu nije prazan. Novi račun se može i registrirati (uloga Student).

## Razvoj

### Baza iz migracija (umjesto dumpa)

```powershell
cd backend
dotnet tool restore          # lokalni dotnet-ef iz dotnet-tools.json (ista verzija kao EF Core)
cd StudentPlanner.Api
dotnet ef database update    # tablice + uloge Student/Urednik/Admin
```

`dotnet-ef` se **ne** instalira globalno: verzija mora odgovarati EF Core paketima. Nakon uvoza
dumpa `dotnet ef database update` ne radi ništa (migracije su već zapisane). Nakon nove migracije
dump se radi ponovno iz čiste baze (PLAN, Faza 7, korak 7.6).

### Demo računi

U okruženju Development backend pri pokretanju stvara demo račune (ako ne postoje), s lozinkom iz
user-secrets:

```powershell
dotnet user-secrets set "DemoUsers:Password" "<lozinka demo računa: 8+ znakova, slovo i broj>"
```

Bez te postavke demo računi se ne stvaraju (u logu piše upozorenje). Računi iz dumpa zadržavaju
svoju lozinku, jer seed ne mijenja postojeće račune.

Demo student pri prvom pokretanju dobije **primjere podataka** (prošli, tekući i nadolazeći
semestar, kolegiji s rasporedom i ocjenama, vlastiti događaji, 25-ak zadataka s rokovima relativnim
na današnji dan, od kojih je nekoliko završeno ovaj tjedan, pa dashboard pokazuje produktivnost),
ali samo ako još nema ni semestara ni zadataka. Za svježe primjere obrisati demo studenta (njegovi
podaci se brišu s njim) i ponovno pokrenuti backend, koji ga stvori iznova s lozinkom iz user-secrets:

```sql
DELETE FROM AspNetUsers WHERE Email = 'student@studentplanner.hr';
```

Demo urednik dobije **primjere obavijesti** (tri objavljene i jednu skicu), ali samo ako još nema
nijednu. Za svježe primjere obrisati njegove obavijesti (korisnik se ne može obrisati dok ima
obavijesti) i ponovno pokrenuti backend:

```sql
DELETE FROM Announcements
WHERE AuthorId = (SELECT Id FROM AspNetUsers WHERE Email = 'urednik@studentplanner.hr');
```

U MySQL Workbenchu prije toga `USE studentplanner;` i `SET SQL_SAFE_UPDATES = 0;`.

### Backend i frontend odvojeno (Vite)

```powershell
cd backend/StudentPlanner.Api
dotnet run --launch-profile http     # API na http://localhost:5282
```

```powershell
cd frontend
npm install
npm run dev                          # http://localhost:5173
```

- Vite prosljeđuje `/api/*` i `/uploads/*` backendu, pa su frontend i API na istoj adresi; promjene
  frontenda vide se odmah.
- Port 5282 poslužuje zadnji `npm run build:wwwroot`: nakon promjene frontenda build ponoviti. Backend
  provjerava postoji li `wwwroot/index.html` **pri pokretanju**, pa ga nakon prvog builda treba ponovno pokrenuti.
- Profil `wwwroot` je i dalje okruženje Development (user-secrets, demo računi, Scalar); razlikuje se
  samo po Google redirect URI-ju na portu 5282 (D62).
- Zahtjevi koji mijenjaju podatke (POST/PUT/PATCH/DELETE) moraju imati header
  `X-Requested-With: XMLHttpRequest` (zaštita od CSRF-a); u Scalaru ga treba dodati ručno
  (frontend i Bruno ga šalju sami).
- Provjera prije commita: `npm run build`, `npm run lint`, `npm run test` (Vitest), `npm run format:check`
  (`npm run format` sam preformatira kod prema `.prettierrc`).

### Google Calendar (povezivanje)

1. U [Google Cloud Consoleu](https://console.cloud.google.com) napraviti projekt, uključiti
   **Google Calendar API**, postaviti OAuth consent screen (External, Testing, svoj račun kao
   test korisnik, scope `calendar.readonly`) i napraviti OAuth klijent (Web application) s
   redirect URI-jima `http://localhost:5173/api/v1/integrations/google/callback` (Vite) i
   `http://localhost:5282/api/v1/integrations/google/callback` (jedan port).
2. Upisati klijent u user-secrets (u `backend/StudentPlanner.Api`):
   ```powershell
   dotnet user-secrets set "Google:ClientId" "<client-id>.apps.googleusercontent.com"
   dotnet user-secrets set "Google:ClientSecret" "<client-secret>"
   ```
3. Ponovno pokrenuti backend, prijaviti se i na **Postavkama** kliknuti „Poveži Google Calendar“.
   Nakon Googlea preglednik se vrati na `/app/settings?google=<ishod>` (D56):
   - `connected` — veza je spremljena u tablicu `GoogleCalendarConnections` (refresh token enkriptiran);
   - `denied` — kliknuto „Odustani“ ili odznačena dozvola za kalendar;
   - `error` — istekao ili neispravan pokušaj (npr. povezivanje dulje od 10 min); pokušati ponovno;
   - `unavailable` — Google ne odgovara ili `Google:*` postavke nisu upisane.

- U načinu Testing Google poništava dozvolu nakon 7 dana; tada se ponovno poveže.
- Enkripcijski ključevi (ASP.NET Data Protection) su vezani uz računalo: nakon prelaska na drugo
  računalo Google treba ponovno povezati.
- **Demonstracija greške (PLAN 11.5):** opozvati dozvolu na https://myaccount.google.com/permissions,
  pa u kalendaru prijeći na **drugi tjedan** (isti tjedan je do 5 min u cacheu, D58): kalendar radi
  dalje, a iznad njega piše da Google treba ponovno povezati.

## Testovi

Pregled, strategija i popis testova po pravilima i sigurnosnim zahtjevima su u
[docs/testing.md](docs/testing.md).

**Backend** (unit + integracijski na pravoj bazi `studentplanner_test`):

```powershell
cd backend/StudentPlanner.Tests
dotnet user-secrets set "ConnectionStrings:Test" "Server=localhost;Port=3306;Database=studentplanner_test;User=studentplanner;Password=<lozinka>"
cd ..
dotnet test                  # ako backend radi (zaključan bin/Debug): dotnet test -c Release
```

- Testovi na početku **brišu i ponovno stvaraju** testnu bazu i odbijaju raditi ako connection
  string ne pokazuje na bazu `studentplanner_test`.
- Varijabla okruženja `ConnectionStrings__Test` (npr. u CI-ju) nadjačava user-secret.

**Frontend:** `cd frontend` pa `npm run test` (Vitest).

### API testovi (Bruno)

Kolekcija u [`api-tests/`](api-tests/) (uključuje valjan i nevaljan zahtjev za JSON Schemu
`POST /tasks`, PLAN 9.3).

1. Pokrenuti backend.
2. Napraviti datoteku `api-tests/.env` (u `.gitignore`, ne ide u git) s e-mailom i lozinkom
   računa kojim se kolekcija prijavljuje:
   ```
   LOGIN_EMAIL=tvoj@email.hr
   LOGIN_PASSWORD=tvoja-lozinka
   ```
   Račun mora imati ulogu **Student** (obična registracija): zahtjevi „… as student (403)“
   provjeravaju da Student ne smije u CMS ni u upravljanje korisnicima. Mapa „8 Google“ taj račun
   **odspaja** od Googlea, pa ne koristiti račun povezan s Google Calendarom.
3. U [Brunu](https://www.usebruno.com) (*Open Collection* → mapa `api-tests`) odabrati okruženje
   `Local` i pokrenuti kolekciju (*Run*), ili iz terminala:
   ```powershell
   cd api-tests
   npx @usebruno/cli run --env Local
   ```

Kolekcija stvara zadatak, događaj, semestar i kolegij; svaka mapa obriše ono što je sama stvorila.

## Rješavanje problema

| Problem | Uzrok i rješenje |
|---|---|
| `dotnet run`: *The current .NET SDK does not support targeting .NET 10.0* | Instaliran je stariji SDK; instalirati .NET 10 SDK (`dotnet --list-sdks`) |
| Health vraća `503` ili backend javlja grešku spajanja na bazu | MySQL servis ne radi (Services → `MySQL91` → Start) ili je kriv `ConnectionStrings:Default` (`dotnet user-secrets list`) |
| `Access denied for user 'studentplanner'@'localhost'` | Kriva lozinka u connection stringu ili korisnik nema `GRANT` (korak 2) |
| `Unknown database 'studentplanner'` | Baza nije stvorena (korak 2) |
| `mysql` nije prepoznat kao naredba | MySQL `bin` nije u `PATH`-u: puna putanja do `mysql.exe` ili uvoz kroz Workbench (*Server → Data Import*) |
| http://localhost:5282 daje `401` ili prazno umjesto aplikacije | Nije pokrenut `npm run build:wwwroot` ili je backend pokrenut prije builda: build pa ponovno `dotnet run` |
| Nakon promjene frontenda port 5282 pokazuje staru verziju | Ponoviti `npm run build:wwwroot` (ili razvijati na Viteu, 5173) |
| *Address already in use* / port 5282 zauzet | Backend već radi u drugom terminalu; zaustaviti ga (`Ctrl+C`) |
| Prijava demo računom ne prolazi | Lozinka iz LMS `.txt`-a vrijedi za bazu iz dumpa; za bazu iz migracija vrijedi `DemoUsers:Password` |
| Previše neuspjelih prijava | Račun je zaključan 5 minuta nakon 5 krivih lozinki |
| `dotnet test` javlja da je datoteka zaključana | Backend radi i drži `bin/Debug`: `dotnet test -c Release` |
| Google ishod stalno `unavailable` | Nisu upisane `Google:*` postavke ili **Google Calendar API** nije uključen u Cloud Consoleu (Google tada odgovara 403); pogledati log backenda |
| Google ishod stalno `error` | Kriv `Google:ClientSecret` (`invalid_client`) ili Google nije izdao refresh token: ukloniti staru dozvolu na https://myaccount.google.com/permissions i povezati ponovno |

## Tehnologije i korišteni alati

**Backend** (`backend/`, .NET 10):

| Paket | Verzija | Namjena |
|---|---|---|
| ASP.NET Core Web API | 10.0 | REST API, kolačić autentifikacija, rate limiting, ProblemDetails |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.16 | korisnici, uloge, hash lozinki, zaključavanje |
| MySql.EntityFrameworkCore (Oracle) | 10.0.12 | EF Core provider za MySQL |
| Microsoft.EntityFrameworkCore.Design + `dotnet-ef` | 10.0.16 | migracije |
| Microsoft.AspNetCore.OpenApi, Microsoft.OpenApi | 10.0.16, 2.13.1 | OpenAPI dokument |
| Scalar.AspNetCore | 3.2.0 | interaktivni opis API-ja |
| JsonSchema.Net | 9.7.1 | JSON Schema validacija `POST /tasks` |
| Google.Apis.Calendar.v3 | 1.78.0.4320 | OAuth 2.0 i Google Calendar API |
| xUnit, Microsoft.AspNetCore.Mvc.Testing | 2.9.3, 10.0.16 | unit i integracijski testovi |

**Frontend** (`frontend/`, Node 22):

| Paket | Verzija | Namjena |
|---|---|---|
| React, React DOM | 19.3 | korisničko sučelje |
| TypeScript | 7.0 | tipovi |
| Vite, @vitejs/plugin-react | 8.3, 6.1 | razvojni server i build |
| Tailwind CSS, shadcn/ui (Radix UI), lucide-react | 4.3, 4.23, 1.8, 1.80 | stilovi, komponente, ikone |
| React Router | 7.18 | rute |
| TanStack Query | 5.108 | dohvat i cache podataka s API-ja |
| React Hook Form, Zod | 7.92, 4.6 | forme i validacija |
| FullCalendar | 6.1.22 | kalendar |
| date-fns, react-day-picker | 4.4, 10.0 | datumi, odabir datuma |
| Recharts | 3.11 | graf produktivnosti |
| Vitest, oxlint, Prettier | 5.1, 1.90, 3.10 | testovi, lint, formatiranje |

**Ostali alati:**

| Alat | Namjena |
|---|---|
| MySQL Server 9.1, MySQL Workbench | baza, upravljanje bazom, `mysqldump` za SQL dump |
| Visual Studio Code | uređivač koda |
| Git, GitHub | verzioniranje, repozitorij |
| Bruno (aplikacija i `@usebruno/cli`) | API testovi u `api-tests/` |
| Google Cloud Console | OAuth klijent i Google Calendar API |
| Mermaid | ER dijagram u [docs/er-diagram.md](docs/er-diagram.md) |
| Claude Code (Anthropic, AI) | vidi niže |

**Korištenje AI alata:** Claude Code korišten je kao pomoć pri planiranju projekta, objašnjavanju
koncepata, pisanju i ispravljanju dijelova koda i testova, pisanju dokumentacije te za code review
prije svakog commita. Svaku promjenu sam pregledao, testirao u pregledniku i commitao ručno.
