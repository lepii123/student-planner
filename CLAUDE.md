# StudentPlanner — upute za agenta

Fakultetski projekt (kolegij: Napredno web projektiranje web servisa) koji student radi
**samostalno** i mora ga objasniti na obrani. Student zna C/C++ i osnove C#-a.
Desktop web aplikacija; sve osim početne stranice traži prijavu.

**Glavni izvor istine: `docs/PLAN.md`.** Prije većeg zadatka pročitaj relevantno poglavlje:
opseg = 2 · struktura = 5 · dizajn i ekrani = 6 · **pravila izračuna = 7** · model = 8 ·
API = 9 · sigurnost = 10 · Google = 11 · faze = 12 · odluke = 14 · pravila za tebe = 15.

## Stack
React + TypeScript + Vite + Tailwind + shadcn/ui + FullCalendar + TanStack Query + date-fns (`frontend/`) ·
ASP.NET Core Web API .NET 10 + EF Core + Identity (`backend/StudentPlanner.Api/`) ·
MySQL 9.1 lokalno + `MySql.EntityFrameworkCore` (Oracle; **ne Pomelo**) · xUnit na bazi `studentplanner_test` (`backend/StudentPlanner.Tests/`) · Bruno (`api-tests/`).

## Naredbe
- Baza: lokalni Windows servis `MySQL91` (mora biti pokrenut)
- Alati (prvi put / nakon kloniranja): `cd backend && dotnet tool restore` — instalira lokalni
  `dotnet-ef` iz `backend/dotnet-tools.json` (verzija = EF Core u projektu; **ne globalni**)
- Backend: `cd backend/StudentPlanner.Api && dotnet run` · testovi: `cd backend && dotnet test`
- Migracija (u `backend/StudentPlanner.Api`): `dotnet ef migrations add <Naziv>` pa
  `dotnet ef database update` — `dotnet ef` koristi lokalni alat iz manifesta
- Frontend: `cd frontend && npm run dev` · provjera: `npm run build && npm run lint`

## Način rada
Radi **feature po feature** prema ciklusu iz PLAN 12.1:
1. **Plan:** kratko koje datoteke i zašto, čekaj potvrdu.
2. **Kod:** backend (migracija → DTO → servis → kontroler), zatim frontend. Novi koncept objasni ukratko.
3. **Testovi uz svaki feature** (PLAN 12.2): unit za pravila iz pogl. 7, integracijski za
   endpointe (uspjeh, greška, tuđi zapis `404`). Ne ostavljaj testove za kraj faze.
4. **Provjera:** `dotnet build`, `dotnet test`, `npm run build`, `npm run lint` moraju proći.
5. **Sažetak za code review na kraju svakog koraka:** stvorene/izmijenjene datoteke (s kratkim
   opisom), instalirani paketi s verzijama, ključne odluke i zašto, što je otvoreno / nije
   napravljeno, kako provjeriti da radi.
6. **STANI i predloži commit poruku** (Conventional Commits, npr. `feat(courses): dodavanje
   kolegija`). Jedan feature = jedan mali, samostalno ispravan commit, nikad s padajućim testom.

**Commitanje i push radi isključivo student, ručno.** Ti **nikad** ne pokrećeš `git commit`,
`git push`, `git reset`, `git rebase` ni druge naredbe koje mijenjaju povijest, čak ni ako se
čini da je to sljedeći logičan korak. Student pregleda promjene (ponekad uz reviewer sesiju),
commita, pusha i javi ti da nastaviš. Smiješ koristiti `git status`, `git diff` i `git log`.

Boilerplate i konfiguraciju smiješ napisati sam; poslovnu logiku radi zajedno sa studentom.

**Reviewer sesija:** ako si pokrenut kao reviewer, samo čitaš i izvještavaš — ne mijenjaš
nijednu datoteku i ne pokrećeš naredbe koje mijenjaju stanje.

## Tvrda pravila
- **Tipična struktura, jedna odgovornost po datoteci:** jedna komponenta po datoteci, jedan
  kontroler po resursu. Datoteka preko ~200–300 linija se razdvaja. Nikad sve u jedan file.
- Stilovi kroz Tailwind/shadcn, bez velikih ručnih CSS datoteka. Samo desktop.
- Izračuni (hitno, kasni, produktivnost, prosjek, raspored) **samo prema PLAN pogl. 7**; ako nešto fali, pitaj.
- Kontroleri vraćaju DTO-e; greške kroz ProblemDetails; neprijavljeni `401` (ne redirect); tuđi zapis `404`.
- API vraća **samo JSON** (`application/json`, greške `application/problem+json`). Svaki endpoint ima
  `[ProducesResponseType]` za **sve** statuse koje vraća, da OpenAPI bude točan (PLAN 9.1).
- ProblemDetails naslovi su standardni engleski; hrvatske poruke prikazuje frontend prema
  statusu i `errors` (D19).
- `UserId` uvijek iz claimsa, nikad iz zahtjeva.
- Trenuci u UTC; rokovi (`DueDate`/`DueTime`) i raspored kao lokalni datum/vrijeme.
- Lokalni datum/vrijeme su `DateOnly`/`TimeOnly` (ne `DateTime`/`TimeSpan`). Converteri su registrirani
  **globalno** u `AppDbContext.ConfigureConventions` (D20) — **ne** dodavati `HasConversion` ni
  `HasColumnType` za te tipove po entitetu.
- Tajne samo u user-secrets, nikad u git.
- Google Calendar: samo čitanje, događaji se ne spremaju u bazu, kalendar nikad ne pada zbog Googlea.
- Bez CQRS/MediatR/repository patterna/JWT-a/mikroservisa.
- Ne radi dodatno (PLAN 2.2) dok obavezno (2.1) nije gotovo.
- Ne piši seminar umjesto studenta.
- Ako je zahtjev u sukobu s `docs/PLAN.md`, upozori i pitaj.
