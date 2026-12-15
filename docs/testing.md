# Testiranje — StudentPlanner

## Ručni testovi

Popis za ručni prolaz kroz aplikaciju prije predaje (PLAN Faza 7, korak 7.4). Svaka stavka kaže
**što napraviti** i **što se očekuje**. Kvačica znači da se ponaša kako piše; svaki problem upiše se
u [Nađeni problemi](#nađeni-problemi) i popravlja zasebnim commitom.

### Priprema

- [ ] Build za predaju (D62): `cd frontend && npm run build:wwwroot`, zatim
      `cd backend/StudentPlanner.Api && dotnet run --launch-profile wwwroot`; aplikacija je na
      http://localhost:5282.
- [ ] Svježi demo podaci: obrisati demo studenta (SQL u README-u, sekcija „Demo računi“) i ponovno
      pokrenuti backend; u konzoli piše „Demo podaci su stvoreni za student@studentplanner.hr.“
- [ ] Rezolucija: Chrome DevTools (`F12`) → *Toggle device toolbar* (`Ctrl+Shift+M`) → *Responsive*,
      upisati **1366 × 768**, odnosno **1920 × 1080**; zoom preglednika 100 %.
- [ ] Za prazna stanja: registrirati **novi račun** (npr. `prazan@test.hr`) i koristiti ga u
      odjeljku [Prazna stanja](#prazna-stanja). Na njemu se testira i zaključavanje prijave, da se ne
      zaključaju demo računi.

### Javni dio

- [ ] `/` — početna: opis, koraci „kako koristiti“, slika dashboarda, gumbi za registraciju i prijavu rade.
- [ ] `/register` — prazna forma i neispravan e-mail daju hrvatske poruke uz polja; lozinka kraća od
      8 znakova ili bez slova/broja odbijena; postojeći e-mail daje poruku da je zauzet.
- [ ] Uspješna registracija vodi na dashboard novog korisnika (uloga Student).
- [ ] `/login` — kriva lozinka: poruka bez otkrivanja postoji li račun; ispravna prijava vodi na dashboard.
- [ ] Zaključavanje (na novom računu): 5 krivih lozinki zaredom → poruka da je previše pokušaja, s
      vremenom čekanja; ni ispravna lozinka ne prolazi dok vrijeme ne istekne.
- [ ] Neprijavljen otvoriti http://localhost:5282/app/tasks → preusmjerenje na prijavu.
- [ ] Odjava iz izbornika korisnika → početna/prijava; „natrag“ u pregledniku ne prikazuje privatne podatke.
- [ ] Osvježavanje (`F5`) na `/app/calendar` i `/app/tasks/<id>` ostaje na istoj stranici (D62).
- [ ] Nepostojeća adresa (npr. `/nesto`) → stranica „Stranica ne postoji“.

### Student (demo račun `student@studentplanner.hr`)

**Dashboard (`/app`)**
- [ ] Hitni zadaci (kasne, danas/sutra, hitni), odbrojavanje do ispita, „Napredak danas“ (1 od 3),
      tjedna produktivnost (stupci u ovom tjednu), „predano na vrijeme“ (~86 %), današnji raspored
      (radnim danom), traka s najnovijom obavijesti.
- [ ] Klik na zadatak, ispit i obavijest vodi na detalj; „natrag“ vraća na dashboard.

**Semestri i kolegiji (`/app/semesters`, `/app/courses/:id`)**
- [ ] Tri semestra s oznakom statusa (prošli, tekući, nadolazeći); tekući je istaknut.
- [ ] Novi semestar: neispravni datumi (kraj prije početka) daju poruku; ispravan se pojavi na popisu.
- [ ] Uređivanje i brisanje semestra (s potvrdom koja kaže što se briše).
- [ ] Novi kolegij u semestru: naziv, kratica, boja, ECTS; validacija (npr. ECTS izvan raspona).
- [ ] Kolegij: dodati, urediti i obrisati termin rasporeda (dan, vrijeme, vrsta, dvorana, parni/neparni tjedni).
- [ ] Stranica kolegija prikazuje raspored, zadatke kolegija i ocjenu.

**Zadaci (`/app/tasks`, `/app/tasks/:id`)**
- [ ] Popis: filtri (status, kolegij, tip, prioritet…) i pretraga mijenjaju popis i ostaju u adresi
      (osvježavanje ih zadrži); stranice popisa rade.
- [ ] Oznake „kasni“ i „hitno“ imaju i tekst, ne samo boju.
- [ ] Novi zadatak (gumb „+ Novo“): obavezna polja i rok; neispravan unos daje poruke uz polja.
- [ ] Promjena statusa (u tijeku, završen, otkazan) s popisa i s detalja; završen nestaje iz hitnih.
- [ ] Detalj: podzadaci — dodati, preimenovati, označiti, obrisati; napredak se mijenja.
- [ ] Uređivanje i brisanje zadatka (s potvrdom).

**Kalendar (`/app/calendar`)**
- [x] Prikazi dan, tjedan i mjesec; tjedan počinje ponedjeljkom; datumi na hrvatskom.
- [x] Vidljiva predavanja (boja kolegija), rokovi zadataka i vlastiti događaji; parni/neparni tjedni točni.
- [x] Novi događaj (klik na prazan termin ili gumb): kraj prije početka odbijen; događaj se pojavi.
- [x] Uređivanje i brisanje događaja; klik na rok vodi na zadatak.
- [x] Google povezan: sivi događaji s oznakom „G“, klik otvara detalje i „Otvori u Google Calendaru“.
- [x] Google nije povezan: sivi redak „Google Calendar nije povezan.“ s poveznicom na Postavke.
- [x] Klik na datum u zaglavlju tjedna ili na broj dana u mjesecu otvara dnevni prikaz tog dana.

**Ocjene (`/app/grades`)**
- [ ] Prosjek (semestar i ukupno), ECTS ostvaren/upisan; pali (1) i neocijenjeni se ne broje u prosjek.
- [ ] Upis i promjena ocjene u tablici odmah mijenjaju prosjek.

**Obavijesti (`/app/announcements`)**
- [ ] Popis objavljenih (bez skica), filtar po kategoriji; detalj s datumom, autorom i slikom (ako je ima).

**Postavke (`/app/settings`)**
- [ ] Profil: promjena imena odmah se vidi u izborniku; „Odustani“ vraća spremljeno; prazno ime odbijeno.
- [ ] Promjena zone: upozorenje ako se razlikuje od zone računala, „Koristi zonu računala“ radi.
- [ ] Google: „Poveži“ → Google → povratak s porukom „Google Calendar je povezan.“; „Odspoji“ uz potvrdu.
- [ ] „Odustani“ na Googleovoj stranici → poruka da je povezivanje otkazano.

### Urednik (`urednik@studentplanner.hr`)

- [ ] U izborniku je CMS; `/admin/users` → „Nemaš pristup“.
- [ ] Nova obavijest: naslov, sažetak, sadržaj, kategorija; spremi kao skicu (nije vidljiva studentu).
- [ ] Objavi → vidljiva studentu na popisu i na dashboardu; Povuci → nestaje kod studenta.
- [ ] Slika: JPEG/PNG/WebP do 2 MB se učita i prikaže; druga vrsta ili veća datoteka daje poruku.
- [ ] Kategorije: dodati, preimenovati i obrisati (kategorija s obavijestima se ne može obrisati).
- [ ] Brisanje obavijesti traži potvrdu.

### Admin (`admin@studentplanner.hr`)

- [ ] `/admin/users`: popis s pretragom (Enter ili „Traži“) i stranicama; izmišljeni studenti, Ivan Novak „Deaktiviran“.
- [ ] Vlastiti red ima „(ti)“ i ne može se mijenjati.
- [ ] Promjena uloge drugog korisnika (uz potvrdu); taj korisnik se mora ponovno prijaviti.
- [ ] Deaktivacija prijavljenog korisnika (npr. novi račun u drugom pregledniku): unutar minute gubi
      pristup; aktivacija vraća pristup.

### Zaštita u pregledniku

- [ ] Kao student otvoriti `/admin/announcements` i `/admin/users` → „Nemaš pristup“.
- [ ] Kao novi račun otvoriti `/app/tasks/<id demo studentovog zadatka>` → „Zadatak ne postoji“ (tuđi = 404).
- [ ] Kao novi račun otvoriti `/app/courses/<id demo studentovog kolegija>` → poruka da ne postoji.

### Prazna stanja

S novim računom, bez podataka:
- [ ] Dashboard: poziv „Napravi prvi semestar“ (ili sl.), bez grešaka i praznih grafova koji zbunjuju.
- [ ] Semestri, zadaci, kalendar, ocjene: svaki ima prazno stanje s pozivom na akciju.
- [ ] Zadaci s filtrom koji ništa ne nalazi: „Nema zadataka za ove filtre“.
- [ ] Obavijesti bez objavljenih (urednik povuče sve, ili nova baza): prazno stanje.

### Greške

- [ ] Zaustaviti backend dok je aplikacija otvorena → ekrani pokazuju poruku greške (ne prazan ekran
      ni beskonačno učitavanje); nakon ponovnog pokretanja osvježavanje radi.
- [ ] Zaustaviti MySQL (servis `MySQL91`) → http://localhost:5282/api/v1/health vraća `503`, a
      aplikacija poruku greške; nakon pokretanja MySQL-a radi dalje.
- [ ] Google nedostupan ili opozvana dozvola (myaccount.google.com/permissions, pa prijeći na drugi
      tjedan) → žuta poruka iznad kalendara, ostali podaci normalno.
- [ ] Sve poruke grešaka su na hrvatskom i ne prikazuju tehničke detalje.

### Rezolucije

Na **1366 × 768** i **1920 × 1080**: ništa ne izlazi iz okvira, nema vodoravnog scrolla, tablice i
dijalozi stanu, tekst nije odrezan.

| Ekran | 1366 × 768 | 1920 × 1080 |
|---|---|---|
| Početna | [ ] | [ ] |
| Prijava / registracija | [ ] | [ ] |
| Dashboard | [ ] | [ ] |
| Kalendar (tjedan i mjesec) | [ ] | [ ] |
| Semestri, kolegij | [ ] | [ ] |
| Zadaci, detalj zadatka | [ ] | [ ] |
| Ocjene | [ ] | [ ] |
| Obavijesti, detalj | [ ] | [ ] |
| Postavke | [ ] | [ ] |
| CMS (popis, uređivanje) | [ ] | [ ] |
| Korisnici | [ ] | [ ] |
| Dijalozi (zadatak, događaj, potvrda) | [ ] | [ ] |

### Tipkovnica i pristupačnost

- [ ] `Tab` prolazi kroz izbornik, forme i gumbe redom; fokus je uvijek vidljiv.
- [ ] `Esc` zatvara dijaloge i izbornike; fokus se vraća na gumb koji ih je otvorio.
- [ ] Forme se šalju s `Enter`; greška u formi stavlja fokus na prvo neispravno polje.

### Zapisnik prolaza

| Datum | Tko | Commit (`git log -1 --oneline`) | Rezultat |
|---|---|---|---|
| | | | |

### Nađeni problemi

| # | Ekran | Opis | Commit popravka |
|---|---|---|---|
| 1 | Kalendar | Postojali su samo prikazi tjedan i mjesec, a O8 traži i dan. Dodan dnevni prikaz („Dan“) i klik na datum koji otvara taj dan (D44). | `fix(calendar): dnevni prikaz (O8)` |
