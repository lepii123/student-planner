# Događaji, kalendar, dashboard i Google Calendar

[← Zajednička pravila](README.md). Svi endpointi traže prijavu; tuđi ili nepostojeći događaj je **`404`**.

## Vlastiti događaji

`EventResponse`:

```json
{ "id": 12, "courseId": null, "courseName": null, "courseColor": null, "title": "Trening",
  "description": null, "category": "sportHealth",
  "startAtUtc": "2026-12-16T17:00:00Z", "endAtUtc": "2026-12-16T18:30:00Z",
  "location": "Dvorana", "createdAtUtc": "…", "updatedAtUtc": "…" }
```

`category`: `university` · `study` · `work` · `sportHealth` · `social` · `family` · `personal` · `rest` · `other`.
Popis događaja ne postoji kao zaseban endpoint, dolazi kroz `GET /calendar`.

### `POST /events`

- **Tijelo:** `title` (obavezno, do 200), `category` (obavezno), `startAtUtc`, `endAtUtc` (obavezni,
  trenutak **s oznakom zone**: `…Z` ili `…+01:00`), `description` (do 2000), `courseId` (vlastiti
  kolegij), `location` (do 100). Vremena se spremaju na minutu.
- **Zahtjev:**
  ```json
  { "title": "Trening", "category": "sportHealth", "startAtUtc": "2026-12-16T18:00:00+01:00",
    "endAtUtc": "2026-12-16T19:30:00+01:00", "description": null, "courseId": null, "location": "Dvorana" }
  ```
- **Odgovor `201`:** `EventResponse`, `Location: /api/v1/events/{id}`.
- **Greške `400`:** vrijeme bez oznake zone (uz to polje) · `EndAtUtc` kraj nije poslije početka ili
  događaj traje dulje od 14 dana · godina izvan 2000–2100 · `CourseId` `"Course not found."` · obavezna polja.

### `GET /events/{id}`

- **Odgovor `200`:** `EventResponse`. **Greške:** `404`.

### `PUT /events/{id}`

- **Tijelo i pravila:** kao `POST`. **Odgovor `200`:** `EventResponse`. **Greške:** `400` kao `POST`, `404`.

### `DELETE /events/{id}`

- **Odgovor `204`.** **Greške:** `404`.

## `GET /calendar`

Sve što ide u kalendar, u jednom formatu: vlastiti događaji (`event`), rokovi zadataka (`deadline`),
predavanja iz rasporeda (`lecture`) i događaji iz Google Calendara (`google`, ako je povezan).

- **Parametri (upit, obavezni):** `from`, `to` — lokalni datumi `yyyy-MM-dd` u zoni korisnika; `to` nije
  uključen; raspon najviše 62 dana.
- **Primjer:** `GET /api/v1/calendar?from=2026-12-14&to=2026-12-21`
- **Odgovor `200`:**
  ```json
  {
    "items": [
      { "id": "event:12", "source": "event", "sourceId": 12, "title": "Trening",
        "start": "2026-12-16T17:00:00Z", "end": "2026-12-16T18:30:00Z", "allDay": false, "editable": true,
        "courseId": null, "color": null, "category": "sportHealth", "kind": null, "location": "Dvorana",
        "status": null, "isOverdue": null, "htmlLink": null },
      { "id": "task:42", "source": "deadline", "sourceId": 42, "title": "Seminar — normalizacija — BP",
        "start": "2026-12-18T22:59:00Z", "end": null, "allDay": false, "editable": false, "courseId": 7,
        "color": "#2563EB", "status": "inProgress", "isOverdue": false, "…": "…" },
      { "id": "slot:12:2026-12-15", "source": "lecture", "title": "Baze podataka", "kind": "lecture", "…": "…" },
      { "id": "google:abc123", "source": "google", "title": "Zubar", "htmlLink": "https://www.google.com/calendar/event?eid=…", "…": "…" }
    ],
    "sources": { "google": "ok", "googleFetchedAtUtc": "2026-12-16T08:15:00Z" }
  }
  ```
  `start`/`end` su UTC trenuci; rok bez vremena je cjelodnevna stavka (`"start": "2026-12-18"`, `allDay: true`). `sources.google`: `ok` · `notConnected` · `needsReconnect` ·
  `unavailable`; kalendar se vraća i kad Google nije dostupan (tada bez Google stavki).
  `googleFetchedAtUtc` je trenutak dohvata s Googlea (odgovori su u cacheu 5 min), `null` kad Google nije `ok`.
- **Greške `400`:** `To` nije poslije `From` ili je raspon dulji od 62 dana · `From` godina izvan
  2000–2100 · parametar nedostaje ili nije datum.

## `GET /dashboard`

Sve za početni ekran u jednom pozivu (pravila PLAN 7.2–7.4).

- **Odgovor `200`:**
  ```json
  {
    "hasSemesters": true,
    "urgent": { "items": [ { "id": 42, "title": "Seminar — normalizacija", "isUrgent": true, "…": "…" } ], "totalCount": 4 },
    "exams": [ { "taskId": 51, "title": "Kolokvij BP", "type": "colloquium", "courseName": "Baze podataka",
                 "courseColor": "#2563EB", "dueDate": "2026-12-22", "dueTime": "10:00:00", "estimatedMinutes": 90 } ],
    "today": { "completed": 1, "total": 3 },
    "week": [ { "date": "2026-12-14", "completed": 2 }, { "date": "2026-12-15", "completed": 1 }, "…" ],
    "onTime": { "completed": 7, "onTime": 6, "percent": 86 },
    "schedule": [ { "id": "slot:12:2026-12-16", "source": "lecture", "…": "…" } ],
    "latestAnnouncement": { "id": 3, "title": "Upisi u ljetni semestar", "slug": "upisi-u-ljetni-semestar", "…": "…" }
  }
  ```
  `urgent` = prvih 6 hitnih (kao `GET /tasks?urgent=true`); `exams` = najbliža 3 ispita/kolokvija;
  `schedule` = današnje stavke kalendara (predavanja, događaji i rokovi, isti oblik kao `/calendar`, bez Googlea); `latestAnnouncement` je `null` ako nema objavljenih.

## Google Calendar (`/integrations/google`)

Povezivanje je samo za čitanje (`calendar.readonly`); događaji se ne spremaju u bazu.

### `GET /integrations/google`

- **Odgovor `200`** (uvijek):
  ```json
  { "status": "connected", "googleEmail": "ana@gmail.com", "connectedAtUtc": "2026-12-01T09:00:00Z", "configured": true }
  ```
  `status`: `notConnected` · `connected` · `needsReconnect`; `configured` = ima li server Google postavke.

### `GET /integrations/google/connect`

Navigacija preglednika, ne poziv iz JavaScripta.

- **Odgovor `302`:** preusmjerenje na Googleovu stranicu za dozvolu (OAuth, `state` vezan uz korisnika, 10 min);
  server bez Google postavki preusmjerava odmah na `/app/settings?google=unavailable`.

### `GET /integrations/google/callback`

Google vraća korisnika ovamo; ne poziva se ručno.

- **Parametri (upit):** `code`, `state` ili `error` (šalje Google).
- **Odgovor `302`:** na `/app/settings?google=` `connected` · `denied` · `error` · `unavailable`.

### `DELETE /integrations/google`

- **Odgovor `204`:** dozvola se opoziva kod Googlea (ako uspije) i veza se briše; `204` i kad veze nema.
