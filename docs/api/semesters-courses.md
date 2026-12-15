# Semestri, kolegiji, raspored i ocjene

[← Zajednička pravila](README.md). Svi endpointi traže prijavu i rade samo s podacima prijavljenog
korisnika: tuđi ili nepostojeći zapis u putanji je **`404`**, tuđi ili nepostojeći zapis u tijelu
zahtjeva je **`400`** uz to polje.

## Semestri

`SemesterResponse`:

```json
{ "id": 3, "name": "Zimski 2026./2027.", "startDate": "2026-10-01", "endDate": "2027-01-22",
  "status": "current", "courseCount": 5,
  "createdAtUtc": "2026-09-20T10:00:00Z", "updatedAtUtc": "2026-09-20T10:00:00Z" }
```

`status` se računa iz datuma u korisnikovoj zoni: `upcoming` · `current` · `ended`.

### `GET /semesters`

- **Odgovor `200`:** niz `SemesterResponse`, najnoviji prvi.

### `GET /semesters/current`

- **Odgovor `200`:** `SemesterResponse` tekućeg semestra; ako ga nema, najbližeg nadolazećeg, a inače zadnjeg završenog.
- **Greške:** `404` korisnik nema nijedan semestar.

### `GET /semesters/{id}`

- **Parametri:** `id` (cijeli broj, putanja).
- **Odgovor `200`:** `SemesterResponse`. **Greške:** `404`.

### `POST /semesters`

- **Tijelo:** `name` (obavezno, do 100), `startDate`, `endDate` (obavezni, `yyyy-MM-dd`).
- **Zahtjev:**
  ```json
  { "name": "Ljetni 2026./2027.", "startDate": "2027-02-22", "endDate": "2027-06-11" }
  ```
- **Odgovor `201`:** `SemesterResponse`, `Location: /api/v1/semesters/{id}`.
- **Greške `400`:** `EndDate` kraj nije poslije početka ili trajanje nije 12–18 tjedana · `StartDate`
  preklapa se s drugim semestrom korisnika · obavezna polja.

### `PUT /semesters/{id}`

- **Tijelo i pravila:** kao `POST`. **Odgovor `200`:** `SemesterResponse`. **Greške:** `400` kao `POST`, `404`.

### `DELETE /semesters/{id}`

Briše semestar i njegove kolegije (s rasporedom); zadaci i događaji tih kolegija ostaju bez kolegija.

- **Odgovor `204`.** **Greške:** `404`.

## Kolegiji

`CourseResponse`:

```json
{ "id": 7, "semesterId": 3, "name": "Baze podataka", "abbreviation": "BP", "color": "#2563EB",
  "ects": 6, "finalGrade": null, "createdAtUtc": "…", "updatedAtUtc": "…" }
```

### `GET /courses`

- **Parametri:** `semesterId` (upit, neobavezan) — samo kolegiji tog semestra; tuđi semestar daje prazan niz.
- **Odgovor `200`:** niz `CourseResponse` po nazivu.
- **Greške:** `400` `semesterId` nije broj.

### `GET /courses/{id}`

- **Odgovor `200`:** `CourseResponse`. **Greške:** `404`.

### `POST /courses`

- **Tijelo:** `name` (obavezno, do 100), `abbreviation` (do 10, neobavezno), `color` (obavezno, `#RRGGBB`),
  `ects` (obavezno, 1–30), `semesterId` (obavezno, vlastiti semestar).
- **Zahtjev:**
  ```json
  { "name": "Baze podataka", "abbreviation": "BP", "color": "#2563EB", "ects": 6, "semesterId": 3 }
  ```
- **Odgovor `201`:** `CourseResponse`, `Location: /api/v1/courses/{id}`.
- **Greške `400`:** `SemesterId` `"Semester not found."` (tuđi ili nepostojeći) · `Color` nije `#RRGGBB` ·
  `Ects` izvan 1–30 · obavezna polja.

### `PUT /courses/{id}`

- **Tijelo i pravila:** kao `POST` (kolegij se smije premjestiti u drugi vlastiti semestar). Ocjena se ne mijenja ovdje.
- **Odgovor `200`:** `CourseResponse`. **Greške:** `400` kao `POST`, `404`.

### `DELETE /courses/{id}`

Briše kolegij i njegov raspored; zadaci i događaji ostaju bez kolegija.

- **Odgovor `204`.** **Greške:** `404`.

### `PUT /courses/{id}/grade`

Upis, promjena ili brisanje konačne ocjene (kolegij bilo kojeg semestra).

- **Tijelo:** `finalGrade` (polje obavezno; 1–5 ili `null` za brisanje ocjene).
- **Zahtjev:** `{ "finalGrade": 4 }`
- **Odgovor `200`:** `CourseResponse` s novom ocjenom.
- **Greške:** `400` uz `FinalGrade` (izvan 1–5) · `400` polje nedostaje (`{}` nije isto što i `null`;
  greška čitanja JSON-a, ključ `$`) · `404`.

## Raspored kolegija

`ScheduleSlotResponse`:

```json
{ "id": 12, "courseId": 7, "dayOfWeek": "tuesday", "startTime": "10:15:00", "endTime": "11:45:00",
  "kind": "lecture", "recurrence": "weekly", "location": "D-204" }
```

Vrijednosti: `dayOfWeek` `monday` … `sunday` · `kind` `lecture` · `exercise` · `seminar` · `lab` ·
`recurrence` `weekly` · `evenWeeks` · `oddWeeks` (parni/neparni tjedni semestra).

### `GET /courses/{courseId}/schedule`

- **Odgovor `200`:** niz `ScheduleSlotResponse` po danu i vremenu. **Greške:** `404` kolegij.

### `GET /courses/{courseId}/schedule/{slotId}`

- **Odgovor `200`:** `ScheduleSlotResponse`. **Greške:** `404` kolegij ili termin.

### `POST /courses/{courseId}/schedule`

- **Tijelo:** `dayOfWeek`, `startTime`, `endTime` (`HH:mm`), `kind`, `recurrence` (svi obavezni), `location`
  (do 100, neobavezno). Termini se smiju preklapati.
- **Zahtjev:**
  ```json
  { "dayOfWeek": "tuesday", "startTime": "10:15", "endTime": "11:45", "kind": "lecture",
    "recurrence": "weekly", "location": "D-204" }
  ```
- **Odgovor `201`:** `ScheduleSlotResponse`, `Location: /api/v1/courses/{courseId}/schedule/{slotId}`.
- **Greške:** `400` uz `EndTime` (`"End time must be after start time."`, termin ne prelazi ponoć), nepoznata
  vrijednost enuma, obavezna polja · `404` kolegij.

### `PUT /courses/{courseId}/schedule/{slotId}`

- **Tijelo i pravila:** kao `POST`. **Odgovor `200`:** `ScheduleSlotResponse`. **Greške:** `400` kao `POST`, `404`.

### `DELETE /courses/{courseId}/schedule/{slotId}`

- **Odgovor `204`.** **Greške:** `404`.

## Ocjene

### `GET /grades/summary`

Prosjek i ECTS (pravila PLAN 7.7: **težinski prosjek po ECTS-u** samo položenih kolegija (2–5),
Σ(ocjena × ECTS) / Σ(ECTS), na dvije decimale; upisani ECTS = svi
kolegiji, ostvareni = položeni).

- **Parametri:** `semesterId` (upit, neobavezan) — bez njega ukupni pregled svih semestara.
- **Odgovor `200`:**
  ```json
  { "semesterId": 3, "average": 4.33, "earnedEcts": 18, "enrolledEcts": 30, "passedCount": 3,
    "courses": [
      { "courseId": 7, "name": "Baze podataka", "abbreviation": "BP", "color": "#2563EB", "ects": 6,
        "finalGrade": 5, "passed": true, "semesterId": 3, "semesterName": "Zimski 2026./2027." } ] }
  ```
  `average` je `null` kad nema položenih kolegija.
- **Greške:** `400` `semesterId` nije broj · `404` tuđi ili nepostojeći semestar.
