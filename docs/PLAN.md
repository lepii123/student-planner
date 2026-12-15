# StudentPlanner — plan projekta

> **Verzija:** 1.3 · **Kolegij:** Napredno web projektiranje web servisa · **Autor:** [Ime Prezime]
> **Rok predaje:** [upisati datum] · **Stack:** odobren (profesor: dopušten bilo koji stack)
> **Platforma:** desktop web aplikacija (PC)

Ovaj dokument je glavni izvor istine za projekt. Čitaju ga i student i AI agent.
Kad se neka odluka promijeni, mijenja se ovdje (vidi [Dnevnik odluka](#14-dnevnik-odluka)).

## Sadržaj

1. [Koncept aplikacije](#1-koncept-aplikacije)
2. [Opseg: obavezno, dodatno, izvan opsega](#2-opseg-obavezno-dodatno-izvan-opsega)
3. [Tehnološki stack](#3-tehnološki-stack)
4. [Arhitektura](#4-arhitektura)
5. [Struktura repozitorija — gdje se što nalazi](#5-struktura-repozitorija--gdje-se-što-nalazi)
6. [Dizajn i ekrani](#6-dizajn-i-ekrani)
7. [Poslovna pravila i definicije](#7-poslovna-pravila-i-definicije)
8. [Model podataka](#8-model-podataka)
9. [REST API](#9-rest-api)
10. [Autentifikacija, uloge i sigurnost](#10-autentifikacija-uloge-i-sigurnost)
11. [Google Calendar integracija](#11-google-calendar-integracija)
12. [Plan rada po fazama (korak po korak)](#12-plan-rada-po-fazama-korak-po-korak)
13. [Predaja projekta — checklista](#13-predaja-projekta--checklista)
14. [Dnevnik odluka](#14-dnevnik-odluka)
15. [Upute za AI agenta](#15-upute-za-ai-agenta)

---

## 1. Koncept aplikacije

**StudentPlanner** je web aplikacija za organizaciju studentskog života: semestara, kolegija,
rasporeda predavanja, zadataka, ispita, rokova, ocjena i kalendara. **Google Calendar
korisnika prikazuje se unutar aplikacije**, pa student sve obaveze vidi na jednom mjestu.

**Ciljani korisnik:** student koji želi na jednom ekranu vidjeti što mora napraviti danas,
što mu gori ovaj tjedan, koliko je do sljedećeg ispita i kako mu ide semestar.

**Pristup:** sve osim početne stranice traži prijavu. Početna stranica objašnjava što
aplikacija nudi i kako se koristi, i nudi registraciju.

**Ključna ideja:** sve vremenske obaveze se slijevaju u jedan kalendar:
vlastiti događaji + rokovi zadataka + predavanja iz rasporeda + događaji iz Google Calendara.

---

## 2. Opseg: obavezno, dodatno, izvan opsega

### 2.1 Obavezno

| # | Funkcionalnost |
|---|---|
| O1 | **Javna početna stranica**: što aplikacija nudi, kratke upute „kako koristiti“ u nekoliko koraka, gumbi za registraciju i prijavu |
| O2 | Registracija, prijava, odjava, profil; sve ostalo dostupno samo prijavljenima |
| O3 | Uloge: Student, Urednik, Admin |
| O4 | **Semestri**: CRUD, status iz datuma (nadolazeći/tekući/završen), trenutni semestar |
| O5 | **Kolegiji** unutar semestra: CRUD, boja, kratica, **ECTS** |
| O6 | **Raspored predavanja** po kolegiju: dan, vrijeme, vrsta (predavanje/vježbe/seminar), dvorana; automatski se ponavlja svaki tjedan do kraja semestra |
| O7 | **Zadaci**: tip (zadaća, ispit, kolokvij, seminar, projekt…), rok, prioritet, status, procjena trajanja, **podzadaci** |
| O8 | **Kalendar** (dan/tjedan/mjesec) koji spaja: vlastite događaje, rokove, predavanja i Google događaje |
| O9 | **Dashboard**: hitni zadaci, odbrojavanje do ispita, napredak danas, tjedna produktivnost, današnji raspored |
| O10 | **Ocjene i prosjek**: konačna ocjena po kolegiju, ECTS ostvaren/upisan, težinski prosjek (semestar i ukupno) |
| O11 | **Obavijesti i savjeti** (CMS): Urednik/Admin piše, objavljuje i povlači; studenti čitaju unutar aplikacije; najnovija obavijest je i na dashboardu |
| O12 | **Admin**: popis korisnika, promjena uloge i aktivnosti |
| O13 | Vlastiti **REST API** + OpenAPI dokumentacija |
| O14 | **JSON Schema** validacija barem jednog zahtjeva |
| O15 | **Google Calendar**: povezivanje računa i prikaz Google događaja u kalendaru aplikacije |
| O16 | Testovi kritičnih tokova (posebno zaštita tuđih podataka) |
| O17 | README s uputama, SQL dump baze, **seed podaci za demo** |

### 2.2 Dodatno (tek kad je sve obavezno gotovo)

Prioritetnim redom:

1. **Paket rokova kolegija**: student izveze kolegij (raspored + rokovi) kao kod; drugi
   student ga uveze i dobije **vlastitu kopiju**, bez ikakve trajne veze među računima.
   Dijeljenje rokova iz silabusa bez problema s privatnošću.
2. **Pametna upozorenja**: preklapanje (i s Google događajima), rok blizu u odnosu na
   procijenjeni rad, prepun dan. Savjetodavna su; aplikacija ništa ne briše ni ne premješta sama.
3. Bilješke uz kolegij ili zadatak.
4. Izvoz zadatka u Google Calendar (traži širu dozvolu, vidi 11.6).
5. Državni praznici u kalendaru (Nager.Date API, bez ključa).
6. Bodovi po kolokvijima unutar kolegija.
7. Obavijesti u aplikaciji (zvonce u zaglavlju).
8. **Ciljne ocjene**: za tekući ili nadolazeći semestar upisati ocjene koje student planira i vidjeti
   kakav bi bio prosjek, odvojeno od stvarnih ocjena (prijedlog studenta uz 4.6, D47).

### 2.3 Izvan opsega

- Mobilni prikaz i mobilna aplikacija (desktop-first; može se dodati naknadno)
- Prijatelji, dijeljenje dostupnosti, zajedničko učenje (narušava privatnost; „paket rokova“ je zamjena)
- Komentari, privitci i suradnja na zadacima
- Opći ponavljajući događaji (pokriva ih raspored predavanja)
- Tamni način rada, e-mail obavijesti, potvrda e-maila

> **Pravilo:** ništa iz 2.2 se ne započinje dok svaka stavka iz 2.1 ne radi s pravom bazom.

### 2.4 Granica za rezanje opsega

Ako kasniš, izbacuje se ovim redom (od prvog prema zadnjem):
1. upload slike uz obavijest
2. metrika „predano na vrijeme“ (7.3) — tada maknuti i „koliko ih je gotovo na vrijeme“ iz
   kartice „Produktivnost“ na početnoj (`features/landing/FeaturesSection.tsx`)
3. ocjene i prosjek

(Arhiviranje semestra je uklonjeno iz opsega odlukom D32 — status se računa iz datuma.)

**Nikad se ne reže:** prijava i uloge, CRUD kolegija i zadataka, kalendar s Google prikazom,
CMS obavijesti, JSON Schema, sigurnosni test, README.

---

## 3. Tehnološki stack

### 3.1 Odabir

| Sloj | Tehnologija | Napomena |
|---|---|---|
| Frontend | **React + TypeScript + Vite** | SPA |
| Stil | **Tailwind CSS** + **shadcn/ui** | Bez velikih ručno pisanih CSS datoteka |
| Kalendar | **FullCalendar** (`@fullcalendar/react`) | Dan/tjedan/mjesec, više izvora događaja |
| Grafovi | **Recharts** | Donut i stupčasti graf |
| Routing | **React Router** | |
| Dohvat podataka | **TanStack Query** | Cache, učitavanje i greške na jednom mjestu |
| Forme | **React Hook Form + Zod** | Klijentska validacija (server uvijek validira ponovno) |
| Datumi | **date-fns** (+ `date-fns-tz`) | Formatiranje na hrvatskom, vremenske zone |
| Kvaliteta koda | **oxlint** (dolazi s Viteom; uklj. pravila React hookova) + **Prettier** | `npm run lint`, `npm run format:check` (D21) |
| Backend | **C# · ASP.NET Core Web API (.NET 10)**, kontroleri | |
| ORM | **Entity Framework Core** + migracije | `dotnet-ef` kao **lokalni** alat (vidi 3.3) |
| Auth | **ASP.NET Core Identity** + kolačić | Uloge ugrađene |
| Baza | **MySQL 9.1** (već instaliran, Windows servis `MySQL91`) | |
| EF provider | **`MySql.EntityFrameworkCore`** (Oracle, službeni) | Podržava EF Core 10. **Ne Pomelo** — nema verziju za EF Core 10 |
| API dokumentacija | OpenAPI + **Scalar** (ili Swashbuckle UI) | |
| JSON Schema | **JsonSchema.Net** | |
| Google | `Google.Apis.Calendar.v3`, `Google.Apis.Auth` | |
| Testovi | **xUnit** + `WebApplicationFactory` | Integracijski testovi na zasebnoj lokalnoj bazi `studentplanner_test` |
| Ručno testiranje API-ja | **Bruno** (kolekcija u repozitoriju) | |

### 3.2 Zašto ovaj stack

- **C# je poznat** s faksa, a ASP.NET Core ima ugrađen Identity, validaciju, OpenAPI i rate limiting.
- **React + TypeScript** je industrijski standard. TypeScript hvata greške prije pokretanja,
  što je prirodno nekome tko dolazi iz C/C++-a.
- **Gotove biblioteke za najteže dijelove sučelja** (kalendar, grafovi, komponente), da se
  vrijeme troši na logiku.

### 3.3 Na što paziti

- Frontend i backend su dvije aplikacije, ali rade **na istoj adresi** (odluka D4). Tako
  kolačići rade bez CORS-a.
- Alati se uvode **tek kad zatrebaju**.
- `dotnet-ef` je **lokalni alat** projekta, ne globalni: zapisan je u manifestu
  `backend/dotnet-tools.json` u verziji jednakoj EF Core paketima u projektu, a
  nakon kloniranja se instalira s `dotnet tool restore` (u `backend/`). Globalni alat bi se
  s vremenom podigao na noviju glavnu verziju (npr. 11) od EF Corea u projektu (10).

---

## 4. Arhitektura

```text
Preglednik
   │
   ▼
React SPA (Vite)  ── /api/* ──►  ASP.NET Core Web API  ──►  MySQL 9.1
                                     │
                                     └──►  Google Calendar API (OAuth, samo čitanje)
```

- Frontend **nikad** ne pristupa bazi ni Googleu izravno. Sve ide kroz API.
- Backend je **jedan projekt** organiziran po mapama (odluka D2).
- Tok jednog zahtjeva: `Controller → Service → DbContext → baza`.
  - **Controller** prima HTTP zahtjev, poziva servis i vraća statusni kod.
  - **Service** sadrži poslovnu logiku i provjeru vlasništva.
  - **DbContext (EF Core)** pristupa bazi.

### 4.1 Primjer toka: prikaz kalendara za tjedan

1. FullCalendar traži `GET /api/v1/calendar?from=2026-11-23&to=2026-11-30`.
2. Backend provjerava prijavu (inače `401`).
3. `CalendarService` skuplja za prijavljenog korisnika:
   vlastite događaje, zadatke s rokom u rasponu, termine iz rasporeda semestara koji se
   preklapaju s rasponom (generirane u letu, D43) i Google događaje (živi poziv prema Googleu, kratki cache).
4. Ako Google ne odgovori, ostali izvori se ipak vrate, a u odgovoru piše `google: "unavailable"`.
5. Frontend prikazuje sve u jednom kalendaru; svaki izvor ima svoj stil, a Google događaji su samo za čitanje.

---

## 5. Struktura repozitorija — gdje se što nalazi

```text
student-planner/
├── CLAUDE.md                     # kratke upute za AI agenta (učitava se automatski)
├── README.md                     # opis, preduvjeti, pokretanje, demo računi, korišteni alati
├── .gitignore  .editorconfig  .prettierrc
│
├── docs/
│   ├── PLAN.md                   # OVAJ DOKUMENT
│   ├── api/                      # dokumentacija API-ja po endpointu (D66)
│   ├── er-diagram.md             # ER dijagram (Mermaid, iz EF snapshota)
│   ├── testing.md                # što je testirano i kako
│   └── screenshots/              # slike za predaju
│
├── api-tests/                    # Bruno kolekcija (uklj. valjan/nevaljan zahtjev za JSON Schemu)
│
├── database/
│   └── studentplanner.sql        # SQL dump sa seed podacima (traži se za predaju)
│
├── frontend/
│   ├── vite.config.ts            # proxy /api → backend
│   └── src/
│       ├── main.tsx  App.tsx
│       ├── routes/               # AppRoutes, GuestRoute, ProtectedRoute, RoleRoute
│       ├── layouts/              # LandingLayout, AuthLayout, AppLayout (Sidebar + Topbar; i za /admin/*)
│       ├── components/
│       │   ├── ui/               # shadcn/ui (generirano)
│       │   └── shared/           # Tag, EmptyState, ErrorState, ConfirmDialog, …
│       ├── features/             # sve za jednu funkcionalnost na jednom mjestu
│       │   ├── landing/          #   javna početna
│       │   ├── about/            #   javna stranica „O projektu“ (D65)
│       │   ├── auth/
│       │   ├── dashboard/
│       │   ├── semesters/
│       │   ├── courses/          #   uklj. ocjene kolegija
│       │   ├── schedule/         #   raspored kolegija (zaseban resurs, D36)
│       │   ├── tasks/
│       │   ├── calendar/
│       │   ├── grades/           #   pregled prosjeka i ECTS-a
│       │   ├── announcements/    #   čitanje obavijesti
│       │   ├── settings/         #   profil, lozinka, Google povezivanje
│       │   └── admin/            #   CMS obavijesti + korisnici
│       ├── lib/                  # apiClient (401 → /login), dates.ts, utils
│       └── styles/               # samo globals.css (Tailwind)
│
└── backend/
    ├── StudentPlanner.sln
    ├── StudentPlanner.Api/
    │   ├── Program.cs
    │   ├── appsettings.json              # BEZ tajni
    │   ├── appsettings.Example.json      # koje postavke trebaju, bez vrijednosti
    │   ├── Controllers/                  # jedan kontroler po resursu
    │   ├── Dtos/                         # ulazni/izlazni modeli (nikad entiteti)
    │   ├── Services/                     # poslovna logika + vlasništvo
    │   ├── Models/                       # EF entiteti i enumeracije
    │   ├── Data/                         # AppDbContext, konfiguracije, Seed
    │   ├── Migrations/
    │   ├── Schemas/                      # JSON Schema datoteke
    │   ├── Integrations/GoogleCalendar/  # OAuth + dohvat događaja
    │   ├── Configuration/                # postavke i registracija (Identity, rate limit, Google)
    │   ├── Extensions/                   # pomoćne proširene metode (npr. User.GetUserId())
    │   ├── Middleware/                   # obrada grešaka, X-Requested-With, odgovori kolačića
    │   ├── storage/uploads/              # slike obavijesti (u .gitignore, NE u wwwroot)
    │   └── wwwroot/                      # React build za predaju/demo (generirano, D62)
    └── StudentPlanner.Tests/
        ├── Integration/
        └── Unit/
```

**Pravilo:** jedna komponenta, kontroler ili servis po datoteci. Datoteka preko ~200–300
linija se razdvaja.

---

## 6. Dizajn i ekrani

Inspiracija je dashboard sa svijetlom podlogom, ljubičastim naglascima i karticama.
Cilj je isti dojam, ne kopija.

### 6.1 Vizualni jezik

| Element | Polazna vrijednost |
|---|---|
| Pozadina aplikacije | `#F4F5FB` |
| Kartice | bijele, `rounded-xl`, blaga sjena |
| Primarna boja | ljubičasta `#6C5DD3` |
| Aktivna stavka sidebara | svijetloljubičasta pozadina |
| Tagovi | blijede pozadine s tamnijim tekstom: zelena (status), plava (tip), crvena/narančasta (prioritet), crvena „Kasni“ |
| Izvori u kalendaru | vlastiti događaj = boja kategorije · rok = boja kolegija s ikonom zastavice · predavanje = boja kolegija, prugasto · Google = siva s oznakom „G“ |
| Font | Inter |

### 6.2 Raspored aplikacije (prijavljeni korisnik)

```text
┌───────────┬──────────────────────────────────────────────────────┐
│ Logo      │  [ Traži zadatke… ]              [+ Novo]  (avatar ▾) │
│           ├───────────────────────────────────────┬──────────────┤
│ Dashboard │  📢 Najnovija obavijest (traka)         │  Danas       │
│ Kalendar  │  Hitni zadaci (5)                      │  08:00 Pred. │
│ Kolegiji ▾│  [kartica] [kartica] [kartica]         │  10:00 …     │
│ Zadaci    │  Do ispita: Kolokvij BP — 6 dana · …   │  (dnevni     │
│ Ocjene    │  Tvoja produktivnost                   │   kalendar)  │
│ Obavijesti│  [donut danas] [stupci tjedan] [85 %]  │              │
│ Postavke  │                                        │              │
└───────────┴───────────────────────────────────────┴──────────────┘
```

**Kartica zadatka:** kolegij, naslov, tagovi (status · tip · prioritet · „Kasni“ ako vrijedi),
rok s brojem preostalih dana, traka napretka podzadataka („8/12 podzadataka gotovo“).

### 6.3 Javna početna stranica (`/`)

1. **Hero:** naziv, jedna rečenica koristi, gumbi „Napravi račun“ i „Prijava“.
2. **Što nudi:** 4–6 kartica (kalendar s Googleom, raspored predavanja, rokovi i podsjetnici,
   odbrojavanje do ispita, ocjene i prosjek, produktivnost).
3. **Kako koristiti** u 4 koraka: napravi račun → dodaj semestar i kolegije s rasporedom →
   unesi zadatke i ispite → poveži Google Calendar i prati sve s dashboarda.
4. Screenshot dashboarda + ponovljeni poziv na registraciju.

Prijavljeni korisnik koji otvori `/` preusmjerava se na `/app`.

### 6.4 Ekrani

| Ruta | Ekran | Pristup |
|---|---|---|
| `/` | Početna (opis, upute, registracija) | javno |
| `/login`, `/register` | Prijava, registracija | javno |
| `/about` | O projektu: svrha, uloge, tehnologije (D65) | javno |
| `/app` | Dashboard | Student+ |
| `/app/calendar` | Kalendar | Student+ |
| `/app/semesters` | Semestri i kolegiji (tekući i nadolazeći, završeni; kolegiji unutar semestra) | Student+ |
| `/app/courses/:id` | Kolegij: raspored, zadaci, ocjena | Student+ |
| `/app/tasks`, `/app/tasks/:id` | Popis zadataka s filtrima, detalj s podzadacima | Student+ |
| `/app/grades` | Ocjene, ECTS, prosjek | Student+ |
| `/app/announcements`, `/app/announcements/:slug` | Obavijesti i savjeti, detalj obavijesti | Student+ |
| `/app/settings` | Postavke: Google Calendar povezivanje (6.4, D59), profil (6.6), lozinka (D65) | Student+ |
| `/admin/announcements` | CMS obavijesti | Urednik, Admin |
| `/admin/announcements/new`, `/admin/announcements/:id` | Nova obavijest / uređivanje obavijesti (D52) | Urednik, Admin |
| `/admin/users` | Korisnici | Admin |

Za predaju treba 5–6 screenshota, barem jedan po stranici: početna, dashboard, kalendar,
kolegij, ocjene, obavijesti, admin.

### 6.5 Pravila sučelja

- **Desktop-first:** ciljana širina 1280 px i više, mora izgledati uredno i na 1366×768.
  Mobilni prikaz se ne radi, ali bez fiksnih širina i apsolutnog pozicioniranja koji bi ga
  kasnije onemogućili (flex/grid, Tailwind).
- Svaki popis ima stanje **učitavanja**, **prazno stanje** s pozivom na akciju i stanje **greške**.
- Brisanje važnih stvari traži potvrdu.
- Boja nije jedini nositelj informacije: tag uvijek ima i tekst.
- Tipkovnica radi, fokus je vidljiv.
- Datumi i tekst na hrvatskom (`date-fns` locale `hr`), tjedan počinje ponedjeljkom.

---

## 7. Poslovna pravila i definicije

Ovo su pravila po kojima se računa sve što dashboard prikazuje. Sve se računa u
**korisnikovoj vremenskoj zoni** (zadano `Europe/Zagreb`).

### 7.1 Rok zadatka

- Rok je **lokalni datum** (`DueDate`) + **opcionalno lokalno vrijeme** (`DueTime`).
- Bez vremena, rok vrijedi **cijeli taj dan**; zadatak **kasni tek od ponoći** (idući dan).
  S vremenom kasni čim to vrijeme prođe. Na sam dan roka zadatak je već **hitan** (7.2), što je
  upozorenje da je zadnji dan.
- Vrijeme roka (i termina rasporeda) sprema se **na minutu** (D37).
- Razlog: „rok je u petak“ je kalendarski pojam, ne trenutak u UTC-u (odluka D12).

### 7.2 „Kasni“ i „hitno“

- **Otvoren zadatak** = status `Todo` ili `InProgress`.
- **Kasni** = otvoren i rok je prošao. To je **izračun, ne status** (u enumu nema `Overdue`).
- **Hitan zadatak** = otvoren i vrijedi barem jedno:
  - kasni,
  - rok je danas ili sutra,
  - prioritet je `Urgent`.
- **Redoslijed hitnih:** prvo oni koji kasne, zatim po roku (raniji prvi), zatim po prioritetu.
- Dashboard prikazuje najviše 6 kartica + „Prikaži sve (N)“, što vodi na filtrirani popis zadataka.
- Poznato ograničenje: dva *istovremena* dodavanja podzadatka mogla bi prijeći granicu od 50
  podzadataka (D37) — kao i kod preklapanja semestara (7.6), prihvatljivo za osobni planer.

### 7.3 Produktivnost

| Prikaz | Definicija | Prazno stanje |
|---|---|---|
| **Napredak danas** (donut) | od zadataka s rokom danas (bez `Cancelled`): koliko je `Completed` / ukupno | „Danas nemaš rokova 🎉“ |
| **Tjedan** (stupci) | broj zadataka završenih svaki dan tekućeg tjedna (pon–ned), prema `CompletedAtUtc` | stupci na nuli |
| **Predano na vrijeme** (jedan broj) | od zadataka s rokom koji su završeni u zadnjih 30 dana: postotak završenih do roka | „Još nema podataka“ |

Za sve tri metrike dovoljno je polje `CompletedAtUtc`, pa nema potrebe za tablicom
povijesti statusa (odluka D15).

### 7.4 Odbrojavanje do ispita

- Ispiti = otvoreni zadaci tipa `Exam` ili `Colloquium` s rokom danas ili kasnije.
- Dashboard prikazuje najbliža 3: „Kolokvij — Baze podataka · za 6 dana“
  (danas → „danas“, sutra → „sutra“).
- Ako je zadatku dodijeljena procjena trajanja, uz ispit stoji i procjena („~8 h učenja“).

### 7.5 Raspored predavanja

- Termin rasporeda: dan u tjednu, početak, kraj (lokalno vrijeme), vrsta, dvorana, učestalost
  (svaki tjedan / parni / neparni tjedan).
- **Parni/neparni tjedan** računa se kao tjedan semestra: 1. tjedan je onaj (pon–ned) u kojem je
  `StartDate`; `OddWeeks` = 1., 3., 5. … tjedan, `EvenWeeks` = 2., 4., 6. …
- Termini se **ne spremaju pojedinačno**, nego se generiraju u letu za traženi raspon,
  između `StartDate` i `EndDate` semestra kojem kolegij pripada.
- Generiranje ide u lokalnom vremenu pa se pretvara u UTC, tako da 10:00 ostane 10:00 i
  nakon promjene na zimsko računanje vremena.
- Predavanja se ne mogu uređivati pojedinačno u kalendaru; mijenja se raspored kolegija.
- **Poznato ograničenje:** praznici i neradni tjedni se ne preskaču automatski
  (moguće proširenje uz praznike iz 2.2).

### 7.6 Semestri

- **Status se računa iz datuma**, ne postavlja se ručno (nema aktiviranja ni arhiviranja, D32):
  **nadolazeći** (početak u budućnosti), **tekući** (danas je između prvog i zadnjeg dana,
  uključivo), **završen** (zadnji dan je prošao). „Danas“ je u zoni korisnika (`UserClock`).
- Semestri istog korisnika **ne smiju se preklapati** (ni jednim danom; inače `400` uz `StartDate`),
  pa je tekući najviše jedan.
- **Trenutni semestar** (`GET /semesters/current`; popis kolegija, dashboard; kalendar ne, D43) je tekući;
  ako ga nema (ispitni rok, ljeto) najbliži nadolazeći; inače zadnji završeni; inače `404`.
- Semestar je razdoblje **nastave** (bez ispitnih rokova): uobičajeno **16 tjedana**, dopušteno
  **12–18 tjedana** (brojeći prvi i zadnji dan; inače `400` uz `EndDate`). Forma nakon odabira
  početka sama postavi kraj na 16 tjedana; kraj se može pomaknuti. Ispiti su zadaci s vlastitim
  rokom i smiju pasti i nakon kraja semestra (D29).
- Naziv se bira: **Zimski / Ljetni + akademska godina** („Zimski semestar 2026./2027.“) uz
  prijedlog početka (zimski: prvi ponedjeljak u listopadu, ljetni: prvi ponedjeljak u ožujku),
  ili **Drugo** s vlastitim nazivom (npr. ljetna škola) (D29). Promjena vrste ili godine (i pri
  uređivanju) ponovno predlaže datume, a za zimski/ljetni **početak mora biti u odabranoj
  akademskoj godini** (1. 9. – 31. 8.), da naziv i datumi uvijek govore isto — status se računa
  iz datuma (provjerava forma; za „Drugo“ ne vrijedi).
- **Prošli semestri** mogu se i stvarati i uređivati: student koji aplikaciju počne koristiti
  kasnije (npr. na 3. godini) unosi ranije semestre, kolegije i ocjene da ima ukupni prosjek
  (7.7). Izbornik akademske godine nudi sljedeću, tekuću i 6 prošlih (D31).
- Poznato ograničenje: dva *istovremena* zahtjeva mogla bi zaobići provjeru preklapanja —
  MySQL nema ograničenje koje bi to spriječilo u bazi. Za osobni planer je to prihvatljivo.
- Kolegij se ne može napraviti bez semestra; prazno stanje na dashboardu vodi korisnika na
  „Napravi prvi semestar“.
- Kalendar prikazuje predavanja **svakog semestra čija se nastava preklapa s prikazanim rasponom**
  (D43), a dashboard predavanja trenutnog semestra (uzima ih iz kalendara za današnji dan, što je
  isto jer se semestri ne preklapaju, D45); termini se ionako generiraju samo između
  početka i kraja nastave (7.5), pa u pauzi između semestara nema predavanja.
- Stranica „Semestri i kolegiji“ prikazuje „Tekući i nadolazeći“ te „Završeni“. Završeni ostaju zbog
  kolegija i ocjena u ukupnom prosjeku.

### 7.7 Ocjene i prosjek

- Konačna ocjena kolegija: 1–5 ili prazno (nije još ocijenjeno).
- **Položen** = ocjena 2–5.
- **Težinski prosjek** = Σ(ocjena × ECTS) / Σ(ECTS), samo položeni kolegiji.
  Računa se za odabrani semestar i ukupno, na dvije decimale.
- Prikazuje se i **ECTS ostvaren / upisan** za semestar.

---

## 8. Model podataka

Trenuci u vremenu spremaju se u **UTC** (`...AtUtc`). Rokovi i raspored spremaju se kao
**lokalni datum/vrijeme** (vidi 7.1 i 7.5). API koristi ISO 8601.
Stvarne tablice, veze i ponašanje pri brisanju nacrtani su u [ER dijagramu](er-diagram.md) (Faza 7, 7.5).

### 8.1 Entiteti

**AppUser** (proširuje `IdentityUser`)
`DisplayName`, `IsActive`, `TimeZoneId` (zadano `Europe/Zagreb`), `CreatedAtUtc`

**Semester**
`Id`, `UserId`, `Name` (npr. „Zimski semestar 2026./2027.“, D29), `StartDate`, `EndDate`
(status nadolazeći/tekući/završen se računa iz datuma, ne sprema, D32),
`CreatedAtUtc`, `UpdatedAtUtc`. Pravilo: `EndDate > StartDate`.

**Course**
`Id`, `UserId`, `SemesterId`, `Name`, `Abbreviation?`, `Color`, `Ects`, `FinalGrade?` (1–5),
`CreatedAtUtc`, `UpdatedAtUtc`

**CourseScheduleSlot** — termin rasporeda
`Id`, `CourseId`, `DayOfWeek`, `StartTime`, `EndTime`, `Kind`, `Recurrence`, `Location?`
Pravilo: `EndTime > StartTime`.

**TaskItem** *(ne `Task`, zbog sukoba sa `System.Threading.Tasks.Task`)*
`Id`, `UserId`, `CourseId?`, `Title`, `Description?`, `Type`, `Priority`, `Status`,
`DueDate?`, `DueTime?`, `EstimatedMinutes?`, `CompletedAtUtc?`, `CreatedAtUtc`, `UpdatedAtUtc`

**Subtask**
`Id`, `TaskItemId`, `Title`, `IsDone`, `Order`

**CalendarEvent** — vlastiti događaj (posao, trening, druženje…)
`Id`, `UserId`, `CourseId?`, `Title`, `Description?`, `Category`, `StartAtUtc`, `EndAtUtc`,
`Location?`, `CreatedAtUtc`, `UpdatedAtUtc`. Pravilo: `EndAtUtc > StartAtUtc`.

**GoogleCalendarConnection**
`Id`, `UserId` (jedinstven), `GoogleEmail`, `EncryptedRefreshToken`, `Status`
(Connected / NeedsReconnect), `ConnectedAtUtc`

**Announcement** — obavijest ili savjet
`Id`, `AuthorId`, `CategoryId`, `Title`, `Slug` (jedinstven), `Summary`, `Content`,
`ImagePath?`, `Status`, `PublishedAtUtc?`, `CreatedAtUtc`, `UpdatedAtUtc`

**AnnouncementCategory**
`Id`, `Name`, `Slug` (jedinstven), npr. „Obavijesti“, „Savjeti za učenje“, „Rokovi i upisi“

> Uloge dolaze iz Identityja (`AspNetRoles`, `AspNetUserRoles`) i ne rade se ručno.
> Google događaji se **ne spremaju** u bazu; dohvaćaju se živo (vidi 11).

### 8.2 Enumeracije

| Enum | Vrijednosti |
|---|---|
| `TaskType` | Assignment, Exam, Colloquium, Seminar, Project, Other |
| `TaskPriority` | Low, Medium, High, Urgent |
| `TaskStatus` (u kodu `TaskItemStatus`, D37) | Todo, InProgress, Completed, Cancelled |
| `EventCategory` | University, Study, Work, SportHealth, Social, Family, Personal, Rest, Other |
| `Weekday` | Monday = 1 … Sunday = 7 (tjedan od ponedjeljka, D36) |
| `ScheduleKind` | Lecture, Exercise, Seminar, Lab |
| `ScheduleRecurrence` | Weekly, EvenWeeks, OddWeeks |
| `AnnouncementStatus` | Draft, Published, Withdrawn |
| `GoogleConnectionStatus` | Connected, NeedsReconnect |

### 8.3 Relacije i brisanje

- User 1:N Semester, Course, TaskItem, CalendarEvent · User 1:0..1 GoogleCalendarConnection
- Semester 1:N Course · Course 1:N CourseScheduleSlot, TaskItem, CalendarEvent
- TaskItem 1:N Subtask · AnnouncementCategory 1:N Announcement · User (autor) 1:N Announcement

| Brisanje | Posljedica |
|---|---|
| Semestar | briše i **svoje kolegije** (a time i njihov raspored; zadaci i događaji tih kolegija ostaju s `CourseId = null`, kao kod brisanja kolegija); potvrda na frontendu mora to jasno reći (D34) |
| Kolegij | briše raspored; zadacima i događajima postavlja `CourseId = null` |
| Zadatak | briše podzadatke |
| Kategorija obavijesti | zabranjeno dok ima obavijesti (`409`) |

### 8.4 Integritet

- Svaki privatni zapis ima vlasnika (`UserId`), koji se **nikad** ne uzima iz zahtjeva klijenta.
- Referencirani semestar ili kolegij mora pripadati istom korisniku.
- E-mail jedinstven, slug obavijesti jedinstven, najviše jedna Google veza po korisniku.
- Indeksi: `(UserId, DueDate)` na zadacima, `(UserId, StartAtUtc)` na događajima,
  `(UserId, SemesterId)` na kolegijima, `(Status, PublishedAtUtc)` na obavijestima.

---

## 9. REST API

Prefiks `/api/v1`. JSON. Svi endpointi osim `auth/register`, `auth/login` i `health` traže prijavu (10.3).
Dokumentacija za korisnika API-ja (metoda, putanja, ovlasti, parametri, primjeri, greške za svaki
endpoint) je u [`docs/api/`](api/README.md) (D66); ovo poglavlje ostaje plan i pravila.

### 9.1 Zajedničke konvencije

**Greške:** uvijek **ProblemDetails** (RFC 9457), npr.
```json
{ "type": "...", "title": "Validacija nije prošla", "status": 400,
  "errors": { "title": ["Naslov je obavezan."] } }
```
`title` je standardni engleski naslov okvira (npr. „Not Found“); poruke na hrvatskom
prikazuje frontend prema statusnom kodu i polju `errors` (odluka D19).

**Format:** API vraća **samo JSON** — uspješni odgovori `application/json`, greške
`application/problem+json` (nema `text/plain` ni `text/json`). Svaki endpoint ima
`[ProducesResponseType]` za **sve** statuse koje vraća (s tipom DTO-a ili `ProblemDetails`),
tako da je OpenAPI dokument točan. `500` je dokumentiran globalno u `Program.cs`.
Svaki POST/PUT/PATCH/DELETE endpoint dokumentira i `400`, čak i bez vlastite validacije, jer ga
vraća middleware kad nedostaje `X-Requested-With` (10.1, D25).

**Straničenje:** `?page=1&pageSize=20` (najviše 100), odgovor:
```json
{ "items": [ ... ], "page": 1, "pageSize": 20, "totalCount": 57 }
```

**Izmjene:** `PUT` za punu izmjenu resursa; `PATCH` samo za usko definirane akcije
(npr. promjena statusa), nikad generički djelomični update (odluka D14).

**Statusni kodovi:** `200` · `201` (+ `Location`) · `204` · `400` neispravan zahtjev ·
`401` nije prijavljen · `403` nema ulogu · `404` ne postoji **ili nije tvoje** ·
`409` konflikt · `429` previše pokušaja · `500` neočekivano.

### 9.2 Endpointi

**Auth**: `POST /auth/register`, `POST /auth/login`, `POST /auth/logout`, `GET /auth/me`,
`PUT /auth/me` (ime, vremenska zona; D61), `PUT /auth/me/password` (promjena lozinke, odjava svih sesija; D65)

**Semestri**: `GET/POST /semesters`, `GET/PUT/DELETE /semesters/{id}`,
`GET /semesters/current` (trenutni semestar, 7.6)

**Kolegiji**: `GET /courses?semesterId=`, `POST /courses`, `GET/PUT/DELETE /courses/{id}`,
`PUT /courses/{id}/grade`
**Raspored**: `GET/POST /courses/{id}/schedule`, `GET/PUT/DELETE /courses/{id}/schedule/{slotId}`

**Zadaci**
| Metoda | Putanja | Opis |
|---|---|---|
| GET | `/tasks?status=&priority=&type=&courseId=&dueFrom=&dueTo=&urgent=&search=&page=&pageSize=` | Popis s filtrima |
| POST | `/tasks` | Novi zadatak (**validira se JSON Schemom**) |
| GET | `/tasks/{id}` | Detalj s podzadacima |
| PUT | `/tasks/{id}` | Izmjena |
| PATCH | `/tasks/{id}/status` | Promjena statusa (postavlja/briše `CompletedAtUtc`) |
| DELETE | `/tasks/{id}` | Brisanje |
| POST | `/tasks/{id}/subtasks` | Novi podzadatak |
| GET/PUT/DELETE | `/tasks/{id}/subtasks/{subtaskId}` | Jedan podzadatak (za `Location`), izmjena ili brisanje |

**Događaji**: `POST /events`, `GET/PUT/DELETE /events/{id}`

**Kalendar**: `GET /calendar?from=&to=` (lokalni datumi, `to` nije uključen, najviše 62 dana; D43)
vraća sve izvore u jednom formatu (skraćeno; puni popis polja u D43):
```json
{
  "items": [
    { "id": "event:12", "source": "event", "title": "Trening", "start": "...", "end": "...",
      "allDay": false, "category": "sportHealth", "editable": true },
    { "id": "task:42", "source": "deadline", "title": "Seminar — WP", "start": "2026-11-28",
      "allDay": true, "courseId": 3, "editable": false },
    { "id": "slot:7:2026-11-24", "source": "lecture", "title": "Baze podataka", "kind": "lecture", "...": "..." },
    { "id": "google:abc123", "source": "google", "title": "Zubar", "htmlLink": "https://...",
      "editable": false }
  ],
  "sources": { "google": "ok", "googleFetchedAtUtc": "2026-11-24T08:15:00Z" }
}
```
`sources.google`: `ok` · `notConnected` · `needsReconnect` · `unavailable`. Polje `htmlLink` ima samo Google
stavka (ostali izvori `null`); pravila Google izvora u D58. `googleFetchedAtUtc` je trenutak dohvata s
Googlea (i kad odgovor dolazi iz cachea), a `null` kad `google` nije `ok` (D65)

**Dashboard**: `GET /dashboard` vraća hitne zadatke, odbrojavanje do ispita, napredak danas,
tjednu produktivnost, metriku „na vrijeme“, današnji raspored i najnoviju objavljenu obavijest
(`latestAnnouncement`, `null` ako je nema; D45, D50).

**Ocjene**: `GET /grades/summary?semesterId=` (prosjek, ECTS ostvaren/upisan, po kolegijima);
bez parametra ukupni pregled svih semestara, tuđi ili nepostojeći semestar `404`. Ocjena se
upisuje s `PUT /courses/{id}/grade` (`{ "finalGrade": 1–5 | null }`, polje obavezno) (D47).

**Obavijesti (čitanje)**: `GET /announcements?category=&search=&page=&pageSize=` (samo objavljene, najnovije prve;
nepostojeća kategorija → prazna stranica; `search` u naslovu, sažetku ili sadržaju, D64), `GET /announcements/{slug}` (skica i povučena → `404`),
`GET /announcement-categories` (D49, D50)

**CMS (Urednik, Admin)**: `GET/POST /admin/announcements` (`?status=&category=&search=&page=&pageSize=`, svi statusi, zadnje
mijenjane prve; izmjena tuđe obavijesti kao Urednik → `403`, D64), `GET/PUT/DELETE /admin/announcements/{id}`,
`POST /admin/announcements/{id}/publish`, `POST /admin/announcements/{id}/withdraw`,
`POST /admin/announcements/{id}/image` (multipart, polje `Image`) i `DELETE /admin/announcements/{id}/image`,
CRUD `/admin/announcement-categories` (D48; čitanje Urednik i Admin, izmjene samo Admin, D64). Slike se poslužuju na `/uploads/{ime}` (izvan `/api`,
samo prijavljenima; D53)

**Admin (Admin)**: `GET /admin/users?search=&page=&pageSize=` (pretraga po e-mailu ili imenu, poredak po imenu),
`PATCH /admin/users/{id}/role` (`{ "role": "Student" | "Urednik" | "Admin" }`),
`PATCH /admin/users/{id}/active` (`{ "isActive": bool }`); oba vraćaju korisnika, sebe ili zadnjeg
aktivnog Admina `409` (D54)

**Google**: `GET /integrations/google` (status), `GET /integrations/google/connect`,
`GET /integrations/google/callback`, `DELETE /integrations/google`. Status je uvijek `200`
`{ "status": "notConnected" | "connected" | "needsReconnect", "googleEmail", "connectedAtUtc", "configured" }`,
a `DELETE` je `204` i bez veze (D57). `connect` i `callback` su navigacija
preglednika: ne vraćaju JSON, nego preusmjeravaju na Google, odnosno na `/app/settings?google=`
`connected` · `denied` · `error` · `unavailable` (D56)

**Sistem**: `GET /health` (javno), `GET /schemas/create-task` (JSON Schema, za demonstraciju)

### 9.3 JSON Schema

`Schemas/create-task.schema.json` opisuje tijelo `POST /tasks`: `title` obavezan (1–200),
`type`/`priority` iz enuma, `dueDate` format `date`, `dueTime` uzorak `^([01][0-9]|2[0-3]):[0-5][0-9](:[0-5][0-9])?$`
(`HH:mm`, sekunde neobavezne jer ih API vraća kao `HH:mm:ss`; JSON Schema format `time` traži i
zonu, pa se koristi `pattern`), `additionalProperties: false` (nepoznato polje → `400`),
`estimatedMinutes` 1–10000, `subtasks` niz do 50 stavki. Zahtjev se validira prema shemi
prije obrade; greške se vraćaju kao ProblemDetails `400`. Shema je dostupna i na
`GET /schemas/create-task`. U `api-tests/` su **jedan valjan i jedan nevaljan primjer**.

---

## 10. Autentifikacija, uloge i sigurnost

### 10.1 Autentifikacija

- **ASP.NET Core Identity** s **kolačićem** (`HttpOnly`, `Secure` na https-u, `SameSite=Lax`; D22).
- Frontend i API na istoj adresi (D4): nema CORS-a. Zahtjevi koji mijenjaju podatke šalju
  header `X-Requested-With: XMLHttpRequest`, a backend odbija one bez njega.
- **Kolačić za API mora vraćati statusne kodove, ne preusmjeravati:** u `ConfigureApplicationCookie`
  postaviti `OnRedirectToLogin` → `401` i `OnRedirectToAccessDenied` → `403`. Bez toga
  ASP.NET vraća `302` na nepostojeći `/Account/Login`, a React dobiva HTML umjesto greške.
- Frontend `apiClient`: na `401` briše stanje korisnika i preusmjerava na `/login`
  (s povratkom na prethodnu stranicu nakon prijave).
- **Lockout:** 5 krivih lozinki = 5 min zaključavanja (Identity); prijava tada vraća `429`
  (frontend: „Previše neuspjelih pokušaja, pokušaj za 5 minuta“, D25).
- **Rate limiting** na `/auth/login`, `/auth/register` i `PUT /auth/me/password` (D65; ugrađeni ASP.NET rate limiter,
  10 zahtjeva u minuti po IP adresi, `appsettings` `RateLimiting:Auth`), `429` kad se prekorači.
  Broji se po IP adresi spoja (`Connection.RemoteIpAddress`): u razvoju svi zahtjevi dolaze
  kroz Vite proxy s 127.0.0.1, pa dijele jedan limit; u produkciji (D4, Kestrel izravno) IP je
  točan. Iza reverse proxyja trebalo bi `UseForwardedHeaders` s `KnownProxies` (nikad slijepo
  vjerovati `X-Forwarded-For`). Korisnici iza istog NAT-a dijele limit.
- Oba `429` (zaključan račun i rate limit) imaju header `Retry-After` (sekunde); frontend prema
  njemu piše „pokušaj za 5 minuta“ ili „pokušaj za 1 minutu“ (D25).
- Zahtjev koji mijenja podatke bez `X-Requested-With: XMLHttpRequest` dobiva `400` (D25).
  Svjesna iznimka: Google OAuth callback je `GET` (povratak s Googlea je obično preusmjeravanje
  i ne može nositi header), a štiti ga jednokratni OAuth `state` (10.3) vezan uz prijavljenog
  korisnika (D56). Callback sprema vezu u bazu samo uz ispravan `state`.
- Lozinka: najmanje 8 znakova, barem jedno slovo i broj.
- E-mail pri registraciji: samo engleska slova, brojke i `. _ - + @` (bez č/ć/š/ž i razmaka, D24).
- Prijava je trajna: kolačić vrijedi 14 dana i produljuje se uz korištenje (sliding expiration).

### 10.2 Uloge

| Uloga | Smije |
|---|---|
| **Student** (zadano) | Svoje semestre, kolegije, zadatke, događaje, ocjene; čitati obavijesti |
| **Urednik** | Sve kao Student + CMS obavijesti: piše nove, a mijenja (uređuje, objavljuje, povlači, briše) **samo svoje**; vidi sve obavijesti i bira kategoriju (D64) |
| **Admin** | Sve + sve obavijesti, **kategorije** (stvaranje, preimenovanje, brisanje) i upravljanje korisnicima i ulogama (D64) |

Pravila:
- Svaki korisnik ima **točno jednu** ulogu; promjena uloge zamjenjuje staru.
- Admin ne može sam sebi oduzeti ulogu Admin ni deaktivirati sam sebe.
- U sustavu mora uvijek postojati barem jedan aktivan Admin (`409` inače).
- **Promjena uloge ili deaktivacija djeluje odmah:** pozvati `UpdateSecurityStampAsync`
  i postaviti `SecurityStampValidatorOptions.ValidationInterval` na 1 minutu, tako da
  stari kolačić prestane vrijediti. Korisnik je tada odjavljen; nakon ponovne prijave
  (ako nije deaktiviran) kolačić ima novu ulogu.
- Deaktiviran korisnik se ne može prijaviti.

### 10.3 Obavezne sigurnosne mjere

- [ ] Lozinke hashira Identity
- [ ] Sav ulaz validiran na serveru (DataAnnotations/FluentValidation + JSON Schema za `POST /tasks`)
- [ ] Samo EF Core / parametrizirani upiti
- [ ] Svaki upit privatnih podataka filtrira po `UserId` iz claimsa
- [ ] `[Authorize]` globalno (fallback policy), `[AllowAnonymous]` samo na register/login/health
      (i OpenAPI/Scalar, koji postoje samo u razvoju). Posljedica: neprijavljeni na nepostojećoj
      ruti dobiva `401`, ne `404`, pa ne može otkriti koje rute postoje. Kad se React poslužuje
      iz `wwwroot` (D62), `MapFallbackToFile` (React) ima `.AllowAnonymous()`, ali ne za `/api` i `/uploads`.
- [ ] `[Authorize(Roles = ...)]` na CMS i admin kontrolerima
- [ ] Sadržaj obavijesti prikazan bez `dangerouslySetInnerHTML` (ili sanitiziran ako je HTML)
- [ ] Upload slike: samo JPEG/PNG/WebP, do 2 MB, provjera stvarnog tipa, novo nasumično ime
      datoteke, spremanje u `storage/uploads` (ne u `wwwroot`)
- [ ] Globalni middleware za greške: bez stack tracea prema klijentu
- [ ] Tajne u **user-secrets**; `appsettings.Example.json` u repozitoriju
- [ ] Google refresh token enkriptiran (ASP.NET Data Protection)
- [ ] OAuth `state` parametar provjeren u callbacku

### 10.4 Obavezni sigurnosni testovi

- Student A ne može pročitati, izmijeniti ni obrisati zadatak, kolegij ni semestar studenta B
  (očekivano `404`).
- Student ne može pristupiti `/admin/*` (`403`); neprijavljeni dobiva `401`, ne `302`.
- Deaktiviran korisnik gubi pristup unutar minute.

---

## 11. Google Calendar integracija

### 11.1 Cilj

Korisnikov Google Calendar **prikazuje se unutar aplikacije**, zajedno s vlastitim
događajima, rokovima i predavanjima. Korisnik ne mora otvarati Google da vidi sve obaveze.

### 11.2 Opseg

- Smjer: **Google → StudentPlanner, samo čitanje.**
- Scope: `https://www.googleapis.com/auth/calendar.readonly` (minimalna dozvola).
- Prikazuje se **primarni kalendar** korisnika.
- Google događaji se **ne spremaju u bazu**: dohvaćaju se živo za traženi raspon i kratko
  cacheiraju (`IMemoryCache`, 5 min po korisniku i rasponu).
- U kalendaru su sivi s oznakom „G“, nisu uređivi; klik otvara detalje s poveznicom
  „Otvori u Google Calendaru“ (`htmlLink`).

### 11.3 Postavljanje (Google Cloud Console)

1. Novi projekt → uključiti **Google Calendar API**.
2. OAuth consent screen: External, **Testing**, dodati svoj Google račun kao test korisnika.
3. OAuth Client ID (Web application). Redirect URI ide **preko adrese frontenda** (kroz Vite
   proxy), npr. `http://localhost:5173/api/v1/integrations/google/callback`, da kolačić
   prijave i OAuth tok budu na istoj adresi. U produkciji dodati i produkcijski URI.
4. `Google:ClientId` i `Google:ClientSecret` u user-secrets.

Client ID i secret identificiraju **aplikaciju**, ne korisnika: čiji se kalendar čita odlučuje
korisnik kad se pri povezivanju prijavi svojim Google računom i da dozvolu (svaki korisnik
aplikacije veže svoj račun, 8.1 `GoogleCalendarConnection`). U načinu **Testing** povezati se
mogu samo računi upisani pod **Audience → Test users** (do 100); ostali dobiju Googleovu poruku
„Pristup je blokiran … 403 access_denied“ i ne vraćaju se u aplikaciju. Za projekt i obranu to
je dovoljno; javna objava traži Googleovu provjeru aplikacije (izvan opsega).

### 11.4 Tok

1. Postavke → „Poveži Google Calendar“ → `GET /integrations/google/connect`.
2. Backend generira `state`, sprema ga u zaštićeni kolačić vezan uz korisnika (D56) i preusmjerava na Google.
3. Callback provjerava `state` i danu dozvolu, mijenja kod za tokene, sprema **enkriptiran refresh token**
   i vraća na Postavke s ishodom (D56).
4. Kalendar od tada uključuje Google izvor u `GET /calendar`.
5. „Odspoji“ briše vezu i opoziva token kod Googlea.

### 11.5 Greške

| Situacija | Ponašanje |
|---|---|
| Token opozvan ili istekao | veza → `NeedsReconnect`; kalendar radi bez Googlea; žuti banner „Ponovno poveži Google Calendar“ |
| Google nedostupan, timeout (5 s) ili rate limit | `sources.google = "unavailable"`; ostali izvori se normalno prikazuju; banner „Google Calendar trenutno nije dostupan“ |
| Korisnik nije povezao račun | `notConnected`; diskretan poziv na povezivanje u kalendaru |

Kalendar **nikad** ne pada zbog Googlea. Barem jedna od ovih grešaka se demonstrira na obrani.

> **Važno:** u Testing načinu Google poništava refresh token nakon **7 dana**. Prije
> snimanja videa i obrane ponovno poveži račun.

### 11.6 Proširenja (dodatno)

- Izvoz zadatka u Google Calendar: traži scope `calendar.events` i polje `GoogleEventId`
  na zadatku; korisnik mora ponovno dati dozvolu.
- Odabir više Google kalendara (ne samo primarnog).

### 11.7 Plan B

Ako OAuth zapne pred rok: korisnik zalijepi **tajnu iCal adresu** svog Google kalendara
(Google → Postavke kalendara → „Tajna adresa u iCal formatu“). Backend je dohvati, parsira
(biblioteka **Ical.Net**) i prikaže isto kao gore. Sigurnost: samo `https`, timeout,
ograničenje veličine i zabrana privatnih/lokalnih IP adresa (zaštita od SSRF-a).
**Proof of concept za OAuth radi se u Fazi 2**, da se rano zna treba li plan B.

---

## 12. Plan rada po fazama (korak po korak)

Svaka faza ima korake i kriterij **„Gotovo kada“**. Faza se sastoji od više manjih
**featurea**, a svaki feature se radi po ciklusu iz 12.1 i završava vlastitim commitom.

### 12.1 Radni ciklus jednog featurea

**Feature** je najmanja smislena cjelina koja nešto radi od početka do kraja, npr.
„dodavanje kolegija“, „promjena statusa zadatka“, „prikaz predavanja u kalendaru“.
Ne „svi kontroleri“ ni „cijeli frontend“.

1. **Plan:** kratko, koje datoteke nastaju ili se mijenjaju i zašto. Student potvrđuje.
2. **Backend:** entitet/migracija (ako treba) → DTO → servis → kontroler.
3. **Testovi** za taj feature (12.2), pisani zajedno s kodom, ne na kraju faze.
4. **Frontend:** API poziv → komponente → stranica/ruta.
5. **Provjera:** `dotnet build`, `dotnet test`, `npm run build`, `npm run lint` prolaze;
   feature je ručno isproban u pregledniku.
6. **Commit:** jedan feature = jedan commit (ili nekoliko manjih ako je feature velik, npr.
   zaseban commit za backend i za frontend). Agent samo predloži commit poruku i stane;
   **commit i push radi isključivo student, ručno** (po potrebi nakon reviewer sesije).

Pravila za commitove:
- Commit mora biti **samostalan i ispravan**: projekt se builda i testovi prolaze.
  Nikad commit s padajućim testom ili kodom koji se ne kompajlira.
- Veličina: u pravilu nekoliko do desetak datoteka. Ako je commit puno veći, razdvojiti ga.
  Iznimka je kad manja smislena cjelina ne postoji (npr. početno generiranje projekta).
- Poruke po **Conventional Commits** konvenciji, na hrvatskom:
  `feat(courses): dodavanje i uređivanje kolegija` ·
  `test(tasks): zaštita tuđih zadataka` · `fix(calendar): vrijeme predavanja nakon promjene DST-a` ·
  `refactor(dashboard): izdvojena kartica zadatka` · `docs: upute za pokretanje` ·
  `chore: postavljen oxlint i Prettier`
- Rad se odvija na grani `main`, koja mora uvijek biti ispravna. Po želji, veći feature se
  radi na zasebnoj grani (`feature/tasks-crud`) i spaja kad je gotov.

### 12.2 Strategija testiranja

Testovi se pišu **uz svaki feature**, tako da svaka faza završava s testovima za ono što je
u njoj napravljeno.

| Vrsta | Što se testira | Alat | Gdje |
|---|---|---|---|
| **Unit (backend)** | Poslovna pravila bez baze i HTTP-a: hitno/kasni (7.2), produktivnost (7.3), odbrojavanje (7.4), generiranje rasporeda (7.5), prosjek (7.7), validacija | xUnit | `StudentPlanner.Tests/Unit/` |
| **Integracijski (backend)** | Endpoint preko HTTP-a s pravom bazom: statusni kodovi, validacija, **vlasništvo** (A ne vidi B), uloge | xUnit + `WebApplicationFactory`, baza `studentplanner_test` | `StudentPlanner.Tests/Integration/` |
| **Unit (frontend)** | Čiste pomoćne funkcije: formatiranje datuma, „za 6 dana“, mapiranje izvora kalendara | Vitest | uz datoteku, `*.test.ts` |
| **Ručno** | Tok u pregledniku, izgled, prazna stanja | preglednik + Bruno | — |

Minimum po featureu:
- svaki novi endpoint: barem jedan test uspjeha i jedan test greške (`400` ili `404`);
- svaki endpoint s privatnim podacima: test da tuđi zapis vraća `404`;
- svako pravilo iz poglavlja 7: unit testovi za normalan slučaj i rubne slučajeve
  (npr. rok točno danas u 23:59, prijelaz na zimsko vrijeme, prazan popis).

Komponente Reacta se ne testiraju automatski (nije potrebno za opseg projekta). Cilj nije
postotak pokrivenosti, nego da su kritična pravila i sigurnost dokazani testom.

### Faza 0 — Priprema okoline

1. Instalirati: .NET 10 SDK, Node.js LTS, Git, editor (VS Code / Rider / Visual Studio), Bruno.
   MySQL 9.1 je već instaliran.
2. Napraviti **public** GitHub repozitorij `student-planner`, klonirati ga i dodati
   `.gitignore` (Node + VisualStudio predlošci + `storage/uploads/`, `wwwroot/` build),
   `.editorconfig`, `.prettierrc`.
3. Kopirati ovaj dokument u `docs/PLAN.md` i `CLAUDE.md` u korijen repozitorija.

**Gotovo kada:** repozitorij je na GitHubu s dokumentacijom.

### Faza 1 — Kostur (frontend ↔ backend ↔ baza)

1. **MySQL:**
   - Dodati `C:\Program Files\MySQL\MySQL Server 9.1\bin` u PATH; u novom PowerShellu provjeriti `mysql --version`.
   - Prijaviti se kao root (`mysql -u root -p`) i napraviti baze i **zasebnog korisnika za aplikaciju**
     (aplikacija ne koristi root):
     ```sql
     CREATE DATABASE studentplanner CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
     CREATE DATABASE studentplanner_test CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
     CREATE USER 'studentplanner'@'localhost' IDENTIFIED BY '<lozinka>';
     GRANT ALL PRIVILEGES ON studentplanner.* TO 'studentplanner'@'localhost';
     GRANT ALL PRIVILEGES ON studentplanner_test.* TO 'studentplanner'@'localhost';
     ```
2. Backend:
   ```bash
   cd backend
   dotnet new sln -n StudentPlanner --format sln   # .NET 10 bi inače napravio .slnx
   dotnet new webapi --use-controllers -n StudentPlanner.Api -o StudentPlanner.Api
   dotnet sln add StudentPlanner.Api
   dotnet new tool-manifest                       # backend/dotnet-tools.json
   dotnet tool install dotnet-ef --version <verzija EF Corea u projektu>
   cd StudentPlanner.Api
   dotnet add package MySql.EntityFrameworkCore
   dotnet add package Microsoft.EntityFrameworkCore.Design --version <verzija EF Corea u projektu>
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=studentplanner;User=studentplanner;Password=<lozinka>"
   ```
   Nakon kloniranja na drugom računalu: `cd backend && dotnet tool restore`.
3. `AppDbContext` (`options.UseMySQL(...)` — pazi, `MySQL` velikim slovima). Bez trajne migracije:
   prva prava migracija `Initial` dolazi u Fazi 2 (u `backend/StudentPlanner.Api`:
   `dotnet ef migrations add Initial`, `dotnet ef database update`; `dotnet ef` pokreće lokalni
   alat iz manifesta).
   **Odmah provjeriti** da provider ispravno mapira `DateOnly` i `TimeOnly` (potrebni za rokove i
   raspored) jednom malom testnom tablicom. Ako ne, koristiti `DateTime`/`TimeSpan` i zapisati odluku.
   *Rezultat (Faza 1):* provider zapisuje u `DATE`/`TIME`, ali ih ne zna pročitati kao
   `DateOnly`/`TimeOnly` → riješeno globalnim value converterima (odluka D20). Testna migracija
   je poništena (`database update 0` + `migrations remove`), pa je prva prava migracija `Initial` u Fazi 2.
4. `GET /api/v1/health` (provjerava i bazu), OpenAPI + Scalar, globalni middleware za greške.
5. Frontend:
   ```bash
   npx create-vite@latest frontend --template react-ts   # u PowerShellu bez "npm create … --"
   cd frontend && npm install
   npm install tailwindcss @tailwindcss/vite react-router-dom @tanstack/react-query date-fns @fontsource-variable/inter
   npm install -D prettier
   npx shadcn@latest init -t vite -b radix -p nova      # zatim Geist → Inter u globals.css
   npx shadcn@latest add card badge
   ```
   *Rezultat (Faza 1):* predložak sada dolazi s oxlintom (umjesto ESLinta) i TypeScriptom 7 → zadržano (D21).
6. `vite.config.ts`: proxy `/api` → backend. Početna poziva `/api/v1/health` i prikazuje status.

**Gotovo kada:** obje aplikacije rade, frontend dobiva odgovor iz backenda, a backend iz baze.

### Faza 2 — Prijava, uloge, početna stranica i Google PoC

Faza se radi u pet featurea, svaki sa svojim testovima i commitom (12.1):

1. **2.1 Identity i auth endpointi (backend):** Identity
   (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`), `AppUser`, prva migracija `Initial`,
   seed uloga (Student, Urednik, Admin), kolačić s **401/403 umjesto preusmjeravanja**
   (`SameAsRequest`, D22), globalni `[Authorize]`, pravila lozinke; `register` (201, bez
   automatske prijave), `login`, `logout`, `me`. Testna baza se briše i migrira na početku
   pokretanja testova; integracijski testovi u jednoj zajedničkoj `[Collection]`.
   Testovi: registracija, validacija `400`, zauzet e-mail `409`, kriva lozinka `401`,
   neprijavljeni `401` (ne `302`), odjava, deaktiviran korisnik se ne može prijaviti.
2. **2.2 Sigurnosno učvršćivanje (backend):** seed demo korisnika (Admin, Urednik, Student;
   lozinke iz user-secrets), lockout, rate limiting (`429`), header `X-Requested-With`,
   trenutna deaktivacija / promjena uloge (security stamp, 10.2). Testovi: `429`, lockout,
   Student na adminu `403`. `LockoutEnd` (`DateTimeOffset` u stupcu `datetime`) Oracleov
   provider čita ispravno — provjereno lockout testom, converter nije potreban.
3. **2.3 Prijava na frontendu:** React Router, `/login`, `/register`, `apiClient` (401 → `/login`),
   `ProtectedRoute`, `RoleRoute`, `AppLayout` sa sidebarom (6.2).
   *Rezultat:* paket `react-router` (v7; `react-router-dom` nije potreban); vlastiti mali Sidebar
   umjesto shadcnove `Sidebar` komponente; administracija koristi isti `AppLayout` (zaseban
   `AdminLayout` nije potreban); pretraga i „+ Novo“ u topbaru dolaze u Fazi 3. Nakon
   registracije korisnik ide na prijavu s upisanim e-mailom. Vitest uveden (`npm run test`).
   „401 → /login“ nije u `apiClient`u nego u `lib/queryClient.ts`: svaki 401 završava sesiju
   (`lib/session.ts`: korisnik = null, privatni podaci iz cachea obrisani), a `ProtectedRoute`
   preusmjerava na `/login` i pamti stranicu za povratak. Odjava ponovno učitava stranicu na
   `/login` (briše sve iz memorije preglednika). Odluka D26.
4. **2.4 Javna početna stranica** (6.3); zamjenjuje privremenu karticu stanja iz Faze 1.
   *Rezultat:* `LandingLayout` (zaglavlje s linkovima na sekcije, podnožje) i `features/landing/`
   (hero, 6 mogućnosti, 4 koraka, poziv na registraciju). Kartica stanja (`features/health/`)
   uklonjena s frontenda; `GET /api/v1/health` na backendu ostaje. Screenshot dashboarda
   (6.3, točka 4) dodaje se u Fazi 4 (vidi tamo).
5. **2.5 Google PoC:** postaviti Google Cloud projekt (11.3) i u testnoj ruti proći OAuth i
   ispisati 5 nadolazećih događaja. Kod ne mora biti lijep, cilj je dokaz da radi.
   *Rezultat:* **Google OAuth dokazano izvediv — plan B (11.7) nije potreban.** Google Cloud
   projekt i OAuth klijent (Testing, `calendar.readonly`, redirect preko Vite adrese) postavljeni;
   `GET /integrations/google/connect` (state u `HttpOnly` kolačiću, 10 min) → Google →
   `GET /integrations/google/callback` (state provjeren u konstantnom vremenu i vrijedi jednom)
   vraća 5 nadolazećih događaja iz primarnog kalendara. Token se u PoC-u ne sprema; adrese su već
   konačne (9.2), pa u Fazi 6 `GoogleCalendarPocController`/`Service` zamjenjuje prava integracija
   (enkriptirani refresh token, status veze, odspajanje, prikaz u kalendaru). PoC je uklonjen u 6.1.

**Gotovo kada:** početna stranica je gotova, korisnik se registrira, prijavi i odjavi,
zaštićene rute su zaštićene, a Google OAuth je dokazano izvediv (ili je odlučeno ići na plan B).

### Faza 3 — Semestri, kolegiji, raspored i zadaci

Faza se radi u šest featurea; svaki ima backend, frontend (gdje ga ima), testove i svoj commit
(12.1). Svaki endpoint s privatnim podacima ima **integracijski test vlasništva** (10.4: tuđi
zapis → `404`) na bazi `studentplanner_test`.

1. **3.1 Semestri:** globalni UTC converter za `DateTime` (D27, prije prvog DTO-a s `…AtUtc`);
   entitet `Semester` + migracija; zajednički `ServiceResult` za servise; pravila 7.6
   (status iz datuma, bez preklapanja, trenutni semestar — D32; trajanje i naziv — D29);
   `GET/POST /semesters`, `GET /semesters/current`, `GET/PUT/DELETE /semesters/{id}`; frontend
   stranica Semestri (tekući i nadolazeći / završeni, forma s biračem datuma, brisanje s potvrdom).
2. **3.2 Kolegiji:** entitet `Course` + migracija, CRUD, `GET /courses?semesterId=`; brisanje
   semestra briše i njegove kolegije (8.3, D34 — potvrda brisanja to navodi, npr. „i 5 kolegija“);
   frontend: kolegiji unutar semestra, osnovna stranica kolegija.
   *Rezultat:* `CourseService`/`CoursesController` (tuđi kolegij `404`, tuđi ili nepostojeći
   semestar u tijelu `400` uz `SemesterId`); `SemesterResponse.courseCount` za potvrdu brisanja;
   kolegiji na stranici „Semestri i kolegiji“ unutar kartice semestra („Dodaj kolegij“) i
   stranica `/app/courses/:id` (uređivanje, brisanje; raspored 3.3, zadaci 3.6). Odluka D35.
3. **3.3 Raspored kolegija:** `CourseScheduleSlot` + migracija, CRUD pod `/courses/{id}/schedule`
   (`EndTime > StartTime`, parni/neparni tjedan); prikaz i uređivanje na stranici kolegija.
   Generiranje termina u kalendaru je Faza 4.
   *Rezultat:* `ScheduleService`/`CourseScheduleController` (tuđi ili nepostojeći kolegij i
   termin drugog kolegija `404`; kraj ≤ početak `400` uz `EndTime`); enum `Weekday` (pon = 1 … ned = 7);
   brisanje kolegija i semestra kaskadno briše raspored; kartica „Raspored“ na stranici kolegija
   (dodavanje, uređivanje, brisanje s potvrdom; izbornik vremena u koracima od 15 min). Odluka D36.
4. **3.4 Zadaci — backend:** `TaskItem` + `Subtask` + migracija, CRUD, `PATCH /tasks/{id}/status`
   (`CompletedAtUtc`), filtri, pretraga, straničenje; pravila 7.1 i 7.2 („kasni“, „hitno“) uz
   unit testove.
   *Rezultat:* `TaskRules` (čiste funkcije 7.1/7.2 i `CompletedAtUtc`, unit testovi), `TaskQuery`
   (filtri, pretraga, poredak u bazi), `TaskService`/`TasksController`, `SubtaskService`/
   `SubtasksController`; `UserClock.NowAsync` (lokalno „sada“); popis vraća `isOverdue`/`isUrgent`,
   kolegij (naziv, boja) i broj podzadataka; tuđi zadatak `404`, tuđi kolegij u tijelu `400` uz
   `CourseId`; brisanje kolegija/semestra zadacima postavlja `CourseId = null`. Odluka D37.
5. **3.5 JSON Schema + Bruno:** validacija `POST /tasks` shemom (9.3), `GET /schemas/create-task`,
   Bruno kolekcija u `api-tests/` s valjanim i nevaljanim primjerom.
   *Rezultat:* paket **JsonSchema.Net 9.7.1**; `Schemas/create-task.schema.json` (draft 2020-12);
   `JsonSchemaValidator` (singleton, sheme se učitaju pri pokretanju — neispravna shema ruši
   pokretanje) i filter `[ValidateJsonSchema]` koji provjerava tijelo **prije** DTO-a; greške s istim
   ključevima kao DataAnnotations (`Title`, `Subtasks[0].Title`); `SchemasController`
   (`GET /api/v1/schemas/create-task`). Bruno kolekcija: prijava (lozinka iz `api-tests/.env`, nije u
   gitu), popis, valjan i nevaljan `POST`, dohvat i brisanje stvorenog zadatka, shema, odjava i `401`.
   Odluka D38.
6. **3.6 Zadaci — frontend:** popis s filtrima i pretragom, kartica zadatka (tagovi, „Kasni“),
   forma, detalj s podzadacima, zadaci na stranici kolegija; pretraga i „+ Novo“ u topbaru (2.3).
   *Rezultat (3.6a — popis i forma):* `features/tasks/` — stranica Zadaci (filtri u adresi:
   status Otvoreni/Završeni/Otkazani/Svi, vrsta, prioritet, kolegij, „Samo hitni“, pretraga;
   straničenje po 20), kartica (kolegij, tagovi, „Kasni“, rok s „za N dana“, procjena, napredak
   podzadataka, status u izborniku), forma u prozoru (rok s „cijeli dan“ ili vremenom u koracima od
   15 min, podzadaci pri stvaranju), brisanje s potvrdom; pretraga i „+ Novo“ u topbaru; shadcn
   `textarea`. Potvrde brisanja kolegija/semestra kažu da zadaci ostaju bez kolegija. Odluka D39.
   *Rezultat (3.6b — detalj i stranica kolegija):* stranica `/app/tasks/:id` (naslov na kartici je
   link): tagovi, promjena statusa, uređivanje, brisanje s potvrdom; kartica „Podaci“ (kolegij kao
   link, rok s „za N dana“, procjena, opis, kad je dodan i završen) i kartica „Podzadaci“ (napredak,
   kvačica „gotovo“, preimenovanje u retku, brisanje, dodavanje, najviše 50). Na stranici kolegija
   kartica „Zadaci“: do 5 otvorenih zadataka, „Dodaj zadatak“ s odabranim kolegijem i „Prikaži sve
   otvorene (N)“ na filtrirani popis. Id iz adrese provjerava `parsePositiveInt` (`lib/positiveInt.ts`,
   koriste ga i filtri). shadcn `checkbox`; testovi pokreću se u zoni `Europe/Zagreb`. Odluka D41.

**Gotovo kada:** pun CRUD radi kroz sučelje, podaci ostaju nakon restarta, sigurnosni testovi prolaze.

### Faza 4 — Kalendar, dashboard i ocjene

1. `CalendarEvent` + CRUD.
   *Rezultat:* `EventRules` (oznaka zone, UTC na minutu, raspon godina, najviše 14 dana; unit testovi),
   `EventService`/`EventsController` (`POST /events`, `GET/PUT/DELETE /events/{id}`); tuđi događaj `404`,
   tuđi ili nepostojeći kolegij u tijelu `400` uz `CourseId`; brisanje kolegija ili semestra događaju
   postavlja `CourseId = null`; nema `GET /events` (popis kroz `/calendar`, 4.2); Bruno mapa
   „4 Calendar“. Odluka D42.
2. `CalendarService`: spajanje izvora (bez Googlea za sada), generiranje termina rasporeda (7.5).
   Unit testovi za generiranje (parni/neparni tjedan, promjena ljetnog/zimskog vremena).
   *Rezultat:* `LectureOccurrences` (datumi termina u tjednima semestra) i `LocalTimeConverter`
   (lokalno → UTC po danu, preskočeni i dvostruki sat), oba s unit testovima; `CalendarItems`
   (zajednički oblik stavke), `CalendarService`/`CalendarController` (`GET /calendar`);
   `UserClock.ZoneAsync`; `sources.google` je do Faze 6 `notConnected`; Bruno zahtjev u mapi
   „4 Calendar“. Odluka D43.
3. Frontend kalendar: FullCalendar (`daygrid`, `timegrid`, `interaction`), stilovi izvora (6.1),
   klik na prazan termin otvara formu događaja, klik na stavku otvara detalj.
   *Rezultat:* paketi **@fullcalendar/react, core, daygrid, timegrid, interaction 6.1.22**;
   `features/calendar/`: `CalendarPage` (tjedan i mjesec), `CalendarItemContent` (izgled po izvoru),
   `calendarItems` (stavka → FullCalendar, boja, naslov, opis, link), `eventCategories` (paleta),
   forma događaja (`EventFormDialog`/`EventFormLoader`/`EventForm`/`EventTimeFields`/
   `EventDeleteButton`, `eventSchema`, `eventFormValues`, `eventTimes`); `lib/colors`
   (čitljiva boja teksta); Vitest testovi za mapiranje, shemu i pretvorbu vremena; demo događaji
   (`DemoData.Events`). Odluka D44.
4. `GET /dashboard` prema pravilima 7.2–7.4 + unit testovi pravila.
   *Rezultat:* `DashboardRules` (ispiti 7.4, „na vrijeme“ i postotak, tjedan po lokalnom danu; unit
   testovi), `DashboardService`/`DashboardController` (`GET /dashboard`), DTO-i u `Dtos/Dashboard/`;
   hitni kroz `TaskQuery` (zajednička projekcija `ToListRows`), današnji raspored kroz
   `CalendarService.ItemsAsync`; integracijski testovi i vlasništvo; Bruno zahtjev „Dashboard“ u
   mapi „4 Calendar“ (preimenovana iz „4 Events“, jer sadrži događaje, kalendar i dashboard). Odluka D45.
5. Dashboard prema 6.2 (Recharts za grafove). **Kad je gotov:** screenshot dashboarda dodati
   na javnu početnu stranicu (6.3, točka 4 — izostavljeno u 2.4 jer dashboard tada nije postojao).
   *Rezultat:* paket **recharts 3.11**; `features/dashboard/`: `DashboardPage` (lijevo hitni,
   ispiti i produktivnost, desno „Danas“), `UrgentTasksSection` (`TaskCard` samo s promjenom
   statusa), `ExamCountdown`, `ProductivitySection` (`TodayProgressChart` prsten, `WeekChart`
   stupci, `OnTimeStat` broj), `TodaySchedule`/`TodayScheduleItem`, `NoSemesterBanner`,
   `dashboardFormat` (tekstovi i oznake, Vitest); `TaskCard` bez izbornika kad nema radnji
   (`TaskCardMenu`); promjene zadataka osvježavaju i dashboard; Kalendar i Dashboard se učitavaju
   tek kad se otvore (`routes/lazyPages`, `LazyRoute` s `PageErrorBoundary` ako preuzimanje ne uspije); povratak „natrag“ prihvaća i dashboard `/app`; `landing/DashboardPreviewSection` (screenshot iz
   `src/assets/dashboard.png`, bez datoteke se ne prikazuje). Odluka D46.
6. Ocjene: `PUT /courses/{id}/grade`, `GET /grades/summary`, stranica Ocjene (7.7).
   *Rezultat:* `GradeRules` (položen, težinski prosjek na dvije decimale, ostvareni ECTS; unit
   testovi), `CourseService.SetGradeAsync` + `PUT /courses/{id}/grade`, `GradeService`/`GradesController`
   (`GET /grades/summary`), integracijski testovi i vlasništvo, Bruno mapa „5 Grades“ (Logout je tada
   „6 Logout“, od 5.1 „7 Logout“); demo prošli semestar dobiva pali i neocijenjeni kolegij; `features/grades/`:
   `GradesPage` (odabir semestra ili ukupno u adresi, pločice, tablica s izbornikom ocjene),
   `CourseGradeField` na stranici kolegija, `gradeFormat`/`gradeSemester` (Vitest). Odluka D47.

**Gotovo kada:** kalendar prikazuje događaje, rokove i predavanja; dashboard i ocjene
prikazuju stvarne podatke po pravilima iz poglavlja 7.

### Faza 5 — Obavijesti, CMS i admin

Podijeljena na 7 koraka (dogovor 2026-12-11), kao Faza 4: za svaku cjelinu prvo backend, pa
frontend; upload slike je zaseban korak jer je prvi na popisu za rezanje (2.4).

1. `Announcement`, `AnnouncementCategory` + migracija; CRUD kategorija.
   *Rezultat:* `Announcement`, `AnnouncementCategory`, `AnnouncementStatus` i migracija
   `AddAnnouncements` (jedinstveni slugovi, indeks `(Status, PublishedAtUtc)`, FK `Restrict`, tri
   početne kategorije kroz `HasData`); `SlugRules` (unit testovi); `AnnouncementCategoryService`,
   `AnnouncementCategoriesController` (`GET /announcement-categories`) i
   `AdminAnnouncementCategoriesController` (CRUD `/admin/announcement-categories`,
   `Roles.EditorOrAdmin`); integracijski testovi (uspjeh, `400`, `404`, `409`, Student `403`,
   neprijavljeni `401`); Bruno mapa „6 Announcements“ (Logout je sada „7 Logout“). Odluke D48, D49.
2. Čitanje (samo `Published`) i CMS endpointi (Urednik/Admin), najnovija obavijest u `GET /dashboard`.
   *Rezultat:* `AnnouncementRules` (prijelazi statusa; unit testovi),
   `AnnouncementSlugs` (jedinstven slug iz naslova), `AnnouncementMapping` (EF projekcije u DTO-e),
   `AnnouncementService`/`AnnouncementsController` (`GET /announcements`, `GET /announcements/{slug}`),
   `AdminAnnouncementService`/`AdminAnnouncementsController` (CRUD, `publish`, `withdraw`,
   `Roles.EditorOrAdmin`); `GET /dashboard` vraća `latestAnnouncement`; `DemoAnnouncementSeeder`
   (demo Urednik); integracijski testovi za čitanje i CMS (uključujući „objavi → student vidi,
   povuci → nestane“ i Student `403`); Bruno zahtjevi u „6 Announcements“ i provjera
   `latestAnnouncement` u „Dashboard“. Odluka D50.
3. Frontend čitanje: popis i detalj obavijesti (`/app/announcements`), traka najnovije obavijesti
   na dashboardu (6.2).
   *Rezultat:* `features/announcements/`: `announcementsApi` (tipovi i pozivi), `useAnnouncements`
   (popis, detalj, kategorije), `announcementFilters` (kategorija i stranica u adresi; Vitest),
   `AnnouncementsPage` (gumbi kategorija, kartice, straničenje po 10, prazno stanje i greška),
   `AnnouncementCard`, `AnnouncementMeta`, `AnnouncementCategoryFilter`, `AnnouncementDetailPage`
   (`/app/announcements/:slug`, sadržaj kao tekst s `whitespace-pre-wrap`, `404` → „Obavijest ne
   postoji“); `dashboard/LatestAnnouncementBanner` na vrhu dashboarda; `lib/dates.formatInstantDate`.
   Odluka D51.
4. Frontend CMS: `/admin/announcements` (forma, objavi/povuci/obriši) i kategorije.
   *Rezultat:* `features/admin/announcements/`: `adminAnnouncementsApi` (tipovi i pozivi CMS-a i
   kategorija), `useAdminAnnouncements` i mutacije (osvježavaju CMS, čitanje i dashboard),
   `announcementSchema` (ista pravila kao backend; Vitest), `announcementErrors` (hrvatske poruke
   prema statusu i `errors`; Vitest), `announcementStatus` (oznake, status i stranica u adresi;
   Vitest); `AdminAnnouncementsPage` (filtar statusa, tablica, straničenje po 20, prazna stanja,
   kartica kategorija desno), `AdminAnnouncementTable`/`Row`/`Menu` (Uredi, Objavi ili Povuci,
   Pogledaj kao student, Obriši uz potvrdu), `AdminAnnouncementStatusFilter`, `AnnouncementStatusBadge`; `AnnouncementEditorPage` i `AnnouncementEditor`
   (`/admin/announcements/new` i `/:id`, status s jednim dopuštenim prijelazom), `AnnouncementForm`
   (brojač znakova), `AnnouncementStatusActions`; `CategoryManager`, `CategoryRow`,
   `CategoryFormDialog`, `CategoryForm`; CMS stranice se učitavaju lijeno (`lazyPages`); `lib/paged` (zajednički `Paged<T>`), `isAppPath` prihvaća i `/admin/…`.
   Odluka D52.
5. Upload slike uz obavijest (10.3), backend i frontend. **Prvo što se reže** (2.4).
   *Rezultat:* `ImageFileRules` (tip po prvim bajtovima; unit testovi), `AnnouncementImageStorage`
   (nasumično ime, `storage/uploads`, postavka `Storage:UploadsPath`), `AnnouncementImageService`,
   `UploadImageRequest`, `POST`/`DELETE /admin/announcements/{id}/image`, `imageUrl` u CMS DTO-u i
   detalju za čitanje, brisanje obavijesti briše i sliku, `/uploads` u `Program.cs` nakon autorizacije
   (`nosniff`); integracijski testovi u zasebnoj klasi `AdminAnnouncementImageEndpointsTests`
   (privremena mapa za slike); Bruno „Upload image as student (403)“ i `fixtures/pixel.png`.
   Frontend: `apiPostForm` (FormData), `imageFile` (provjera prije slanja; Vitest),
   `AnnouncementImageField` u uređivanju, slika na detalju obavijesti, Vite proxy za `/uploads`.
   Odluka D53.
6. Admin korisnici (backend) s pravilima iz 10.2 (security stamp, zadnji admin).
   *Rezultat:* `UserAdminRules` (ne sebi, barem jedan aktivan Admin; unit testovi),
   `UserAdminService` (popis s JOIN-om na ulogu, promjena uloge i aktivnosti u transakciji, novi
   security stamp samo uz stvarnu promjenu), `AdminUsersController` (`Roles.Admin`), DTO-i u
   `Dtos/Admin/`; integracijski testovi `AdminUserEndpointsTests` (pretraga, straničenje, `%` i `_`
   doslovno, `400`, `404`, `409`, Student i Urednik `403`, neprijavljeni `401`) i u
   `SessionInvalidationTests` kroz API (promjena uloge i deaktivacija odjavljuju); Bruno mapa
   „7 Admin users“ (Logout je sada „8 Logout“). Odluka D54.
7. Frontend `/admin/users`.
   *Rezultat:* `features/admin/users/`: `adminUsersApi` (tipovi, pozivi, `ROLE_OPTIONS`),
   `useAdminUsers` (popis s `keepPreviousData`, mutacije upisuju odgovor u popis), `userFilters`
   (pretraga i stranica u adresi; Vitest), `userErrors` (poruke za 409 prema razlogu, 404, 400;
   Vitest), `AdminUsersPage`, `UserSearchForm`, `UserTable` (potvrda promjene uloge i
   deaktivacije), `UserRow` (vlastiti red zaključan, „(ti)“), `UserRoleSelect`, `UserStatusBadge`;
   lijeno učitana ruta; `ApiError.detail` (samo za odabir poruke). Odluka D55.

**Gotovo kada:** Urednik objavi obavijest i studenti je vide, zatim je povuče i ona nestane;
Admin promijeni ulogu i deaktivira korisnika, a promjena djeluje odmah.

### Faza 6 — Google Calendar

Faza se radi u šest koraka, svaki sa svojim testovima i commitom (12.1):

1. **6.1 Veza i OAuth tok (backend):** entitet `GoogleCalendarConnection` (8.1) i migracija
   `AddGoogleCalendarConnections`; pravi `connect` i `callback` u `Integrations/GoogleCalendar/`
   zamjenjuju PoC (2.5). Iz reviewa PoC-a: `prompt=consent` i provjera da refresh token nije `null`;
   provjera `token.Scope` (odznačen kalendar → `denied`, ne `unavailable`); `state` vezan uz
   prijavljenog korisnika (Data Protection nad `userId:state`); jedan `GoogleAuthorizationCodeFlow`
   za aplikaciju (singleton); timeout prema Googleu 5 s (11.5). Callback preusmjerava na Postavke
   s ishodom (D56). Staru PoC dozvolu, ako zatreba, ukloniti na myaccount.google.com/permissions.
2. **6.2 Status i odspajanje (backend):** `GET /integrations/google` (status, `googleEmail`),
   `DELETE /integrations/google` (briše vezu i opoziva token kod Googlea; neuspjeli opoziv ne
   sprječava brisanje); Bruno zahtjevi.
   *Rezultat:* status uvijek `200` (bez veze `notConnected`) s poljem `configured`; `DELETE` je
   idempotentan (`204`), opoziv pa brisanje, neuspjeli opoziv samo u log; `GoogleConnectionStatusService`;
   Bruno mapa „8 Google“, Logout je sada „9 Logout“. Odluka D57.
3. **6.3 Google izvor u `GET /calendar` (backend):** živi dohvat primarnog kalendara za raspon,
   `IMemoryCache` 5 min po korisniku i rasponu, timeout 5 s; greške i `sources.google` prema 11.5
   (opozvan token → `NeedsReconnect`). Dashboard ostaje bez Googlea (D56).
   *Rezultat:* `GoogleCalendarSource` (stanja, cache, prelazak u `NeedsReconnect`), `GoogleEventsClient`
   (jedan Google klijent, `UserCredential` po zahtjevu), `GoogleCalendarItems` (pretvorba); `unavailable`
   se pamti 1 min, odbijeni pozivi se ne prikazuju, novo polje `htmlLink`. Odluka D58.
4. **6.4 Stranica Postavke (frontend):** status veze, „Poveži“, „Odspoji“ (uz potvrdu), poruka
   nakon povratka s Googlea (`?google=`).
   *Rezultat:* `SettingsPage` s karticom Google Calendar u četiri stanja (nije povezano, povezano,
   treba ponovno povezati, nije postavljeno na serveru), poruka ishoda iz `?google=` koja se zatim
   miče iz adrese, odspajanje uz potvrdu osvježava i kalendar; nova boja `warning`. Odluka D59.
5. **6.5 Google u kalendaru (frontend):** sivi događaji s oznakom „G“, samo za čitanje, detalji s
   „Otvori u Google Calendaru“; banneri za `needsReconnect` i `unavailable`, diskretan poziv na
   povezivanje za `notConnected`.
   *Rezultat:* Google stavke svijetlosive s oznakom „G“ i „(bez naslova)“ za prazan naslov, klik otvara
   `GoogleEventDialog` (vrijeme, mjesto, „Otvori u Google Calendaru“), `GoogleSourceNotice` iznad
   kalendara prema `sources.google`; pravila u `googleSource.ts`, `googleEventFormat.ts` i `calendarItems.ts` (unit testovi).
   Odluka D60.
6. **6.6 Profil:** `PUT /auth/me` (ime, vremenska zona, 9.2) i forma na Postavkama (O2).
   *Rezultat:* `PUT /auth/me` (`200` `MeResponse`, `400` uz `DisplayName`/`TimeZoneId`, `401`),
   `TimeZoneRules` (samo IANA zona), kartica „Profil“ na Postavkama s kratkim popisom zona i upozorenjem
   kad se zona profila razlikuje od zone računala; Bruno „Update profile invalid time zone (400)“. Odluka D61.

**Gotovo kada:** Google događaji su vidljivi u kalendaru aplikacije, a opozvan token i
nedostupan Google ne ruše kalendar; korisnik mijenja ime i vremensku zonu.

### Faza 7 — Završno testiranje i predaja

Faza se radi u sedam koraka; korak s promjenom koda ima svoje testove i commit (12.1):

1. **7.1 Provjera stanja:** `dotnet build`/`dotnet test`, `npm run build`/`lint`/`test`/`format:check`
   bez grešaka; u gitu i u povijesti nema tajni ni `bin/`, `obj/`, `node_modules/`, `dist/`;
   `dotnet list package --vulnerable` i `npm audit` (zakrpe samo unutar postojećih verzija, bez
   prelaska na .NET 11). Commit samo ako se nešto nađe.
2. **7.2 Build za predaju (jedan port, D62):** `npm run build:wwwroot` gradi React izravno u
   `backend/StudentPlanner.Api/wwwroot`, a `dotnet run --launch-profile wwwroot` poslužuje
   aplikaciju i API na `http://localhost:5282`; React rute rade i nakon osvježavanja stranice.
3. **7.3 Demo podaci:** provjeriti seed prema potrebama videa (semestar, 5–6 kolegija s
   rasporedom, 20-ak zadataka u raznim statusima i završenih za produktivnost, nekoliko ocjena,
   3–4 obavijesti) i dodati samo ono što nedostaje. *Većinom napravljeno ranije:*
   `DemoDataSeeder` (D40), `DemoAnnouncementSeeder` (D50). *Dopunjeno u 7.3 (D40):* zadaci završeni
   ovaj tjedan (dashboard nije prazan) i šest izmišljenih studenata bez lozinke za admin popis.
4. **7.4 Ručni prolaz:** popis ručnih provjera u `docs/testing.md` (svi tokovi kao Student,
   Urednik i Admin; 1366×768 i 1920×1080; prazna stanja; poruke grešaka), proći ga na buildu iz
   7.2; svaki nađeni problem je zaseban mali `fix(...)` commit.
5. **7.5 Dokumentacija:** ER dijagram u `docs/` (Mermaid) i `docs/testing.md` (strategija iz
   12.2, pokretanje testova, sigurnosni testovi iz 10.4 s nazivima test klasa, Bruno).
   *Napravljeno:* [`docs/er-diagram.md`](er-diagram.md), [`docs/testing.md`](testing.md).
6. **7.6 SQL dump:** iz **čiste baze** (migracije + demo podaci), nikad iz razvojne baze (u njoj
   su stvarni računi i Google token), format kao u profesorovom primjeru:
   `mysqldump -u studentplanner -p --routines --no-tablespaces studentplanner > database/studentplanner.sql`
   *Napravljeno (D63):* privremena baza `studentplanner_predaja` (migracije + jedno pokretanje
   backenda s lozinkom demo računa koja se predaje kroz LMS, D63), dump s `--result-file` (PowerShell 5.1 `>` piše
   UTF-16), provjera uvozom u drugu praznu bazu i prijavom demo studenta; upute za uvoz u README-u.
7. **7.7 Usklađivanje s profesorovim uputama:** mala poboljšanja koja upute traže, u tri commita.
   *Napravljeno (D64):* pretraga obavijesti, Urednik mijenja samo svoje obavijesti, kategorije samo
   Admin. *Napravljeno (D65):* promjena lozinke na Postavkama (odjava svih sesija), vrijeme zadnjeg
   dohvata Googlea u kalendaru, javna stranica „O projektu“ (`/about`). *Napravljeno (D66):*
   API dokumentacija [`docs/api/`](api/README.md), tablica scenarija iz uputa (poglavlje 13 uputa) s
   očekivanim i dobivenim rezultatom u [`docs/testing.md`](testing.md#scenariji-iz-uputa), novi brojevi testova.
8. **7.8 README i provjera na drugom računalu:** preduvjeti, tajne, pokretanje, uvoz dumpa, demo
   računi, sekcija „Korišteni alati“; projekt se klonira na laptop i pokrene samo prema README-u.
   *Napravljeno:* README preuređen za ocjenjivača (uloge, opis Google integracije, „Pokretanje (za
   ocjenjivanje)“ u 6 koraka s SQL-om za bazu i korisnika, uvoz dumpa, user-secrets, jedan port; razvoj,
   testovi, tablica „Rješavanje problema“, tehnologije s verzijama i korišteni alati uz AI). Slijedi
   provjera na laptopu.

**Gotovo kada:** druga osoba može klonirati repozitorij i pokrenuti projekt samo prema README-u.

### Faza 8 — Dodatno (ako ostane vremena)

Redoslijed iz 2.2.

---

## 13. Predaja projekta — checklista

Prema uputama profesora. **Ako ijedna stavka nedostaje, projekt se smatra nepotpunim.**

### Projekt
- [ ] Sve stranice, forme i funkcionalnosti rade bez grešaka
- [ ] Cijeli kod na **public** GitHub repozitoriju, uključujući `database/studentplanner.sql`

### Video
- [ ] **Google račun ponovno povezan** neposredno prije snimanja (vidi 11.5)
- [ ] Snimljeno (OBS Studio / ShareX / Loom), `.mp4`
- [ ] Prikazuje: pokretanje, početnu stranicu, registraciju/prijavu, dashboard, semestar i
      kolegij s rasporedom, CRUD zadataka, kalendar s Google događajima, ocjene, obavijesti,
      CMS, admin, JSON Schema (valjan/nevaljan zahtjev u Brunu)
- [ ] YouTube, **Unlisted ili Public** (nikako Private), naslov
      `Ime Prezime – Napredno web projektiranje web servisa – StudentPlanner`

### Datoteka s linkovima
- [ ] Naziv: `Ime Prezime - Napredno web projektiranje web servisa.txt`
- [ ] Sadržaj:
  ```text
  Ime i prezime: Ime Prezime
  Predmet: Napredno web projektiranje web servisa
  Naziv projekta: StudentPlanner

  GitHub: https://github.com/<korisnik>/student-planner
  YouTube: https://youtube.com/watch?v=<id>

  Testni računi (iz database/studentplanner.sql):
  student@studentplanner.hr, urednik@studentplanner.hr, admin@studentplanner.hr
  Lozinka: <lozinka demo računa>
  ```

### Seminar (obavezan za samostalni rad)
- [ ] 6–7+ stranica: uvod, teorijski dio, analiza, metodologija, zaključak
- [ ] Tema vezana uz kolegij, **ali NE o ovom projektu**. Ideje: OAuth 2.0 i OpenID Connect ·
      REST vs GraphQL vs gRPC · sigurnost web API-ja (OWASP API Security Top 10) ·
      JSON Schema i ugovori API-ja · WebSockets i komunikacija u stvarnom vremenu
- [ ] `.docx`

### Moodle
- [ ] `.txt` s linkovima
- [ ] Seminar (`.docx`)

### MS Teams (kanal grupe → Datoteke)
- [ ] Video (`Ime_Prezime_projekt.mp4`) ili dokument s YouTube linkom ako je prevelik
- [ ] 5–6 screenshota, barem jedan po stranici (`pocetna.png`, `dashboard.png`,
      `kalendar.png`, `kolegij.png`, `ocjene.png`, `obavijesti.png`, `admin.png`)
- [ ] Link na GitHub i YouTube
- [ ] Seminar (`.docx`)

---

## 14. Dnevnik odluka

| # | Odluka | Razlog |
|---|---|---|
| D1 | React + TS + Vite / ASP.NET Core (.NET 10) / MySQL 9.1 | Profesor dopušta bilo koji stack, C# poznat s faksa |
| D2 | Backend je jedan projekt s mapama | Opseg; lakše za objasniti; odgovornosti ipak odvojene |
| D3 | **MySQL 9.1** s Oracleovim providerom `MySql.EntityFrameworkCore` (ne Pomelo) | Već instaliran, profesorov primjer koristi MySQL dump; Oracleov provider podržava EF Core 10, Pomelo ne. Rezerva: PostgreSQL (kod se gotovo ne mijenja) |
| D4 | Ista adresa za frontend i API (Vite proxy / `wwwroot`) | Kolačići bez CORS/CSRF komplikacija |
| D5 | Kolačić umjesto JWT-a | Jednostavnije i sigurnije za SPA na istoj adresi |
| D6 | Ispit, kolokvij, seminar = `TaskItem` s `Type` | Nema dupliciranja rokova |
| D7 | Google Calendar: **čitanje i prikaz u aplikaciji**, PoC u Fazi 2 | Korisnik želi sve vidjeti u aplikaciji; rani PoC smanjuje rizik |
| D8 | Tuđi resurs vraća `404` | Ne otkriva postojanje tuđih zapisa |
| D9 | Samo desktop | Fokus na funkcionalnosti; mobilni prikaz naknadno |
| D10 | Novi projekt od nule; stari prototip samo vizualna referenca | Stari je bio statični mockup s ručnim CSS-om |
| D11 | Sve iza prijave osim početne stranice; vijesti postaju „Obavijesti i savjeti“ unutar aplikacije | Osobni planer; CMS se uklapa u aplikaciju umjesto da visi sa strane |
| D12 | Rok = lokalni datum + opcionalno vrijeme | „Rok u petak“ je kalendarski pojam; izbjegava UTC/DST greške |
| D13 | Raspored predavanja generiran u letu iz termina + datuma semestra | Jednostavnije od općih ponavljajućih događaja |
| D14 | `PUT` za izmjene, `PATCH` samo za uske akcije (status) | Izbjegava dvosmislenost `null` u djelomičnom updateu |
| D15 | Nema `TaskStatusHistory`; metrike iz `CompletedAtUtc` | Sve definirane metrike rade bez povijesti |
| D16 | iCal feed prema van odbačen; iCal uvoz ostaje kao plan B za Google | Cilj je prikaz unutar aplikacije, ne izvoz |
| D17 | Integracijski testovi na zasebnoj lokalnoj MySQL bazi `studentplanner_test` | Testovi na pravoj bazi, bez Dockera |
| D18 | Aplikacija se spaja zasebnim MySQL korisnikom, ne rootom | Načelo najmanjih ovlasti |
| D19 | API vraća standardne (engleske) ProblemDetails naslove; frontend korisniku prikazuje vlastite poruke na hrvatskom prema statusnom kodu i polju `errors` | API ostaje standardan i neovisan o jeziku; svi tekstovi za korisnika na jednom mjestu (frontend) |
| D20 | `DateOnly`/`TimeOnly` ostaju u modelu (stupci `DATE`/`TIME`); value converteri `DateOnly`↔`DateTime` i `TimeOnly`↔`TimeSpan` (`Data/Converters/`) registrirani su **globalno** u `AppDbContext.ConfigureConventions`, pa automatski vrijede za sva (i nullable) svojstva tih tipova, bez konfiguracije po entitetu | `MySql.EntityFrameworkCore` 10.0.12 zapisuje ispravno, ali čitanje pada (`InvalidCastException`: driver vraća `DateTime`/`TimeSpan`). Provjereno: round-trip, `NULL`, filtriranje i sortiranje u SQL-u (`DATE '…'`, `TIME '…'`). `TIME` je bez razlomka sekunde. Nije provjereno: članovi poput `.Year`/`.DayOfWeek` nad stupcem u LINQ-u — po potrebi računati u C#-u. Bolje od prelaska na `DateTime`/`TimeSpan`, jer model ostaje točan (D12) |
| D21 | Frontend linter je **oxlint** (s pravilima `react/rules-of-hooks` i `react/exhaustive-deps`), ne ESLint; TypeScript 7 iz Vite predloška | Vite predložak (create-vite, 2026.) dolazi s oxlintom i TS 7; oxlint ima ista pravila za React hookove, znatno je brži i nema zasebnu konfiguraciju pluginova. `npm run lint` radi jednako, pa se ostatak plana ne mijenja |
| D22 | Kolačić za prijavu: `HttpOnly`, `SameSite=Lax`, `SecurePolicy = SameAsRequest` (ne `Always`) | Lokalno backend radi na `http` (iza Vite proxyja), a preglednik `Secure` kolačić ne šalje preko http-a. Na https-u (produkcija) kolačić je automatski `Secure`, pa zahtjev iz 10.1 ostaje ispunjen |
| D23 | Uloge (Student, Urednik, Admin) upisuju se **kroz migraciju** (`HasData`, fiksni `Id` i `ConcurrencyStamp`); demo korisnici kroz seeder pri pokretanju (2.2) | Svaka baza nakon `database update` ima uloge, a pokretanje aplikacije ne ovisi o dostupnosti baze (health i dalje javlja `503`). Fiksne vrijednosti sprječavaju lažne promjene u novim migracijama. Demo korisnici trebaju lozinke iz user-secrets, pa ne mogu u migraciju |
| D24 | E-mail pri registraciji smije sadržavati samo engleska slova, brojke i `. _ - + @` | Korisničko ime je e-mail, a Identity u korisničkom imenu zadano dopušta upravo te znakove; bez pravila bi „ana.anić@…“ prošao provjeru oblika i pao tek u Identityju s nejasnom greškom. Hrvatski e-mailovi u praksi ne koriste dijakritike. Greška ide u `errors.Email`, a frontend prikazuje hrvatsku poruku uz polje |
| D25 | Zaključan račun pri prijavi vraća **`429`** (ne `401`), kao i rate limit; oba s headerom **`Retry-After`**. Zahtjev bez `X-Requested-With` vraća **`400`** (za sve POST/PUT/PATCH/DELETE, ne samo `/api`). ProblemDetails bez standardnog naslova dobiva engleski naziv statusa (npr. „Too Many Requests“) | `429`: korisnik treba znati zašto ne može ući („Previše neuspjelih pokušaja, pokušaj za 5 minuta“); to otkriva postojanje računa, ali to ionako otkriva registracija (`409`). `Retry-After`: zaključavanje traje 5 min, a rate limit najviše 1 min, pa frontend vrijeme u poruci uzima iz headera. `400`: kao ugrađena antiforgery zaštita u ASP.NET-u. Naslov: okvir nema zadani naslov za `429`, a D19 traži standardni engleski |
| D26 | Frontend sesija: trenutni korisnik je u TanStack Query cacheu (`['auth','me']`), ne u `localStorage`; svaki `401` završava sesiju (`lib/session.ts`; i `401` na `/auth/me`, koji vraća `null`), a `ProtectedRoute`/`GuestRoute` preusmjeravaju prema njemu; prijava briše podatke prethodnog korisnika; **odjava ponovno učitava stranicu** na `/login`, ali samo kad je uspjela ili je sesija već istekla (`401`) — kod mrežne greške ili `500` kolačić je još valjan, pa se prikazuje „Odjava nije uspjela“. Vlastiti mali Sidebar; administracija u istom `AppLayout`u | Jedno mjesto istine o prijavi, bez tajni u pregledniku (kolačić je `HttpOnly`). Ponovno učitavanje kod odjave najjednostavnije i bez utrka briše sve podatke prethodnog korisnika iz memorije. Gotova shadcn `Sidebar` komponenta je velika (mobilni prikaz, sklapanje), a to ne treba (D9) |
| D27 | Svaki `DateTime` iz baze čita se kao **UTC** (`Kind = Utc`) — globalni converter u `AppDbContext.ConfigureConventions` (`Data/Converters/UtcDateTimeConverter.cs`), po uzoru na D20; u modelu se `DateTime` koristi samo za trenutke (`…AtUtc`) | MySQL `datetime` ne pamti vremensku zonu, pa ga driver čita kao `Unspecified` i JSON izlazi bez `Z`; frontend bi takvo vrijeme protumačio kao lokalno i pomaknuo ga za sat-dva |
| D28 | ~~Ručno aktiviranje i arhiviranje semestra (pravila aktivnog semestra)~~ — **zamijenjeno odlukom D32** | Iz ručnog testa: „Postavi kao aktivan“ i „Arhiviraj“ duplirali su ono što datumi već govore (tekući / završen) |
| D29 | Semestar: trajanje **12–18 tjedana** (uobičajeno 16; kraj se predlaže automatski), provjera i na frontendu i na backendu (`SemesterRules`); naziv **Zimski/Ljetni + akademska godina** ili „Drugo“ s vlastitim nazivom | Iz ručnog testa: slobodan naziv propuštao je bilo što (npr. ime osobe), a semestar od 3 tjedna je očita greška. Nastava traje oko 16 tjedana, a fakulteti kreću tjedan ranije ili kasnije, pa je 12–18 sigurnosni raspon. Ispitni rokovi nisu dio semestra. U bazi ostaje obično polje `Name` (bez promjene sheme) |
| D30 | Datumi se prikazuju kao **dd/MM/yyyy** („03/11/2026“); u formama vlastiti birač datuma (`components/shared/DatePicker`: shadcn Calendar + Popover, `react-day-picker`, hrvatski nazivi, tjedan od ponedjeljka) | Želja korisnika. Ugrađeno `<input type="date">` format uzima iz jezika preglednika (npr. MM/dd/yyyy), pa se ne može ujednačiti |
| D31 | **Svi semestri se mogu uređivati, i prošli.** *(Promjena: prvotno su završeni bili zaključani.)* | Uz unos prošlih semestara (student koji aplikaciju počne koristiti na 3. godini) zaključavanje bi bilo zamka: pogrešan datum prošlog semestra ne bi se mogao ispraviti, a jedino rješenje bilo bi brisanje semestra zajedno s kolegijima (D34). Uređivanje ne mijenja kolegije ni ocjene. Izbornik godine zato nudi i 6 prošlih akademskih godina |
| D32 | **Status semestra računa se iz datuma** (nadolazeći / tekući / završen, „danas“ u zoni korisnika — `UserClock`); nema `IsActive`/`IsArchived`, aktiviranja ni arhiviranja; semestri istog korisnika **ne smiju se preklapati** (`400`); „trenutni semestar“ (`GET /semesters/current`) = tekući, inače najbliži nadolazeći, inače zadnji završeni | Prijedlog korisnika nakon ručnog testa: ručne radnje su duplirale datume i dopuštale nelogična stanja (aktivan semestar koji je završio). Bez preklapanja je tekući jednoznačan. Manje stanja u bazi, manje pravila i manje koda; arhiviranje je maknuto i s popisa za rezanje (2.4) |
| D33 | Enumi u JSON-u su **tekst** („current“), ne broj — atribut `[JsonConverter(JsonStringEnumConverter<T>)]` i `[JsonStringEnumMemberName]` na samom enumu | Čitljiv API i stabilan ugovor (redoslijed članova enuma ne mijenja odgovor); atribut na tipu vrijedi i u odgovorima, i u testovima, i u OpenAPI dokumentu |
| D34 | **Brisanje semestra briše i njegove kolegije** (s rasporedom); zadaci i događaji tih kolegija ostaju bez kolegija (`CourseId = null`). *(Promjena: prvotno 8.3 — zabranjeno dok semestar ima kolegija, `409`.)* | Odluka korisnika: ako semestar briše, njegovi kolegiji mu više nisu bitni. Uz D31 (uređivanje i prošlih) više ne treba zaštita od zaglavljenog semestra; zadaci ostaju jer mogu biti važni i bez kolegija. Ostvaruje se u 3.2, uz jasnu potvrdu na frontendu |
| D35 | Kolegij: **ECTS cijeli broj 1–30**; **boja** bilo koja `#RRGGBB` (frontend nudi paletu od 10 imenovanih boja); kratica do 10 znakova; tuđi ili nepostojeći semestar u tijelu zahtjeva → `400` uz `SemesterId` (ne `404`, jer URL nije semestar); kolegij se smije **premjestiti** u drugi vlastiti semestar; stupac `FinalGrade` postoji od 3.2, a mijenja se tek kroz `PUT /courses/{id}/grade` (Faza 4) | Hrvatski ECTS su cijeli brojevi; paleta je stvar sučelja, a API ostaje općenit. `400` jasno kaže koje polje ne valja, a tuđi i nepostojeći semestar izgledaju isto (ne otkriva se što postoji). Stupac ocjene odmah, da Faza 4 ne treba novu migraciju za postojeću tablicu |
| D36 | Raspored: termini se **smiju preklapati** (i unutar kolegija i s drugim kolegijima); dopušteno je **svih 7 dana**; vrijeme se na frontendu bira iz izbornika u **koracima od 15 min** (24-satni oblik), a API prima bilo koje vrijeme; novi termin traje **1,5 h** (dva školska sata) i **nastavlja se na zadnje dodani** (isti dan, od njegova kraja), a bez termina je ponedjeljak 08:00–09:30; promjena početka pomiče i kraj (trajanje ostaje); dan je vlastiti enum `Weekday` (pon = 1 … ned = 7, ne `System.DayOfWeek`); enumi rasporeda u bazi su **tekst**; dodan `GET /courses/{id}/schedule/{slotId}` (za `Location` nakon `POST`); frontend raspored je u zasebnoj mapi `features/schedule/` (vlastiti API, pogl. 5); termin ne prelazi ponoć (`EndTime > StartTime`) | Odluka korisnika: alternativne grupe vježbi i subotnja nastava su stvarni slučajevi, a zabrana preklapanja traži pravilo koje nije u pogl. 7. Izbornik izbjegava AM/PM iz preglednika (kao D30 za datume); prijedlog odgovara uobičajenom rasporedu (predavanje pa vježbe zaredom), a lako se promijeni. Prijelaz ponoći treba tek za vlastite događaje (učenje), koji imaju puni datum i vrijeme (`StartAtUtc`/`EndAtUtc`), pa ne ovisi o ovome. Tjedan od ponedjeljka daje ispravan poredak bez pretvorbe; tekst u bazi je čitljiv i ne ovisi o redoslijedu u enumu |
| D37 | Zadaci: enum statusa u kodu je **`TaskItemStatus`** (u JSON-u i dalje `todo`/`inProgress`/…); novi zadatak je uvijek `todo`, status se mijenja samo kroz `PATCH`, a `PUT` ne dira status ni podzadatke; **vrijeme roka samo uz datum** (`400` uz `DueTime`); opis do 2000 znakova, naslov podzadatka do 200; rok u prošlosti je dopušten; filtri `status`/`priority`/`type` primaju **više vrijednosti**; pretraga po naslovu i opisu (bez razlike velikih/malih slova); poredak: rok (bez roka na kraju; bez vremena = kraj dana), zatim prioritet, pa vrijeme stvaranja; `urgent=true` filtrira, `false` ne ograničava; podzadaci u redoslijedu dodavanja, najviše 50 (`POST` 51. → `409`), promjena podzadatka osvježava `UpdatedAtUtc` zadatka; završetak svih podzadataka ne završava zadatak; dodan `GET` jednog podzadatka (za `Location`); `page` najviše **1000**; `dueFrom` poslije `dueTo` → `400` uz `DueTo`; **enumi u adresi samo po imenu** (bez razlike velikih/malih slova; broj ili `a,b` → `400`, prazna vrijednost = nije zadano; `StrictEnumModelBinder` zamjenjuje ugrađeni na njegovom mjestu); vrijeme roka i termina rasporeda sprema se **na minutu** (sekunde se odbacuju); `PATCH` na isti status ipak osvježi `UpdatedAtUtc`; zadaci se **ne** ograničavaju na tekući semestar (dopuna uz 4.1) | `TaskStatus` bi se sudario sa `System.Threading.Tasks.TaskStatus` (isti razlog kao `TaskItem`). Odluke korisnika iz plana 3.4: vrijeme bez dana nema smisla; naknadni unos zakašnjelog zadatka je stvaran slučaj; „otvoreni“ = `todo` + `inProgress` treba više vrijednosti. Poredak po roku sam stavlja zadatke koji kasne na vrh (7.2). Ograničenje od 50 je isto kao u JSON Schemi (9.3), a prekoračenje je sukob sa stanjem zadatka, pa `409`. Granica stranice čuva izračun pomaka od prekoračenja int-a (1000 × 20 = 20 000 zadataka je i previše). Ugrađeni pretvarač enuma pušta brojeve unutar enuma (`priority=1` → `medium`) i zastavice (`todo,completed` → `completed`). MySQL `TIME` dijelove sekunde zaokružuje (23:59:59.9 → 24:00:00, što `TimeOnly` ne može pročitati → 500), a rokovi su ionako `HH:mm` (9.3). Ograničenje na semestar je odbačeno (odluka korisnika): ispiti padaju nakon kraja nastave (D29), a automatsko „gašenje“ zadataka mijenjalo bi podatke samo od sebe (suprotno D32) |
| D38 | JSON Schema samo za `POST /tasks` (`PUT` ostaje na DataAnnotations); `additionalProperties: false`; shema je **stroža od DTO-a**: imena polja i vrijednosti enuma samo točno kako su napisani (camelCase), ne brojevi; `dueTime` `HH:mm` uz neobavezne sekunde (samo ASCII znamenke); `courseId` ≤ najveći `int`; granice duljine konačno provjerava `[StringLength]` (biblioteka broji grafeme, C# UTF-16 jedinice, pa je shema blaža ili jednaka); zahtjev bez JSON Content-Type ide model bindingu (415); shema se provjerava u resource filteru prije model bindinga, a DataAnnotations i servis i dalje rade nakon nje; greške s ključevima kao u ModelStateu; tijelo koje nije JSON propušta se model bindingu (njegova standardna `400` uz `$`); `GET /schemas/create-task` traži prijavu; vlastiti `SchemaRegistry` po validatoru; Bruno račun (e-mail i lozinka) iz `api-tests/.env` | Obavezno je „barem jedan zahtjev“ (O14), a dvije sheme za isti DTO trebalo bi održavati usklađenima. Nepoznato polje (tipfeler, podmetnuti `status`/`userId`) je ono što shema hvata, a DTO tiho ignorira — najjasniji primjer razlike. API sam vraća `HH:mm:ss`, pa bi `POST` koji to odbija bio nedosljedan; sprema se ionako na minutu (D37). Isti ključevi grešaka → frontend ne razlikuje izvor (D19). Shema nije tajna, ali nikome ne treba bez prijave, pa nema nove iznimke od 10.3. Globalni registar biblioteke ne dopušta ponovnu registraciju istog `$id` (više test-servera u procesu). Lozinka nikad u gitu. Mape u Brunu imaju brojčani prefiks jer starije verzije ne poštuju `seq` i slažu ih abecedno |
| D39 | Zadaci na frontendu: filtri u **adresi** (`?status=completed&type=exam&course=3&urgent=true&search=…&page=2`), nepoznate vrijednosti se ignoriraju; zadano su **otvoreni** zadaci; filtri vrsta/prioritet/kolegij u sučelju po **jedna vrijednost** (API prima više); straničenje „Prethodna/Sljedeća“ po 20; status se mijenja izbornikom na kartici; „+ Novo“ zasad stvara samo zadatak; procjena u minutama; „kasni“ i „hitno“ uvijek s backenda, frontend samo broji dane za tekst („za 3 dana“), u zoni preglednika (oko ponoći moguća razlika od jednog dana u tekstu); vrijednosti iz adrese izvan granica backenda (`page` > 1000, prevelik `course`) se ignoriraju, a pretraga skraćuje na 200 znakova; prioritet `urgent` je „Hitan prioritet“ (ne „Hitno“, da se ne miješa s izračunom „hitno“) | Filtri u adresi prežive osvježavanje i Natrag, a dashboard može linkati na filtrirani popis (7.2). Bez zadanog filtra popis brzo naraste od završenih. Jedna vrijednost po filtru je jednostavnija za sučelje, a pokriva stvarnu upotrebu. Izbornik statusa pokazuje sva četiri stanja (kvačica bi skrila „u tijeku“ i „otkazano“). Pravila 7.1/7.2 na jednom mjestu (backend), da se prikaz i dashboard ne razilaze |
| D40 | **Demo podaci** (`Data/DemoData.cs` + `DemoDataSeeder`) rade se ranije, nakon 3.6a: samo u razvoju (`DemoUsers:Enabled`), samo za demo studenta (`student@studentplanner.hr`) i samo ako on nema ni semestara ni zadataka; prošli, tekući i nadolazeći semestar (16 tjedana, tekući je počeo prije 9 tjedana), 10 kolegija (raspored za tekući, ocjene za prošli), 20 zadataka (od 7.3: 24); svi datumi su **relativni na današnji dan**. **Dopuna (7.3):** 4 zadatka završena **ovaj tjedan** (`CompletedDaysAgo`: prije toliko dana, najranije ponedjeljak ovog tjedna; danas = trenutak pokretanja seeda, raniji dan 18:00 lokalno) — jedan s rokom danas (napredak danas 1/3), jedan predan nakon roka (predano na vrijeme 6/7 ≈ 86 %); ostali završeni su završeni na dan roka u 18:00 po lokalnom vremenu, a ako rok ima ranije vrijeme, sat prije roka (bez roka ili s rokom od danas nadalje: jučer u 18:00), pa postotak ne ovisi o satu u kojem se seed pokrene (unit test za više trenutaka, uključujući tjedne nakon pomaka sata). Uz demo račune i **šest izmišljenih studenata bez lozinke** (ne mogu se prijaviti; jedan deaktiviran, različiti datumi registracije) samo za popis korisnika u adminu. Datumi su relativni na dan seeda, pa se za video baza puni svježe (dump iz 7.6 je samo za predaju) | Ručni unos za testiranje je spor. Relativni datumi znače da uvijek postoje zadaci koji kasne, hitni (danas/sutra) i daleki, kad god se seed pokrene (fiksni SQL bi za mjesec dana bio sav „kasni“). Uvjet „nema semestara ni zadataka“ jamči da se ručno uneseni podaci nikad ne mijenjaju ni ne dupliraju (zadaci ostaju i nakon brisanja semestra, pa samo semestri nisu dovoljni); svježi podaci = obrisati demo studenta (kaskadno briše sve njegovo) i ponovno pokrenuti backend. SQL dump za predaju (Faza 7) radi se `mysqldump`-om iz baze s ovim podacima. Bez završenih zadataka u tekućem tjednu grafikon produktivnosti bi na videu bio prazan, a „predano na vrijeme“ uvijek 100 %. Ograničenje na ponedjeljak znači da i seed pokrenut u ponedjeljak puni ovaj tjedan. Studenti bez lozinke pokazuju pretragu, stranice i deaktivaciju bez novih računa koji bi se mogli zloupotrijebiti |
| D41 | Detalj zadatka je **zasebna stranica** `/app/tasks/:id` (ne prozor); neispravan, nepostojeći i tuđi id daju istu poruku „Zadatak ne postoji“. Podzadaci: **preimenovanje u retku** (Enter sprema, Esc odustaje; prazan ili isti naziv samo zatvori polje), **brisanje bez potvrde**, redoslijed = redoslijed dodavanja, kvačica i novi naziv prikazuju se **odmah** dok se spremaju; dok se jedna promjena podzadatka sprema, ostale su zaključane (`aria-disabled`, ne `disabled`, da fokus ostane na kontroli); označavanje svih podzadataka ne završava zadatak. Stranica kolegija prikazuje **do 5 otvorenih** zadataka (najbliži rok prvi) i link na popis filtriran po kolegiju; dohvaća istu stranicu od 20 kao popis | Vlastita adresa znači da rade Natrag i link s kolegija ili dashboarda. Podzadatak je mala stavka koja se lako ponovno doda, pa bi potvrda za svako brisanje smetala (6.5 traži potvrdu za brisanje važnih stvari, a zadatak je i dalje traži). Promjena redoslijeda nema endpoint (D37). Zaključavanje je jednostavnije od posebne mutacije po retku: TanStack callbackove iz `mutate()` zove samo za zadnji poziv, pa bi se kod dvije istodobne promjene izgubila poruka greške. Status mijenja korisnik (D37). Na stranici kolegija završeni bi samo zauzimali mjesto; ista stranica od 20 dijeli cache s popisom pa je „Prikaži sve“ odmah učitan |
| D42 | Vlastiti događaj (4.1): početak i kraj su **trenuci s oznakom zone** (`…Z` ili `…+01:00`; vrijeme bez oznake → `400` uz to polje), spremaju se u UTC-u **na minutu** (sekunde se odbacuju); kraj mora biti poslije početka, događaj traje **najviše 14 dana**, a smije prijeći ponoć (`400` uz `EndAtUtc`); te se provjere rade na vrijednostima **na minutu** (10:00:10–10:00:50 je `400`); godine 2000–2100 **po UTC-u**; nema cjelodnevnih vlastitih događaja (cijeli dan = 00:00–24:00); kolegij kao kod zadataka (tuđi ili nepostojeći → `400` uz `CourseId`); prazan opis ili lokacija → `null`; nema `GET /events` (popis ide kroz `GET /calendar`, 4.2). Ograničenje trajanja vrijedi **samo za događaje**, ne za rokove zadataka (kolokvij na kraju semestra je zadatak s rokom) | Bez oznake zone ne zna se je li 17:00 po UTC-u ili po Zagrebu, a server ne smije pogađati (ista vrsta greške kao D27). Na minutu, kao rokovi (D37): kalendar radi u koracima od 15 min, pa sekunde ne nose informaciju. Događaj dulji od 14 dana gotovo je sigurno krivo upisana godina; vikend-izleti i višednevni događaji stanu. Granica godina hvata krivo upisanu godinu (npr. 2206 umjesto 2026), a time i vrijednosti koje MySQL `DATETIME` ne prima (izvan 1000–9999, npr. `0001-01-01`) |
| D43 | Kalendar (4.2): `from`/`to` su **lokalni datumi** u zoni korisnika, `to` nije uključen (kao FullCalendar), najviše **62 dana**, `to` ≤ `from` ili dulje → `400` uz `To`, godina `from` izvan 2000–2100 → `400` uz `From`; prikazuju se **predavanja svakog semestra čija se nastava preklapa s rasponom** (ne samo trenutnog; mijenja 7.6); **rokovi**: otvoreni i završeni (polje `status`, frontend završene prikazuje prekriženo), **otkazani i zadaci bez roka ne**; rok bez vremena je cjelodnevna stavka (`start` = `"2026-11-28"`), s vremenom trenutak u UTC-u bez kraja (`end: null`); naslov roka je „naslov — kratica (ili naziv) kolegija“, a predavanja naziv kolegija (vrstu na hrvatskom dodaje frontend iz `kind`, D19); **boje**: rok i predavanje dobivaju boju kolegija (`color`; rok bez kolegija `null`), vlastiti događaj vraća `category`, a paletu kategorija drži frontend (kao paletu kolegija, D35); stavka ima i `sourceId` (id događaja, zadatka ili termina), `kind`/`location` (predavanje), `isOverdue` (rok, 7.2); poredak po **lokalnom danu** početka, unutar dana cjelodnevni ispred onih s vremenom, pa po UTC početku; lokalno vrijeme koje ne postoji (proljetni preskok) pomiče se sat unaprijed, a dvostruko (jesen) uzima prvo pojavljivanje; `sources.google` je do Faze 6 uvijek `notConnected` (od 6.3 vidi D58) | Lokalni datumi jer korisnik gleda „tjedan od ponedjeljka“, a ne UTC trenutke; isti oblik kao `dueFrom`/`dueTo` kod zadataka. Listanje unatrag do prošlog semestra inače bi pokazivalo prazan kalendar, a termini se ionako generiraju samo unutar nastave, pa za tekući tjedan nema razlike. Završeni rokovi pokazuju što je obavljeno; otkazani bi bili samo šum. Rok je trenutak, ne trajanje. Boja je stvar prikaza: kategorija je enum, pa paleta ne treba bazu ni API. Google status odmah u odgovoru da se oblik ne mijenja u Fazi 6 |
| D44 | Kalendar na frontendu (4.3): **FullCalendar 6.1.22** (ne 7.x); zadani prikaz je **tjedan**, uz **dan** i mjesec (dan je dodan nakon ručnog prolaza u 7.4, jer ga O8 traži; klik na datum u zaglavlju tjedna ili na broj dana u mjesecu otvara taj dan); vidljiv je cijeli dan, a prikaz se otvara skrolan na 07:00; **klik**: vlastiti događaj → forma (izmjena i brisanje uz potvrdu), rok → stranica zadatka, predavanje → stranica kolegija; klik ili povlačenje po praznom terminu → novi događaj u tom terminu (cjelodnevni odabir, u mjesecu ili u retku „Cijeli dan“ tjednog prikaza: 09:00–10:00, zadnji dan uključen), gumb „Novi događaj“ → od idućeg punog sata, 1 h; ništa se ne povlači mišem (izmjena samo kroz formu); vrijeme u formi je lokalno (zona preglednika), u koracima od 15 min (D36), a promjena početka pomiče i kraj (trajanje se broji na satu, pa prelazak na ljetno vrijeme ne mijenja kraj); nova stavka je kategorije „Osobno“; **izgled** (6.1): događaj u boji kategorije (paleta od 9 boja u `eventCategories`), predavanje prugasto u boji kolegija s oznakom vrste („— P“), rok sa zastavicom, završeni prekriženi, oznaka „Kasni“ tekstom; boja teksta (bijela ili tamna) bira se prema većem omjeru kontrasta (WCAG); puni opis stavke u `title` i skrivenom tekstu za čitač zaslona (6.5); klikabilne stavke imaju kursor ruke; **povratak**: stranica zadatka ili kolegija otvorena iz kalendara (ili zadatak sa stranice kolegija) ima poveznicu natrag na tu stranicu (`backState` u router stanju), inače na popis; kalendar se tad otvara na tekućem tjednu; demo student dobiva 10 događaja u tekućem i idućem tjednu (D40) | v7 je izašao u listopadu 2026., organiziran je drukčije (jedan paket, `temporal-polyfill`) i ima malo primjera; v6 se i dalje održava, podržava React 19 i ima imena paketa iz plana. Tjedan je ono što student najčešće gleda; noćni događaji i dalje moraju biti vidljivi. Rok i predavanje se ne mijenjaju u kalendaru (7.5, D41), nego na svojoj stranici. Povlačenje mišem bi trebalo zaseban tok spremanja i greške, a forma već postoji. Na žutoj, zelenoj, plavoj i narančastoj boji bijeli tekst ima premali kontrast. Fiksna poveznica „natrag“ vraćala je na popis i kad se došlo iz kalendara; router stanje je dovoljno (bez nove rute ili parametra), a zapamćeni tjedan kalendara bio bi dodatna složenost za malu korist. Demo događaji pokazuju sve izvore zajedno |
| D45 | Dashboard (4.4): **jedan poziv** `GET /dashboard` vraća `hasSemesters` (prazno stanje „Napravi prvi semestar“), `urgent` (prvih **6** i `totalCount`, isti filtar i poredak kao `GET /tasks?urgent=true`), `exams` (najbliža **3**: otvoreni `Exam`/`Colloquium` s rokom **danas ili kasnije po datumu**, pa današnji ostaje „danas“ i kad mu je vrijeme prošlo; s vremenom prije onih bez vremena istog dana), `today` (rokovi danas bez otkazanih: završeni prema statusu / ukupno), `week` (7 dana pon–ned, završeni po **lokalnom danu** `CompletedAtUtc`, i zadaci bez roka), `onTime` (zadaci s rokom završeni u zadnjih 30 dana; na vrijeme = završen prije nego što je rok prošao po 7.1, u zoni korisnika; postotak **cijeli broj**, `null` bez podataka) i `schedule` (današnje stavke kalendara: predavanja, događaji i rokovi, isti oblik kao `/calendar`). Tekst „za 6 dana“ slaže frontend iz `dueDate` (D39). Od 5.2 i `latestAnnouncement` (D50) | Jedan poziv = jedno učitavanje i jedno stanje greške na početnoj. Isti upit kao popis znači da „Prikaži sve (N)“ pokazuje iste zadatke istim redom. Rok „po datumu“ odgovara tekstu „danas“. Današnji raspored iz `CalendarService` je isti kao u kalendaru (semestri se ne preklapaju, pa je to raspored trenutnog semestra, 7.6), a Google (Faza 6) se tamo pojavi bez promjene dashboarda. Polje obavijesti bez obavijesti bi samo obećavalo podatke koji ne postoje
| D46 | Dashboard na frontendu (4.5): raspored iz 6.2 (lijevo hitni zadaci, „Do ispita“, „Tvoja produktivnost“; desno stupac „Danas“); hitni su **ista kartica kao na popisu, samo s promjenom statusa** (uređivanje i brisanje na popisu i detalju), završeni nestaje jer više nije hitan; „Prikaži sve (N)“ → `/app/tasks?urgent=true`; „Danas“ je **jednostavan popis** (vrijeme, traka boje izvora, naslov, mjesto), klik kao u kalendaru (događaj → kalendar), povratak na dashboard (`backState`); napredak danas je **prsten** (gotovo / preostalo, broj u sredini), tjedan **stupci** pon–ned s istaknutim današnjim danom (boja i podebljana oznaka) i oblačićem, na vrijeme **jedan veliki broj**; svaki graf ima tekstualni opis za čitač zaslona; prazna stanja: bez semestra traka „Napravi prvi semestar“, „Nema hitnih zadataka“, „Danas nemaš rokova 🎉“, „Još nema podataka“; Kalendar i Dashboard učitavaju se **lijeno** (`React.lazy`); screenshot na početnoj iz `src/assets/dashboard.png`, a bez datoteke se sekcija ne prikazuje | Dashboard je pregled, pa nudi samo najčešću radnju (označi gotovo); prozori za uređivanje već postoje na popisu. FullCalendar u uskom stupcu bio bi nečitljiv i učitao bi veliku biblioteku. Prsten za jedan omjer je ono što 6.2 traži (donut), ali s jednom bojom i podlogom, ne kao „pita“ s više boja. Lijeno učitavanje drži FullCalendar i Recharts izvan paketa početne stranice i prijave. Screenshot se radi ručno nad demo podacima, a build ne smije pasti dok ga nema
| D47 | Ocjene (4.6): `PUT /courses/{id}/grade` s `{ "finalGrade": 1–5 }` ili `null` (briše ocjenu), dopušteno za kolegij **bilo kojeg** semestra; `GET /grades/summary?semesterId=` za semestar, bez njega **ukupno** (svi semestri, i nadolazeći); tuđi ili nepostojeći semestar `404`; **upisani ECTS** = svi kolegiji u opsegu (i neocijenjeni i s ocjenom 1), **ostvareni** = položeni (2–5); prosjek računa backend, `decimal`, dvije decimale, pola prema gore (4,125 → 4,13), `null` bez položenih; stranica Ocjene: odabir u adresi (`?semester=3` / `all`), zadano **tekući** semestar, inače ukupno; ocjena se mijenja izbornikom u retku i na stranici kolegija; demo: prošli semestar ima i pali (1) i neocijenjeni kolegij. Ideja o ciljnim ocjenama ide u 2.2 (stavka 8) | Pravilo 7.7 na jednom mjestu (backend), frontend samo prikazuje. Upisani ECTS su svi upisani kolegiji, a nadolazeći nemaju ocjenu, pa ne mijenjaju prosjek. `404` jer je sažetak opis jednog semestra (tuđi zapis). Zabrana ocjene za tekući ili budući semestar ne bi ništa zaštitila u osobnom planeru. Planirane ocjene pomiješane sa stvarnima dale bi lažan prosjek, pa ih treba zasebno polje i prikaz, što je dodatna mogućnost |
| D48 | Kategorije obavijesti (5.1): tri početne („Obavijesti“, „Savjeti za učenje“, „Rokovi i upisi“) dolaze kroz migraciju (`HasData`, fiksni Id, kao uloge); naziv 2–50 znakova nakon uklanjanja razmaka na rubovima, jedinstven bez obzira na velika i mala slova **i dijakritike** (collation baze `utf8mb4_0900_ai_ci`, pa je „ucenje“ isto što i „učenje“; `400` uz `Name`, i kad istovremeni zahtjev zaustavi tek jedinstveni indeks); **slug** nastaje iz naziva pri stvaranju (mala slova, č/ć→c, š→s, ž→z, đ→dj, ostalo crtica; `SlugRules`), zauzet dobiva nastavak `-2`, `-3`…, i **ne mijenja se** pri preimenovanju; naziv bez slova i brojki → `400`; čitanje `GET /announcement-categories` za sve prijavljene, CMS `/admin/announcement-categories` (i `GET /{id}`) za Urednika i Admina (izmjene od D64 samo Admin), s brojem obavijesti; brisanje kategorije s obavijestima (bilo kojeg statusa) `409`, a FK `Restrict` je zadnja linija obrane | Postojeći linkovi (`?category=…`) ostaju ispravni nakon preimenovanja. Slug iz naziva je čitljiv i ne traži dodatno polje u formi. Dva kontrolera jer su to dva resursa s različitim pravima: uloga stoji na klasi i ne može se zaboraviti na pojedinoj metodi |
| D49 | Obavijesti (prihvaćeno uz podjelu Faze 5): sadržaj je **običan tekst** s očuvanim prelascima redova (bez HTML-a i Markdowna); slug iz naslova po istim pravilima kao D48, ne mijenja se pri uređivanju; prijelazi statusa Draft→Published, Published→Withdrawn, Withdrawn→Published (ostalo `409`), `PublishedAtUtc` se postavlja pri **svakoj** objavi; uređivanje i brisanje u svakom statusu; svaki Urednik i Admin uređuje sve obavijesti (autor se samo prikazuje) (**izmijenjeno u D64**: Urednik samo svoje, Admin sve); traka na dashboardu prikazuje najnoviju objavljenu, bez „zatvori“; `Content` je stupac `text`, autor i kategorija s FK `Restrict` (korisnici se ne brišu, samo deaktiviraju) | Običan tekst nema XSS-a ni sanitizacije koju treba braniti (10.3) i ne traži novi paket. Stabilan slug čuva linkove. Zajednički CMS je jednostavniji i odgovara malom uredništvu. „Zatvori“ bi tražio novo stanje po korisniku |
| D50 | Obavijesti API (5.2): čitanje `GET /announcements` samo objavljene, najnovije prve (`PublishedAtUtc`, pa `Id`), `?category=` po **slugu**; nepostojeća kategorija daje **praznu stranicu** (`200`), ne grešku; skica, povučena i nepostojeća obavijest po slugu `404`; CMS popis sve statuse, **zadnje mijenjane prve** (`UpdatedAtUtc`), filtri `status` i `category`; dodan `GET /admin/announcements/{id}` (forma i `Location`); nova obavijest je uvijek skica (status se ne šalje u tijelu), autor iz claimsa; naslov bez razmaka na rubovima najmanje 3 znaka i slovo ili brojka, sažetak do 300, sadržaj do **10 000** znakova (stupac `text`, 64 KB, stane i s 4 bajta po znaku); nepostojeća kategorija `400` uz `CategoryId`; objava i povlačenje vraćaju obavijest (`200`), nedopušten prijelaz `409`; nakon povlačenja `PublishedAtUtc` ostaje (zadnja objava); istovremeni slug `409`; `GET /dashboard` dobiva `latestAnnouncement` (isti oblik kao stavka popisa ili `null`); demo Urednik dobiva 3 objavljene i 1 skicu (`DemoAnnouncementSeeder`, samo u razvoju, samo ako demo Urednik još nema nijednu obavijest); istovremeni `publish`/`withdraw` iste obavijesti nisu zaštićeni (nema concurrency tokena), pa vrijedi zadnji | Stari link na obrisanu kategoriju ne treba biti greška. Urednik obično nastavlja ono na čemu je radio. Zaseban poziv za objavu čini prijelaz jasnim i provjerljivim (`AnnouncementRules`). Demo obavijesti daju 5.3 podatke za prikaz bez ručnog unosa. Malo uredništvo rijetko istovremeno mijenja status iste obavijesti, a oba ishoda su valjana stanja |
| D51 | Čitanje obavijesti na frontendu (5.3): filtar kategorije su **gumbi** („Sve“ i kategorije, `aria-pressed`), ne izbornik; kategorija i stranica su u adresi (`?category=…&page=2`), 10 po stranici; datum objave je **pun datum** u formatu `dd/MM/yyyy` (D30), lokalni dan preglednika, ne „prije 2 dana“; sadržaj je običan tekst prikazan kao React tekst s `whitespace-pre-wrap` (čuva prelaske redova, uvlake i razmake), bez `dangerouslySetInnerHTML`, a URL-ovi u sadržaju **nisu** linkovi; detalj vodi natrag odakle se došlo (filtrirani popis ili dashboard); traka na dashboardu prikazuje kategoriju, naslov, sažetak i gumb „Pročitaj“, a bez obavijesti se ne prikazuje; traka ide **preko cijele širine** iznad oba stupca (odstupanje od skice 6.2, gdje je u lijevom stupcu), kao i traka „Napravi prvi semestar“ | Kategorija je malo, pa se gumbi vide odjednom. Pun datum ostaje točan i kad stranica dugo stoji otvorena, a format je isti kao u ostatku aplikacije. Tekst bez HTML-a i bez automatskih linkova ne može izvršiti kod ni podmetnuti link (10.3). Dvije trake jedna ispod druge izgledaju isto i ne potiskuju stupac „Danas“ |
| D52 | CMS obavijesti na frontendu (5.4): forma je **zasebna stranica** (`/admin/announcements/new` i `/admin/announcements/:id`), ne prozor; nakon spremanja nove obavijesti adresa se zamijeni s `/:id` (osvježavanje ne stvara još jednu); nova obavijest se sprema kao skica, a **objava i povlačenje su zasebni gumbi** (zaglavlje uređivanja i izbornik retka), bez „Spremi i objavi“; nudi se samo dopušteni prijelaz (D49); objava je onemogućena dok forma ima nespremljene promjene; kategorije su **kartica na istoj stranici** (desno), s brojem obavijesti, a kategorija s obavijestima nema gumb za brisanje; popis ima samo **filtar statusa** (gumbi, `aria-pressed`; **izmijenjeno u D64**: i pretraga, a kartica kategorija samo za Admina) i 20 po stranici, status i stranica su u adresi; „Pogledaj kao student“ samo za objavljenu; CMS stranice su u zasebnom paketu (lijeno učitavanje kao D46) | Sadržaj do 10 000 znakova treba prostor, a zasebna adresa preživi osvježavanje i ima povratak. Zaseban gumb čini objavu svjesnom radnjom i odgovara API-ju (D50). Objava s nespremljenim promjenama objavila bi staru verziju. Kategorija je malo i mijenjaju se rijetko, pa ne trebaju svoju stranicu. Uredništvo je malo, pa filtar kategorije ne donosi puno. Studenti ne preuzimaju kod CMS-a koji nikad ne otvaraju |
| D53 | Slika uz obavijest (5.5): samo JPEG, PNG i WebP do **2 MB**, tip po **prvim bajtovima** (ne po nastavku ni `Content-Type`), SVG nije dopušten; ime je novi GUID, nastavak iz prepoznatog tipa; datoteka se sprema točno kakva je stigla (bez obrade, bez paketa) u `storage/uploads` (izvan `wwwroot`); poslužuje se kao statička datoteka na **`/uploads/{ime}`**, izvan `/api` (API ostaje samo JSON), nakon `UseAuthorization`, pa je samo za prijavljene (neprijavljeni `401`), s `X-Content-Type-Options: nosniff`; slika skice nije dodatno skrivena od prijavljenih jer je ime nemoguće pogoditi; nova slika zamjenjuje staru (stara datoteka se briše), `DELETE …/image` je idempotentan (`204`), brisanje obavijesti briše i datoteku; promjena slike pomiče `UpdatedAtUtc`; nema concurrency tokena: kod dva istovremena uploada vrijedi zadnji (datoteka prvog može ostati na disku), a upload istovremen s brisanjem obavijesti daje `500` (nova datoteka se obriše); djelomična datoteka nakon prekinutog uploada se briše; tijelo koje nije multipart daje `415`; pogrešan tip ili veličina `400` uz `Image`, a zahtjev veći od granice forme (2 MB + 64 KB) također `400` (okvir ne pročita formu), ne `413`; slika se dodaje tek nakon prvog spremanja (endpoint treba id) i sprema se odmah, neovisno o gumbu „Spremi“; prikazuje se na detalju i u uređivanju, ne na karticama ni traci; `alt=""` (ilustracija, sav sadržaj je u tekstu) | Provjera bajtova sprječava da se npr. HTML preimenovan u `.png` posluži kao stranica; nasumično ime sprječava `../` i prepisivanje. Statičke datoteke izvan `/api` čuvaju pravilo „API vraća samo JSON“, a fallback policy ih štiti bez novog koda. Kartice ostaju kompaktne. Bez polja za alt tekst nema nove migracije |
| D54 | Upravljanje korisnicima (5.6): popis s pretragom po dijelu e-maila ili imena (bez razlike velikih i malih slova; `%` i `_` su obični znakovi), poredak po imenu pa e-mailu, 20 po stranici (najviše 100), bez filtra po ulozi; uloge po točnom nazivu iz `Roles` (`Student`, `Urednik`, `Admin`), nepoznata `400` uz `Role`; promjena uloge zamjenjuje staru; Admin ne mijenja vlastitu ulogu i ne deaktivira sebe (`409`), a promjena koja bi ostavila nula aktivnih Admina je `409` (Admin ne mijenja sebe, ali to je dosegljivo kad degradirani ili deaktivirani Admin još do minute ima stari kolačić s ulogom Admin i pokuša degradirati onoga tko ga je degradirao — tada `409`; provjera je u transakciji, ali bez zaključavanja, pa dva Admina koja istovremeno degradiraju jedan drugoga nisu zaštićena); popis i promjene oslanjaju se na „točno jednu ulogu“ (korisnik bez uloge ne bi se vidio, s dvije bi bio dvaput); ista vrijednost (ista uloga, već aktivan) je `200` **bez** novog security stampa i bez provjere pravila; svaka stvarna promjena mijenja security stamp, pa je korisnik odjavljen unutar minute; deaktiviran korisnik se može ponovno aktivirati, a njegovi podaci i obavijesti ostaju; sukob je `409` (pravilo o stanju), ne `400` ni `403` | Pretraga i poredak po imenu odgovaraju tome kako Admin traži osobu. Ista vrijednost ne odjavljuje korisnika bez razloga. Pravila su čiste funkcije (`UserAdminRules`), pa se objašnjavaju i testiraju bez baze. Malo administratora rijetko istovremeno mijenja jedan drugoga |
| D55 | Korisnici na frontendu (5.7): pretraga po imenu ili e-mailu na **Enter ili „Traži“** (ne pri svakom znaku, kao pretraga zadataka), pretraga i stranica u adresi, 20 po stranici; tablica Ime, E-mail, Uloga, Status (tekst „Aktivan“/„Deaktiviran“), Registriran (`dd/MM/yyyy`); uloga se mijenja **izbornikom u retku** uz **potvrdu** (korisnik se odjavljuje), deaktivacija uz potvrdu, aktivacija bez nje; vlastiti red ima „(ti)“, a izbornik i gumb su zaključani s objašnjenjem; dok traje jedna radnja, svi redovi su zaključani; dva razloga `409` razlikuju se po engleskom `detail` s backenda (`ApiError.detail`), koji se ne prikazuje (D19), a nepoznat razlog dobiva poruku za oba pravila; stranica se učitava lijeno | Potvrda sprječava slučajnu odjavu korisnika jednim klikom. Zaključan vlastiti red pokazuje pravilo 10.2 prije nego što backend vrati `409`. Isti obrasci kao u CMS-u (D52) i ocjenama (D47) |
| D56 | Google povezivanje (6.1): `connect` i `callback` su navigacija preglednika, pa **ne vraćaju JSON** nego preusmjeravaju: `connect` na Google, `callback` na **`/app/settings?google=<ishod>`** (relativna adresa, kroz Vite proxy), poruku na hrvatskom prikazuje frontend. Ishodi: `connected`; `denied` (korisnik kliknuo „Odustani“ ili odznačio kalendar — `token.Scope` bez `calendar.readonly`); `error` (neispravan, istekao, tuđi ili već iskorišten `state`, Google odbio kod, Google nije izdao refresh token, druga greška od Googlea, greška baze pri spremanju veze); `unavailable` (Google ne odgovara, timeout 5 s, 5xx ili rate limit `429`, integracija nije konfigurirana). Neprijavljeni i dalje `401`. **State vezan uz korisnika:** nasumični `state` ide Googleu, a `HttpOnly` kolačić (`SameSite=Lax`, putanja `/api/v1/integrations/google`) nosi `userId:state` zaštićen kroz Data Protection s rokom 10 min; callback ga prihvaća samo za istog prijavljenog korisnika i isti `state` (konstantno vrijeme) i briše ga odmah. **E-mail** veze je id primarnog kalendara (`Calendars.Get("primary")`), jer radi s `calendar.readonly` bez dodatnog scopea. Refresh token se enkriptira Data Protectionom (posebna namjena); ponovno povezivanje **zamjenjuje** postojeću vezu i vraća je u `Connected`. Google je iza sučelja `IGoogleOAuthClient` (singleton s jednim `GoogleAuthorizationCodeFlow`); testovi koriste lažnog klijenta. Google se **ne prikazuje na dashboardu** (samo `GET /calendar`). Na obrani se greška pokazuje **opozivom dozvole** na myaccount.google.com/permissions (→ `needsReconnect`), bez posebne postavke za simulaciju. Profil (`PUT /auth/me`, O2) dodan kao korak 6.6 | Callback otvara preglednik, pa bi JSON korisnik vidio kao sirov tekst; preusmjeravanje s ishodom drži hrvatske poruke na frontendu (D19). Bez vezanja `state`a uz korisnika, odjava i prijava drugog korisnika usred povezivanja spojila bi Google račun krivom korisniku (review PoC-a). Id primarnog kalendara izbjegava traženje dodatne dozvole (`email`). Dashboard prikazuje pravila iz pogl. 7 i ne treba zvati Google pri svakom otvaranju. Opoziv dozvole je stvarna situacija iz 11.5 i ne traži dodatni kod |
| D57 | Status i odspajanje Google veze (6.2): `GET /integrations/google` uvijek `200` `{ status, googleEmail, connectedAtUtc, configured }`; `status` je `notConnected` · `connected` · `needsReconnect` (nazivi kao u `sources.google`), `googleEmail` i `connectedAtUtc` su `null` bez veze (kod `needsReconnect` ostaju, da korisnik zna koji račun), `configured` kaže ima li server `Google:*` postavke. `DELETE /integrations/google` → `204`, i bez veze (idempotentno). Redoslijed: **opoziv** refresh tokena kod Googlea (timeout 5 s), zatim **brisanje** zapisa. Opoziv je najbolji pokušaj: Google ne odgovara, token već opozvan (4xx), bilo koja neočekivana greška opoziva, token se ne može dešifrirati ili integracija nije konfigurirana → zapis u log i veza se **svejedno briše** (samo prekid od strane klijenta prekida i brisanje). Svjesno prihvaćeno: ako isti korisnik u istom trenutku odspaja i ponovno se povezuje, brisanje može ukloniti tek upisani novi token koji tada ostaje neopozvan kod Googlea (bez concurrency tokena; vjerojatnost zanemariva, dozvola se uklanja na myaccount.google.com/permissions). Status i odspajanje su u zasebnom `GoogleConnectionStatusService` (povezivanje ostaje u `GoogleConnectionService`). Bruno mapa „8 Google“ (status, odspajanje, status nakon odspajanja), Logout je sada „9 Logout“ | `200` s `notConnected` umjesto `404`: „nije povezan“ je normalno stanje, a frontend (6.4) ne treba granu za grešku. `configured` štedi korisniku tok koji bi sigurno završio s `unavailable`. Idempotentan `DELETE` znači da dvostruki klik ne prikaže grešku. Korisnik ne smije ostati zaglavljen s vezom koju ne može odspojiti zato što Google ne odgovara; dozvolu uvijek može ukloniti i na myaccount.google.com/permissions. Opoziv prije brisanja: ako brisanje padne, ponovljeni pokušaj opet opoziva (već opozvan token se tiho prihvaća), a token nikad ne ostane kod Googlea bez zapisa kod nas |
| D58 | Google u kalendaru (6.3): samo `GET /calendar` (dashboard i dalje bez Googlea, D56). Redoslijed: nema veze → `notConnected` (Google se ne zove); veza `NeedsReconnect` → `needsReconnect` **trajno do ponovnog povezivanja** (Google se ne zove); inače događaji primarnog kalendara za raspon pretvoren u UTC (`singleEvents`, najviše 2500 u jednom odgovoru), osvježavanje tokena i dohvat zajedno najviše 5 s. Google odbije refresh token (`invalid_grant`) ili se token ne može dešifrirati → veza prelazi u `NeedsReconnect` (samo ako je i dalje ista veza, isto vrijeme povezivanja); **bilo koja druga greška** → `unavailable`, ostali izvori normalno, greška u log (propušta se samo prekid od strane klijenta). **Cache** (`IMemoryCache`): događaji 5 min po korisniku, vezi (vrijeme povezivanja), rasponu i zoni; `unavailable` **1 min** po korisniku i vezi. Odspajanje odmah skriva Google (veza se čita iz baze prije cachea); opoziv dozvole kod Googlea vidi se tek pri sljedećem dohvatu, dakle za **isti raspon najviše 5 min** kasnije (na obrani nakon opoziva prijeći na drugi tjedan). Cache je svjesno **bez ograničenja veličine** (unosi istječu nakon 5 min, a promet je mali). Prelazak u `NeedsReconnect` je jedan `UPDATE … WHERE Id AND ConnectedAtUtc` (ako se korisnik ponovno poveže točno između, taj jedan odgovor kaže `needsReconnect`, a već sljedeći je ispravan — svjesno prihvaćeno), a dešifriranje tokena je odvojeno od poziva Googlea (samo nečitljiv zapis, ne i mrežna greška, traži ponovno povezivanje). **Stavka:** `id` `google:<eventId>`, `source: "google"`, `editable: false`, `sourceId`/`courseId`/`color` `null`, `location` iz Googlea, novo polje **`htmlLink`** (ostali izvori `null`); događaj s vremenom ima UTC početak i kraj, cjelodnevni datume s krajem **dan nakon** zadnjeg dana (kao Google i FullCalendar); cjelodnevni koji ne dodiruje `[from, to)` se izbacuje; **odbijeni pozivi** (`attendees[self].responseStatus = declined`) se ne prikazuju; naslov bez teksta je prazan string, „(bez naslova)“ dodaje frontend (D19); poredak po D43. Jedan Google `CalendarService` za aplikaciju, `UserCredential` po zahtjevu (`request.Credential`) | Opozvan token se sam ne vraća, pa ponovni pozivi samo troše vrijeme. Pamćenje `unavailable` sprječava da svaka promjena tjedna čeka punih 5 s dok Google ne radi. Vrijeme povezivanja u ključu cachea znači da ponovno povezivanje (možda drugog računa) ne pokazuje stare događaje. Odbijene pozive ni Google zadano ne prikazuje. Kraj cjelodnevnog „dan nakon“ je format koji oba kraja već koriste, pa se višednevni događaj proteže bez pretvorbe. Jedan HTTP klijent za sve zahtjeve (review 6.1) |
| D59 | Postavke na frontendu (6.4): ruta `/app/settings` je `SettingsPage` (za sada samo kartica Google Calendar; profil dolazi u 6.6). **Stanja kartice** prema `GET /integrations/google` (D57): `notConnected` → „Nije povezano.“ i „Poveži Google Calendar“; `connected` → povezani račun i datum povezivanja te „Odspoji“; `needsReconnect` → žuta poruka „Veza s Googleom je istekla ili je dozvola opozvana“, račun, „Ponovno poveži“ i „Odspoji“; `configured: false` → **nema povezivanja** (bez veze poruka „Povezivanje s Google Calendarom nije postavljeno na serveru.“ i bez gumba, s postojećom vezom samo „Odspoji“), jer bi povezivanje sigurno završilo s `unavailable`; koji gumbi za koje stanje odlučuje čista funkcija `googleActions` (testirana). „Poveži“ je **obična poveznica** (`<a href="/api/v1/integrations/google/connect">`), ne `fetch`. **Ishod** `?google=` → poruka (`connected` → uspjeh „Google Calendar je povezan.“; `denied` → greška „Povezivanje je otkazano ili nije dana dozvola za kalendar.“; `error` → greška „Povezivanje nije uspjelo. Pokušaj ponovno.“; `unavailable` → greška „Google Calendar trenutno nije dostupan. Pokušaj kasnije.“; nepoznata vrijednost se ignorira) prikazuje se jednom, a parametar se odmah miče iz adrese (`replace`). **Odspajanje** traži potvrdu (gumb potvrde nije crven: radnja je bezopasna i povratna), zatim kartica odmah prelazi u „Nije povezano“ i osvježavaju se status i kalendar. Nova boja **`warning`** (tamni jantar #8a5a00 na `bg-warning/10`, kontrast ≥ 4,5:1) za žute poruke, koristi se kroz novu varijantu `FormAlert` `warning` (i banner u 6.5). Bez poveznice na myaccount.google.com/permissions | Preglednik mora stvarno otići na Google i vratiti se (D56), pa `fetch` ne bi radio. Uklanjanje parametra sprječava da osvježavanje stranice ili povratak na nju ponovno pokaže „povezan“. `error` se dobije i kad korisnik klikne „Odustani“ nakon isteka od 10 min, pa poruka ne govori o grešci servera. Odspajanje ne briše podatke aplikacije i može se ponoviti, pa crveni gumb ne bi bio primjeren; potvrda ipak štiti od slučajnog klika (6.5). Opoziv na Googleu radi backend (D57), pa vanjska poveznica nije potrebna |
| D60 | Google u kalendaru na frontendu (6.5): Google stavka je **svijetlosiva** (`#E2E8F0`, rub `#94A3B8`, tamni tekst) s bijelom oznakom **„G“** ispred naslova; prazan naslov → „(bez naslova)“; opis za čitač zaslona i oblačić „Google: naslov, mjesto“. **Klik** otvara prozor s detaljima samo za čitanje (naslov, lokalno vrijeme, mjesto, gumb „Otvori u Google Calendaru“ u novoj kartici s `rel="noopener noreferrer"`, **samo za `https:` poveznicu** — bez `htmlLink` ili s drugom shemom gumba nema); vrijeme: unutar dana „14/12/2026 10:00 – 11:30“, preko ponoći s punim datumom kraja, cjelodnevni „14/12/2026“ ili „14/12/2026 – 16/12/2026“ (kraj s backenda je dan nakon zadnjeg, D58, pa se oduzima dan). **Poruka iznad kalendara** prema `sources.google`: `ok` → ništa (D65: uz vrijeme dohvata sitna obavijest); `needsReconnect` → žuti `FormAlert` „Veza s Google Calendarom je istekla ili je dozvola opozvana.“ s poveznicom „Ponovno poveži“ izravno na `/integrations/google/connect` (povratak na Postavke s ishodom, D56; na serveru bez Google postavki to završi porukom „nije dostupan“ na Postavkama — svjesno prihvaćeno, jer backend `needsReconnect` vraća prije provjere postavki, a slučaj je rijedak); `unavailable` → žuti `FormAlert` „Google Calendar trenutno nije dostupan. Ostali podaci su prikazani normalno.“; `notConnected` → diskretan sivi redak „Google Calendar nije povezan.“ s poveznicom na Postavke, uvijek vidljiv (bez skrivanja); dok se kalendar prvi put učitava ili kad dohvat padne (i kad padne osvježavanje već učitanog raspona), Google poruke nema, vidi se samo crvena greška kalendara. Pravila su čiste funkcije (`googleSource.ts` poruke, `googleEventFormat.ts` vrijeme i poveznica, `calendarItems.ts`) s unit testovima | Svijetlosiva se ne miješa s tamnosivim rokom bez kolegija (`#64748B`) i ne privlači pažnju kao vlastiti podaci; oznaka „G“ znači da boja nije jedini nositelj informacije (6.5). Detalji u aplikaciji (11.2) ne vode korisnika iz aplikacije slučajnim klikom. `htmlLink` dolazi iz vanjskog izvora, pa se provjerava shema (obrana u dubinu, iako React blokira `javascript:`). Žuto, a ne crveno, jer kalendar radi (11.5). `notConnected` vodi na Postavke jer samo one znaju je li povezivanje uopće postavljeno na serveru (D59); gumb za skrivanje tražio bi pamćenje stanja |
| D61 | Profil (6.6): `PUT /auth/me` s `{ displayName, timeZoneId }` → `200` `MeResponse`; ime kao kod registracije (obavezno, do 100 znakova, razmaci oko imena se miču); zona mora biti **IANA id koji server poznaje** (`Europe/Zagreb`, `UTC`) — Windows id (`Central Europe Standard Time`), nepostojeća zona ili druga velika/mala slova → `400` uz `TimeZoneId` (`TimeZoneRules`); korisnik koji više ne postoji → `401` (kao `GET /auth/me`); dva istovremena spremanja (npr. dvije kartice) → drugo dobiva `409` (Identity `ConcurrencyStamp`), frontend: „Profil je u međuvremenu promijenjen. Osvježi stranicu i pokušaj ponovno.“; atributi DTO-a provjeravaju se prije zone, pa uz neispravno ime i zonu prvi `400` javlja samo ime (kao ostali endpointi s provjerom u kodu); promjena ne mijenja security stamp, pa sesija ostaje. Provjera IANA ida koristi ICU podatke .NET-a (`TryConvertIanaIdToWindowsId`): server s `InvariantGlobalization` ili bez ICU-a odbio bi svaku zonu, a vrlo nova zona koje nema u ICU-u (npr. preglednik javi `Europe/Kyiv`) dobiva `400` i poruku „Server ne prepoznaje ovu vremensku zonu“. **E-mail, lozinka i uloga se ovdje ne mijenjaju** (e-mail se samo prikazuje). Frontend: kartica „Profil“ iznad Google kartice, s „Spremi“ i „Odustani“ (oba aktivna samo kad ima promjena; „Odustani“ vraća spremljene vrijednosti i briše greške); izbornik ima **kratak popis od 18 zona** (Zagreb prvi, ostatak Europe, nekoliko svjetskih, UTC) s gradom i trenutnim pomakom („Zagreb (GMT+1)“), uz zonu profila i zonu računala ako nisu na popisu; nakon spremanja ime se odmah mijenja u izborniku (cache `['auth','me']` iz odgovora), a kod promjene zone ponovno se dohvaćaju svi privatni podaci (gumb pokazuje „Spremam…“ dok to ne završi); poruka „Profil je spremljen.“ nestaje čim se forma ponovno promijeni. Forma čita profil jednom pri otvaranju: promjena u drugoj kartici vidi se tek nakon osvježavanja stranice (svjesno prihvaćeno). **Zona profila i zona prikaza:** pravila iz pogl. 7 (danas, kasni, hitno, semestar, raspored) računaju se u zoni profila, a frontend sva vremena prikazuje u zoni računala (D44); kad se razlikuju, forma to upozorava i nudi „Koristi zonu računala“. Prikaz u zoni profila svjesno se ne radi. Bruno provjerava samo `400` (uspješna izmjena bi promijenila Bruno račun) | Polja iz 9.2 i ništa više: promjena e-maila ili lozinke traži potvrdu i ponovnu prijavu (dodatni opseg). IANA je format koji razumiju preglednik (`Intl`) i Linux; Windows id bi radio samo na Windows serveru. Kratak popis je pregledan, a backend i dalje prihvaća svaku valjanu zonu. Prikaz u zoni profila značio bi `date-fns-tz` u svim prikazima i formama te posebnu zonu za FullCalendar — velika promjena za rijedak slučaj (korisnik je obično u zoni svog računala), pa je upozorenje dovoljno |
| D62 | Jedan port (7.2): izgrađeni React (`npm run build:wwwroot` → `backend/StudentPlanner.Api/wwwroot`, nije u gitu) poslužuje backend na `http://localhost:5282`. Aplikacija se **ne deploya**: predaja i demo su lokalno (laptop), pa launch profil **`wwwroot`** ostaje u okruženju **Development** (user-secrets, demo računi, Scalar) i samo mijenja `Google:RedirectUri` na port 5282 (oba redirect URI-ja upisana u Google Consoleu). Statičke datoteke iz `wwwroot` idu **prije** `UseAuthorization` (javne, inače bi neprijavljeni dobio `401` za skripte početne stranice); `/uploads` ostaje iza prijave (D53). Fallback `{*path:nonfile:spaRoute}` → `index.html` s `AllowAnonymous`: vlastito ograničenje `SpaRouteConstraint` izuzima putanje koje počinju s `api` ili `uploads` (bez obzira na velika slova), pa nepostojeća API ruta i dalje daje `401`/`404` ProblemDetails, a kriva metoda `405`; nepostojeća datoteka (putanja s točkom) neprijavljenom daje `401` kao i prije; `POST` na React rutu prijavljenom daje `405` ProblemDetails (fallback je registriran samo za `GET`/`HEAD`; neprijavljeni dobiva `401`, a bez `X-Requested-With` `400`). Adresa s praznim prvim segmentom (`//api/x`) dobiva `index.html` — bezopasno, jer je HTML ionako javan i to nije API ruta. Sve se uključuje **samo ako postoji `wwwroot/index.html` pri pokretanju backenda** (prvi build dok backend radi traži ponovno pokretanje), pa razvoj s Viteom i testovi rade kao prije (testni API ima webroot koji ne postoji, `SpaFactory` lažni build). `index.html` ima `Cache-Control: no-cache`, `assets/*` (hash u imenu) godinu dana `immutable` | Pravo `Production` okruženje tražilo bi tajne izvan user-secrets (koji se čitaju samo u Developmentu) i posebne postavke, bez servera na koji bi se išlo. Ograničenje rute umjesto zasebnog fallbacka za `/api` čuva `405` za krivu metodu i ne dodaje nove endpointe. `no-cache` na `index.html` znači da nakon novog builda preglednik ne drži stare skripte |
| D63 | SQL dump (7.6): `database/studentplanner.sql` iz **privremene čiste baze** (migracije + demo seed), nikad iz razvojne; bez `CREATE DATABASE` (uvozi se u bazu bilo kojeg imena) i s `__EFMigrationsHistory`. Demo računi u dumpu imaju lozinku posebno postavljenu samo za seed te baze, ne iz user-secrets; **lozinka nije u repozitoriju** nego se predaje kroz LMS u `.txt` datoteci (upute profesora: pristupni podaci testnih računa kroz LMS; izmijenjeno u 7.7, prije je bila zapisana u README-u). Datumi demo podataka zamrznuti su na dan dumpa; nakon nove migracije dump se radi ponovno | Razvojna baza ima stvarne račune i Google token, pa ne smije u git. Ocjenjivač se mora moći prijaviti bez user-secrets, a lozinka demo računa bez stvarnih podataka nije prava tajna, ali upute traže da pristupni podaci testnih računa idu kroz LMS, ne u repozitorij. Za svježe relativne datume dovoljno je obrisati demo studenta i pokrenuti backend (D40) |
| D64 | Usklađivanje s profesorovim uputama (7.7, prvi dio; **mijenja D48, D49 i D52**): (1) **pretraga obavijesti** `?search=` (do 100 znakova) na `GET /announcements` i `GET /admin/announcements`, u naslovu, sažetku ili sadržaju, bez razlike velikih i malih slova i dijakritika (kolacija), uz ostale filtre; na frontendu polje „Traži“ (Enter ili gumb, u adresi) i prazno stanje „Nema rezultata pretrage“; (2) **Urednik mijenja samo svoje obavijesti, Admin sve**: uređivanje, objava, povlačenje, brisanje i slika tuđe obavijesti → `403` (ProblemDetails, novi `ServiceStatus.Forbidden`), nepostojeća i dalje `404` (provjera postojanja prva); CMS popis i detalj i dalje pokazuju sve obavijesti, a odgovori imaju `authorId` da frontend za tuđu nudi samo „Pregledaj“ (prikaz samo za čitanje); (3) **kategorije mijenja samo Admin** (`[Authorize(Roles = Admin)]` na POST/PUT/DELETE uz `EditorOrAdmin` na klasi), Urednik ih i dalje čita i bira u formi; kartica kategorija u CMS-u samo za Admina. Svjesno se **ne rade** mobilni prikaz (D9), javni popis obavijesti bez prijave i uređivač obogaćenog teksta (D49) | Profesorove upute: Urednik „izrada i uređivanje vlastitih vijesti“, Administrator „upravljanje svim vijestima, kategorijama“, pretraživanje vijesti prema naslovu ili sadržaju, test „pokušaj urednika da mijenja tuđu vijest“. `403`, a ne `404`, jer Urednik obavijest smije vidjeti (nije privatni podatak kao zadatak), samo je ne smije mijenjati. Pretraga je ista u oba popisa (`AnnouncementSearch`), pa se ponaša jednako |
| D65 | Usklađivanje s profesorovim uputama (7.7, drugi dio; **mijenja D60**): (1) **promjena lozinke** `PUT /auth/me/password` s `{ currentPassword, newPassword }` → `204`; nova lozinka po istim pravilima kao kod registracije i različita od trenutne (`400` uz `NewPassword`), kriva trenutna `400` uz `CurrentPassword` (ne `401`, jer je korisnik prijavljen), `409` pri istodobnoj izmjeni, `429` isti rate limit kao prijava. Nakon promjene **odjavljuju se sve sesije, i trenutna** (Identity mijenja security stamp, ostale sesije padaju unutar minute kao kod D55, trenutni kolačić se briše), a frontend vodi na `/login?lozinka=promijenjena` s porukom „Lozinka je promijenjena…“ — jednostavnije i sigurnije od zadržavanja trenutne sesije. Kartica „Lozinka“ na Postavkama ispod profila (trenutna, nova, potvrda). Kriva trenutna lozinka **ne broji se u zaključavanje** računa (Identity `ChangePasswordAsync` ne zove `AccessFailedAsync`; korisnik je već prijavljen), od pogađanja štiti rate limit. (2) **Vrijeme dohvata Googlea**: `sources.googleFetchedAtUtc` uz `GET /calendar` (trenutak stvarnog dohvata, spremljen u cache zajedno s događajima, pa ga odgovor iz cachea ne pomiče; `null` kad Google nije `ok`); iznad kalendara piše „Google Calendar: podaci dohvaćeni dd/MM/yyyy HH:mm.“ (lokalno vrijeme preglednika). (3) **Stranica „O projektu“** `/about`, javna (kao početna, prijavljenog vodi u aplikaciju), poveznica u zaglavlju i podnožju početne: svrha, uloge i korištene tehnologije; sadržaj u `aboutContent.ts`. |
| D66 | Dokumentacija API-ja (7.7, treći dio): ručno pisana u `docs/api/` (README sa zajedničkim pravilima i popisom, pa datoteka po grupi resursa), jer upute traže za **svaki** endpoint metodu i putanju, ovlasti, parametre, primjer zahtjeva, primjer odgovora i moguće greške; OpenAPI/Scalar ostaje kao interaktivni opis istog API-ja, ali bez primjera i hrvatskih objašnjenja. Statusi i polja preuzeti iz OpenAPI dokumenta (`/openapi/v1.json`), primjeri provjereni na pokrenutom backendu. Uz to `docs/testing.md` dobiva tablicu 15 scenarija iz uputa (očekivano, dobiveno, gdje je provjereno); mobilni prikaz je označen kao izvan opsega (D9), ne kao prošao test. | Jedan dokument od 66 endpointa bio bi predug; podjela prati kontrolere i grupe iz 9.2 |

*Nova odluka = novi redak. Promjena odluke = ažurirati redak i navesti zašto.*

---

## 15. Upute za AI agenta

Kratka verzija nalazi se u `CLAUDE.md` (učitava se automatski).

### 15.1 Kontekst

- Fakultetski projekt koji student radi **samostalno** i mora ga znati objasniti na obrani.
  Student zna C/C++ i osnove C#-a; React i ASP.NET mu nisu svakodnevni alati.
- Ovaj dokument je izvor istine. Prije većeg zadatka pročitaj relevantno poglavlje.

### 15.2 Način rada

1. **Radi po ciklusu iz 12.1:** plan → backend → testovi → frontend → provjera → commit.
   Prije koda objasni plan (koje datoteke i zašto) i čekaj potvrdu.
2. **Jedan feature odjednom**, uz testove prema 12.2. Nikad pola aplikacije u jednom potezu.
3. **Objašnjavaj** nove koncepte kratko, po mogućnosti uspoređujući s C/C++-om.
4. Boilerplate i konfiguraciju smiješ napisati sam; poslovnu logiku radi zajedno sa studentom.
5. **Nikad ne commitaj ni pushaj** (ni `git reset`, `git rebase` ni druge naredbe koje mijenjaju
   povijest), čak ni kad se čini kao sljedeći logičan korak. Predloži commit poruku i stani;
   student pregleda promjene, commita i pusha ručno. Smiješ koristiti `git status`, `git diff`, `git log`.
6. Nakon izmjena pokreni `dotnet build` / `dotnet test` / `npm run build` / `npm run lint` i javi rezultat.

### 15.3 Tvrda pravila

- Struktura iz poglavlja 5. **Jedna odgovornost po datoteci**; datoteka preko ~200–300
  linija se razdvaja; nikad sve u jednu datoteku.
- Stilovi kroz Tailwind/shadcn, bez velikih ručnih CSS datoteka. Samo desktop.
- Pravila izračuna (hitno, kasni, produktivnost, prosjek, raspored) **samo prema poglavlju 7**;
  ako nešto nije definirano, pitaj.
- Kontroleri vraćaju DTO-e; greške kroz ProblemDetails; tuđi zapis `404`.
- API vraća samo JSON; svaki endpoint ima `[ProducesResponseType]` za sve statuse (9.1).
  ProblemDetails naslovi su standardni engleski, hrvatske poruke su na frontendu (D19).
- `UserId` uvijek iz claimsa, nikad iz zahtjeva.
- Trenuci u UTC; rokovi i raspored kao lokalni datum/vrijeme (8).
- `dotnet-ef` samo kao lokalni alat (`dotnet tool restore`), nikad globalni (3.3).
- Tajne samo u user-secrets.
- Bez CQRS/MediatR/repository patterna/JWT-a/mikroservisa.
- Ništa iz 2.2 dok 2.1 nije gotovo; ništa iz 2.3.
- Ne piši seminar umjesto studenta.
- Ako je zahtjev u sukobu s ovim dokumentom, upozori i pitaj.

### 15.4 Kad završiš zadatak

- Sažetak za code review na kraju svakog koraka: stvorene/izmijenjene datoteke (s kratkim
  opisom), instalirani paketi s verzijama, ključne odluke i zašto, što je otvoreno, kako
  provjeriti da radi.
- Ako je donesena nova odluka, predloži redak za poglavlje 14.
- Predloži commit poruku (ali ne commitaj).
