# Testiranje — StudentPlanner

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

**Ocjene (`/app/grades`)**
- [x] Prosjek (semestar i ukupno), ECTS ostvaren/upisan; pali (1) i neocijenjeni se ne broje u prosjek.
- [x] Upis i promjena ocjene u tablici odmah mijenjaju prosjek.

**Obavijesti (`/app/announcements`)**
- [x] Popis objavljenih (bez skica), filtar po kategoriji; detalj s datumom, autorom i slikom (ako je ima).

**Postavke (`/app/settings`)**
- [x] Profil: promjena imena odmah se vidi u izborniku; „Odustani“ vraća spremljeno; prazno ime odbijeno.
- [x] Promjena zone: upozorenje ako se razlikuje od zone računala, „Koristi zonu računala“ radi.
- [x] Google: „Poveži“ → Google → povratak s porukom „Google Calendar je povezan.“; „Odspoji“ uz potvrdu.
- [x] „Odustani“ na Googleovoj stranici → poruka da je povezivanje otkazano.

### Urednik (`urednik@studentplanner.hr`)

- [x] U izborniku je CMS; `/admin/users` → „Nemaš pristup“.
- [x] Nova obavijest: naslov, sažetak, sadržaj, kategorija; spremi kao skicu (nije vidljiva studentu).
- [x] Objavi → vidljiva studentu na popisu i na dashboardu; Povuci → nestaje kod studenta.
- [x] Slika: JPEG/PNG/WebP do 2 MB se učita i prikaže; druga vrsta ili veća datoteka daje poruku.
- [x] Kategorije: dodati, preimenovati i obrisati (kategorija s obavijestima se ne može obrisati).
- [x] Brisanje obavijesti traži potvrdu.

### Admin (`admin@studentplanner.hr`)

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
