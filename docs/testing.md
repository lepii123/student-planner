# Testiranje — StudentPlanner

Kako je aplikacija testirana: automatski testovi (backend i frontend), API testovi u Brunu i ručni
prolaz kroz aplikaciju. Strategija je u [PLAN 12.2](PLAN.md#122-strategija-testiranja); testovi su
pisani uz svaki feature, ne na kraju.

## Pregled

| Vrsta | Alat | Gdje | Broj (prosinac 2026.) |
|---|---|---|---|
| Unit (backend) — pravila bez baze i HTTP-a | xUnit | `backend/StudentPlanner.Tests/Unit/` | 283 testa, 22 klase |
| Integracijski (backend) — endpointi s pravom bazom | xUnit + `WebApplicationFactory` | `backend/StudentPlanner.Tests/Integration/` | 453 testa, 46 klasa |
| Unit (frontend) — čiste pomoćne funkcije | Vitest | uz datoteku, `*.test.ts` u `frontend/src/` | 418 testova, 47 datoteka |
| API (ručno ili CLI) | Bruno | `api-tests/` | 36 zahtjeva, 9 mapa |
| Ručni prolaz u pregledniku | — | [Ručni testovi](#ručni-testovi) | 65 stavki + 24 provjere rezolucije |

Broj testova xUnit računa po slučaju (svaki `InlineData` u `[Theory]` je jedan test). Komponente
Reacta se ne testiraju automatski (PLAN 12.2): cilj je da su pravila iz poglavlja 7 i sigurnost
dokazani testom, a ne postotak pokrivenosti.

## Pokretanje

**Backend** — preduvjet je baza `studentplanner_test` i connection string u user-secrets testnog projekta:

```powershell
cd backend/StudentPlanner.Tests
dotnet user-secrets set "ConnectionStrings:Test" "Server=localhost;Port=3306;Database=studentplanner_test;User=studentplanner;Password=<lozinka>"
cd ..
dotnet test                       # svi testovi
dotnet test --filter "FullyQualifiedName~Unit"          # samo unit
dotnet test --filter "FullyQualifiedName~TaskOwnership" # jedna klasa
```

- Ako backend radi (`dotnet run`), drži zaključan `bin/Debug`; tada `dotnet test -c Release`.
- Testovi **brišu i ponovno stvaraju** testnu bazu na početku; zaštita u `TestDatabase.cs` odbija
  pokretanje ako connection string ne pokazuje na bazu `studentplanner_test`.

**Frontend:**

```powershell
cd frontend
npm run test      # Vitest
npm run build     # TypeScript provjera + build
npm run lint      # oxlint
```

**Bruno** (backend mora biti pokrenut, vidi [README](../README.md#api-testovi-bruno)):

```powershell
cd api-tests
npx @usebruno/cli run --env Local
```

## Kako rade integracijski testovi

- `WebApplicationFactory<Program>` pokreće **cijeli API u memoriji** (bez pravog porta), s istim
  middlewareom, autentifikacijom i validacijom kao pravi backend; HTTP klijent šalje kolačić prijave i
  zaglavlje `X-Requested-With` kao frontend (`ApiFactoryBase.CreateApiClient`).
- Baza je **prava MySQL baza** `studentplanner_test`, s istim migracijama kao razvojna
  (`TestWebApplicationFactory`: `EnsureDeleted` + `Migrate` na početku).
- Sve integracijske klase su u jednoj xUnit kolekciji (`IntegrationCollection`), pa se ne izvode
  paralelno i ne gaze si podatke; svaki test stvara vlastite korisnike (`TestUsers`), pa ne ovisi o
  redoslijedu.
- **Google se nikad ne zove:** `FakeGoogleOAuthClient` i `FakeGoogleEventsClient` glume Google prema
  ulaznim podacima (npr. kod koji Google odbija, `invalid_grant`, timeout).
- Slike obavijesti idu u privremenu mapu, a webroot je mapa bez React builda (ili lažni build u
  `SpaFactory`), pa testovi ne ovise o stanju razvojnog računala.
- Posebne varijante API-ja su zasebne factory klase: baza nedostupna (`UnavailableDatabaseFactory`),
  niski rate limit (`RateLimitedFactory`), Google bez postavki (`GoogleNotConfiguredFactory`),
  provjera sesije odmah (`ImmediateSessionCheckFactory`).

## Pravila iz poglavlja 7 → testovi

| Pravilo (PLAN) | Unit | Integracijski |
|---|---|---|
| 7.1 Rok zadatka, 7.2 „kasni“ i „hitno“ | `TaskRulesTests` | `TaskFilterTests`, `TaskStatusTests` |
| 7.3 Produktivnost (danas, tjedan, na vrijeme) | `DashboardRulesTests` | `DashboardEndpointsTests` |
| 7.4 Odbrojavanje do ispita | `DashboardRulesTests` | `DashboardEndpointsTests` |
| 7.5 Raspored (tjedni, parni/neparni, pomak sata) | `LectureOccurrencesTests`, `LocalTimeConverterTests`, `CalendarItemsTests` | `CalendarEndpointsTests`, `ScheduleEndpointsTests` |
| 7.6 Semestri (status iz datuma, izmjene) | `SemesterRulesTests` | `SemesterStatusTests`, `SemesterEditRulesTests` |
| 7.7 Ocjene i prosjek | `GradeRulesTests` | `GradeEndpointsTests` |
| Demo podaci za video (D40) | `DemoCompletionTests` | `DemoDataSeederTests` |

## Sigurnost (PLAN 10.3 i 10.4) → testovi

| Zahtjev | Testovi |
|---|---|
| Student A ne može pročitati, izmijeniti ni obrisati tuđe podatke (`404`) | `SemesterOwnershipTests`, `CourseOwnershipTests`, `ScheduleOwnershipTests`, `TaskOwnershipTests` (i podzadaci), `EventOwnershipTests`, `CalendarOwnershipTests`, `DashboardOwnershipTests`, `GradeOwnershipTests` |
| Student nema pristup `/admin/*` (`403`); neprijavljeni dobiva `401`, ne `302` | `RoleAuthorizationTests`, `AdminUserEndpointsTests`, `AdminAnnouncementEndpointsTests`, `AuthEndpointsTests` (`Me_WithoutLogin_Returns401ProblemDetailsNotRedirect`) |
| Deaktiviran korisnik gubi pristup unutar minute; promjena uloge odjavljuje | `SessionInvalidationTests` |
| CSRF: izmjene bez `X-Requested-With` → `400` | `XRequestedWithTests` |
| Zaključavanje nakon 5 krivih lozinki, rate limit prijave i registracije (`429`) | `LoginLockoutTests`, `AuthRateLimitTests` |
| JSON Schema za `POST /tasks` (valjan i nevaljan zahtjev) | `JsonSchemaValidatorTests`, `TaskSchemaTests` |
| Urednik ne može mijenjati tuđu obavijest (`403`, nepostojeća `404`); kategorije mijenja samo Admin (D64) | `AnnouncementOwnershipTests`, `AnnouncementCategoryEndpointsTests` (`AdminEndpoints_AsEditor_ReadOnly`), `AnnouncementRulesTests` (`CanModify_AuthorOrAdmin`) |
| Promjena lozinke traži trenutnu lozinku i odjavljuje sve sesije (D65) | `PasswordChangeTests` |
| Upload slike: vrsta po stvarnim bajtovima, veličina, samo Urednik/Admin | `ImageFileRulesTests`, `AdminAnnouncementImageEndpointsTests` |
| Google OAuth: `state` vezan uz korisnika, istek, tuđi ili ponovljeni `state` | `GoogleOAuthStateTests`, `GoogleCalendarConnectTests` |
| Greške bez internih detalja (baza nedostupna → `503` bez poruke drivera) | `HealthEndpointTests` |
| React fallback ne vraća HTML za `/api` i `/uploads` | `SpaHostingTests` |

## Bruno

Kolekcija u `api-tests/` služi za ručno isprobavanje API-ja i za demonstraciju JSON Scheme na videu.
Zahtjevi idu redom kroz mape `1 Auth` … `9 Logout`; svaki ima provjere (`tests`) statusa i odgovora.

- Prijava računom iz `api-tests/.env` (`LOGIN_EMAIL`, `LOGIN_PASSWORD`; nije u gitu); račun mora biti **Student**,
  jer mapa `6 Announcements` i `7 Admin users` provjeravaju `403`.
- Kolekcija stvara zadatak (`2 Tasks`), događaj (`4 Calendar`) te semestar i kolegij (`5 Grades`);
  svaka mapa obriše ono što je sama stvorila.
- Mapa `8 Google` **odspaja** Google s Bruno računa, pa za Bruno ne koristiti račun povezan s Google
  Calendarom (isto piše u README-u).
- `2 Tasks/Create task (invalid - schema)` pokazuje `400` s greškama JSON Scheme, a
  `3 Schemas/Get create-task schema` vraća samu shemu.

## Ručni testovi

Popis za ručni prolaz kroz aplikaciju prije predaje (PLAN Faza 7, korak 7.4). Svaka stavka kaže
**što napraviti** i **što se očekuje**. Kvačica znači da se ponaša kako piše; svaki problem upiše se
u [Nađeni problemi](#nađeni-problemi) i popravlja zasebnim commitom.

### Priprema

- [x] Build za predaju (D62): `cd frontend && npm run build:wwwroot`, zatim
      `cd backend/StudentPlanner.Api && dotnet run --launch-profile wwwroot`; aplikacija je na
      http://localhost:5282.
- [x] Svježi demo podaci: obrisati demo studenta (SQL u README-u, sekcija „Demo računi“) i ponovno
      pokrenuti backend; u konzoli piše „Demo podaci su stvoreni za student@studentplanner.hr.“
- [x] Rezolucija: Chrome DevTools (`F12`) → *Toggle device toolbar* (`Ctrl+Shift+M`) → *Responsive*,
      upisati **1366 × 768**, odnosno **1920 × 1080**; zoom preglednika 100 %.
- [x] Za prazna stanja: registrirati **novi račun** (npr. `prazan@test.hr`) i koristiti ga u
      odjeljku [Prazna stanja](#prazna-stanja). Na njemu se testira i zaključavanje prijave, da se ne
      zaključaju demo računi.

### Javni dio

- [x] `/` — početna: opis, koraci „kako koristiti“, slika dashboarda, gumbi za registraciju i prijavu rade.
- [x] `/register` — prazna forma i neispravan e-mail daju hrvatske poruke uz polja; lozinka kraća od
      8 znakova ili bez slova/broja odbijena; postojeći e-mail daje poruku da je zauzet.
- [x] Uspješna registracija vodi na dashboard novog korisnika (uloga Student).
- [x] `/login` — kriva lozinka: poruka bez otkrivanja postoji li račun; ispravna prijava vodi na dashboard.
- [x] Zaključavanje (na novom računu): 5 krivih lozinki zaredom → poruka da je previše pokušaja, s
      vremenom čekanja; ni ispravna lozinka ne prolazi dok vrijeme ne istekne.
- [x] Neprijavljen otvoriti http://localhost:5282/app/tasks → preusmjerenje na prijavu.
- [x] Odjava iz izbornika korisnika → početna/prijava; „natrag“ u pregledniku ne prikazuje privatne podatke.
- [x] Osvježavanje (`F5`) na `/app/calendar` i `/app/tasks/<id>` ostaje na istoj stranici (D62).
- [x] Nepostojeća adresa (npr. `/nesto`) → stranica „Stranica ne postoji“.
- [ ] `/about` — „O projektu“ (svrha, uloge, tehnologije); poveznica u zaglavlju i podnožju početne (D65).

### Student (demo račun `student@studentplanner.hr`)

**Dashboard (`/app`)**
- [x] Hitni zadaci (kasne, danas/sutra, hitni), odbrojavanje do ispita, „Napredak danas“ (1 od 3),
      tjedna produktivnost (stupci u ovom tjednu), „predano na vrijeme“ (~86 %), današnji raspored
      (radnim danom), traka s najnovijom obavijesti.
- [x] Klik na zadatak, ispit i obavijest vodi na detalj; „natrag“ vraća na dashboard.

**Semestri i kolegiji (`/app/semesters`, `/app/courses/:id`)**
- [x] Tri semestra s oznakom statusa (prošli, tekući, nadolazeći); tekući je istaknut.
- [x] Novi semestar: neispravni datumi (kraj prije početka) daju poruku; ispravan se pojavi na popisu.
- [x] Uređivanje i brisanje semestra (s potvrdom koja kaže što se briše).
- [x] Novi kolegij u semestru: naziv, kratica, boja, ECTS; validacija (npr. ECTS izvan raspona).
- [x] Kolegij: dodati, urediti i obrisati termin rasporeda (dan, vrijeme, vrsta, dvorana, parni/neparni tjedni).
- [x] Stranica kolegija prikazuje raspored, zadatke kolegija i ocjenu.

**Zadaci (`/app/tasks`, `/app/tasks/:id`)**
- [x] Popis: filtri (status, kolegij, tip, prioritet…) i pretraga mijenjaju popis i ostaju u adresi
      (osvježavanje ih zadrži); stranice popisa rade.
- [x] Oznake „kasni“ i „hitno“ imaju i tekst, ne samo boju.
- [x] Novi zadatak (gumb „+ Novo“): obavezna polja i rok; neispravan unos daje poruke uz polja.
- [x] Promjena statusa (u tijeku, završen, otkazan) s popisa i s detalja; završen nestaje iz hitnih.
- [x] Detalj: podzadaci — dodati, preimenovati, označiti, obrisati; napredak se mijenja.
- [x] Uređivanje i brisanje zadatka (s potvrdom).

**Kalendar (`/app/calendar`)**
- [x] Prikazi dan, tjedan i mjesec; tjedan počinje ponedjeljkom; datumi na hrvatskom.
- [x] Vidljiva predavanja (boja kolegija), rokovi zadataka i vlastiti događaji; parni/neparni tjedni točni.
- [x] Novi događaj (klik na prazan termin ili gumb): kraj prije početka odbijen; događaj se pojavi.
- [x] Uređivanje i brisanje događaja; klik na rok vodi na zadatak.
- [x] Google povezan: sivi događaji s oznakom „G“, klik otvara detalje i „Otvori u Google Calendaru“.
- [x] Google nije povezan: sivi redak „Google Calendar nije povezan.“ s poveznicom na Postavke.
- [x] Klik na datum u zaglavlju tjedna ili na broj dana u mjesecu otvara dnevni prikaz tog dana.
- [ ] Google povezan: iznad kalendara „Google Calendar: podaci dohvaćeni …“; unutar 5 min (cache) se vrijeme ne mijenja (D65).

**Ocjene (`/app/grades`)**
- [x] Prosjek (semestar i ukupno), ECTS ostvaren/upisan; pali (1) i neocijenjeni se ne broje u prosjek.
- [x] Upis i promjena ocjene u tablici odmah mijenjaju prosjek.

**Obavijesti (`/app/announcements`)**
- [x] Popis objavljenih (bez skica), filtar po kategoriji; detalj s datumom, autorom i slikom (ako je ima).
- [x] Pretraga po naslovu ili sadržaju (npr. „ispit“), zajedno s kategorijom; skice se ne nalaze;
      pojam bez rezultata → „Nema rezultata pretrage“ (D64).

**Postavke (`/app/settings`)**
- [x] Profil: promjena imena odmah se vidi u izborniku; „Odustani“ vraća spremljeno; prazno ime odbijeno.
- [x] Promjena zone: upozorenje ako se razlikuje od zone računala, „Koristi zonu računala“ radi.
- [x] Google: „Poveži“ → Google → povratak s porukom „Google Calendar je povezan.“; „Odspoji“ uz potvrdu.
- [x] „Odustani“ na Googleovoj stranici → poruka da je povezivanje otkazano.
- [x] Lozinka (na novom računu): kriva trenutna → poruka uz polje; nova ista kao trenutna ili bez broja →
      poruka; uspjeh → prijava s porukom „Lozinka je promijenjena…“, stara lozinka ne prolazi, nova prolazi;
      druga sesija (drugi preglednik) unutar minute traži prijavu (D65).

### Urednik (`urednik@studentplanner.hr`)

- [x] U izborniku je CMS; `/admin/users` → „Nemaš pristup“.
- [x] Nova obavijest: naslov, sažetak, sadržaj, kategorija; spremi kao skicu (nije vidljiva studentu).
- [x] Objavi → vidljiva studentu na popisu i na dashboardu; Povuci → nestaje kod studenta.
- [x] Slika: JPEG/PNG/WebP do 2 MB se učita i prikaže; druga vrsta ili veća datoteka daje poruku.
- [x] Brisanje obavijesti traži potvrdu.
- [x] Pretraga u CMS-u (Enter ili „Traži“): nalazi po naslovu, sažetku i sadržaju, u svim statusima;
      pojam bez rezultata → „Nema rezultata pretrage“, „Očisti“ vraća sve (D64).
- [x] Tuđa obavijest (demo podaci imaju samo urednikove, pa se prvo prijaviti kao admin i napisati
      jednu): kao urednik u izborniku samo „Pregledaj“ (i „Pogledaj kao
      student“ ako je objavljena); otvaranje pokazuje pregled bez forme i objašnjenje (D64).
- [x] Nema kartice kategorija; u formi se kategorija i dalje bira (D64).

### Admin (`admin@studentplanner.hr`)

- [x] Kategorije (kartica na Uređivanju obavijesti): dodati, preimenovati i obrisati (kategorija s
      obavijestima se ne može obrisati) (D64).
- [x] Urednikovu obavijest može urediti, povući i obrisati (D64).

- [x] `/admin/users`: popis s pretragom (Enter ili „Traži“) i stranicama; izmišljeni studenti, Ivan Novak „Deaktiviran“.
- [x] Vlastiti red ima „(ti)“ i ne može se mijenjati.
- [x] Promjena uloge drugog korisnika (uz potvrdu); taj korisnik se mora ponovno prijaviti.
- [x] Deaktivacija prijavljenog korisnika (npr. novi račun u drugom pregledniku): unutar minute gubi
      pristup; aktivacija vraća pristup.

### Zaštita u pregledniku

- [x] Kao student otvoriti `/admin/announcements` i `/admin/users` → „Nemaš pristup“.
- [x] Kao novi račun otvoriti `/app/tasks/<id demo studentovog zadatka>` → „Zadatak ne postoji“ (tuđi = 404).
- [x] Kao novi račun otvoriti `/app/courses/<id demo studentovog kolegija>` → poruka da ne postoji.

### Prazna stanja

S novim računom, bez podataka:
- [x] Dashboard: poziv „Napravi prvi semestar“ (ili sl.), bez grešaka i praznih grafova koji zbunjuju.
- [x] Semestri, zadaci, kalendar, ocjene: svaki ima prazno stanje s pozivom na akciju.
- [x] Zadaci s filtrom koji ništa ne nalazi: „Nema zadataka za ove filtre“.
- [x] Obavijesti bez objavljenih (urednik povuče sve, ili nova baza): prazno stanje.

### Greške

- [x] Zaustaviti backend dok je aplikacija otvorena → ekrani pokazuju poruku greške (ne prazan ekran
      ni beskonačno učitavanje); nakon ponovnog pokretanja osvježavanje radi.
- [x] Zaustaviti MySQL (servis `MySQL91`) → http://localhost:5282/api/v1/health vraća `503`, a
      aplikacija poruku greške; nakon pokretanja MySQL-a radi dalje.
- [x] Google nedostupan ili opozvana dozvola (myaccount.google.com/permissions, pa prijeći na drugi
      tjedan) → žuta poruka iznad kalendara, ostali podaci normalno.
- [x] Sve poruke grešaka su na hrvatskom i ne prikazuju tehničke detalje.

### Rezolucije

Na **1366 × 768** i **1920 × 1080**: ništa ne izlazi iz okvira, nema vodoravnog scrolla, tablice i
dijalozi stanu, tekst nije odrezan.

| Ekran | 1366 × 768 | 1920 × 1080 |
|---|---|---|
| Početna | [x] | [x] |
| Prijava / registracija | [x] | [x] |
| Dashboard | [x] | [x] |
| Kalendar (tjedan i mjesec) | [x] | [x] |
| Semestri, kolegij | [x] | [x] |
| Zadaci, detalj zadatka | [x] | [x] |
| Ocjene | [x] | [x] |
| Obavijesti, detalj | [x] | [x] |
| Postavke | [x] | [x] |
| CMS (popis, uređivanje) | [x] | [x] |
| Korisnici | [x] | [x] |
| Dijalozi (zadatak, događaj, potvrda) | [x] | [x] |

### Tipkovnica i pristupačnost

- [x] `Tab` prolazi kroz izbornik, forme i gumbe redom; fokus je uvijek vidljiv.
- [x] `Esc` zatvara dijaloge i izbornike; fokus se vraća na gumb koji ih je otvorio.
- [x] Forme se šalju s `Enter`; greška u formi stavlja fokus na prvo neispravno polje.

### Zapisnik prolaza

| Datum | Tko | Commit (`git log -1 --oneline`) | Rezultat |
|---|---|---|---|
| 15. 12. 2026. | Domagoj Lepen | `835a6f7 fix(calendar): dnevni prikaz (O8)` | Sve stavke prolaze; jedan nađeni problem (#1) popravljen prije kraja prolaza |

### Nađeni problemi

| # | Ekran | Opis | Commit popravka |
|---|---|---|---|
| 1 | Kalendar | Postojali su samo prikazi tjedan i mjesec, a O8 traži i dan. Dodan dnevni prikaz („Dan“) i klik na datum koji otvara taj dan (D44). | `fix(calendar): dnevni prikaz (O8)` |
