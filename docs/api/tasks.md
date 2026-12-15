# Zadaci i podzadaci

[← Zajednička pravila](README.md). Svi endpointi traže prijavu; tuđi ili nepostojeći zadatak je **`404`**.

Vrijednosti: `type` `assignment` · `exam` · `colloquium` · `seminar` · `project` · `other` ·
`priority` `low` · `medium` · `high` · `urgent` · `status` `todo` · `inProgress` · `completed` · `cancelled`.
`isOverdue` i `isUrgent` računa backend (pravila PLAN 7.2) u korisnikovoj vremenskoj zoni.

`TaskResponse` (detalj):

```json
{ "id": 42, "courseId": 7, "courseName": "Baze podataka", "courseColor": "#2563EB",
  "title": "Seminar — normalizacija", "description": "Do 3NF, primjeri iz vježbi.",
  "type": "seminar", "priority": "high", "status": "inProgress",
  "dueDate": "2026-12-17", "dueTime": "23:59:00", "estimatedMinutes": 240, "completedAtUtc": null,
  "isOverdue": false, "isUrgent": true,
  "subtasks": [ { "id": 5, "taskId": 42, "title": "Skupiti primjere", "isDone": true, "order": 1 } ],
  "createdAtUtc": "…", "updatedAtUtc": "…" }
```

Stavka popisa (`TaskListItemResponse`) ima ista polja bez `description` i `subtasks`, a umjesto njih
`subtaskCount` i `subtasksDone`.

## `GET /tasks`

Popis sa straničenjem i filtrima.

- **Parametri (upit, svi neobavezni):**

  | Parametar | Opis |
  |---|---|
  | `status`, `priority`, `type` | jedna ili više vrijednosti (`?status=todo&status=inProgress`) |
  | `courseId` | samo zadaci tog kolegija |
  | `dueFrom`, `dueTo` | raspon roka (`yyyy-MM-dd`, oba uključena) |
  | `urgent` | `true` = samo hitni; `false` ne ograničava |
  | `search` | dio naslova ili opisa (do 200 znakova, bez razlike velikih i malih slova) |
  | `page`, `pageSize` | stranica (1–1000) i veličina (1–100, zadano 20) |

- **Primjer:** `GET /api/v1/tasks?status=todo&urgent=true&page=1&pageSize=20`
- **Odgovor `200`:**
  ```json
  { "items": [ { "id": 42, "title": "Seminar — normalizacija", "status": "inProgress", "…": "…",
                 "subtaskCount": 3, "subtasksDone": 1 } ],
    "page": 1, "pageSize": 20, "totalCount": 1 }
  ```
  Poredak: rok (bez roka na kraju), zatim prioritet, pa vrijeme stvaranja.
- **Greške:** `400` nepoznata vrijednost enuma, `DueTo` prije `DueFrom`, `page`/`pageSize` izvan granica.

## `POST /tasks`

Tijelo se prvo provjerava **JSON Schemom** (`GET /schemas/create-task`), zatim pravilima DTO-a i servisa.

- **Tijelo:** `title` (obavezno, 1–200), `type`, `priority` (obavezni), `description` (do 2000), `courseId`
  (vlastiti kolegij), `dueDate` (`yyyy-MM-dd`), `dueTime` (`HH:mm`, samo uz `dueDate`), `estimatedMinutes`
  (1–10000), `subtasks` (do 50, svaki `{ "title", "isDone" }`). Nepoznato polje nije dopušteno.
  Novi zadatak je uvijek `todo`.
- **Zahtjev (valjan):**
  ```json
  { "title": "Seminar — normalizacija", "type": "seminar", "priority": "high", "courseId": 7,
    "dueDate": "2026-12-18", "dueTime": "23:59", "estimatedMinutes": 240,
    "subtasks": [ { "title": "Skupiti primjere" } ] }
  ```
- **Odgovor `201`:** `TaskResponse`, `Location: /api/v1/tasks/{id}`.
- **Zahtjev (nevaljan)** i **odgovor `400`** (greška za svako neispravno polje):
  ```json
  { "title": "", "type": "party", "priority": "high", "dueTime": "25:00",
    "estimatedMinutes": "90", "titel": "tipfeler" }
  ```
  ```json
  { "title": "One or more validation errors occurred.", "status": 400,
    "errors": { "Title": ["…"], "Type": ["…"], "DueTime": ["…"], "EstimatedMinutes": ["…"], "Titel": ["…"] } }
  ```
- **Ostale greške `400`:** `CourseId` `"Course not found."` · `DueTime` `"Due time requires a due date."`.

## `GET /schemas/create-task`

- **Ovlasti:** prijavljen.
- **Odgovor `200`:** sama JSON Schema (draft 2020-12) za tijelo `POST /tasks`.

## `GET /tasks/{id}`

- **Odgovor `200`:** `TaskResponse` s podzadacima. **Greške:** `404`.

## `PUT /tasks/{id}`

Izmjena podataka zadatka; status i podzadaci se ne mijenjaju ovdje.

- **Tijelo:** kao `POST /tasks` bez `subtasks` (bez JSON Scheme, samo DTO pravila).
- **Odgovor `200`:** `TaskResponse`. **Greške:** `400` kao `POST`, `404`.

## `PATCH /tasks/{id}/status`

- **Tijelo:** `{ "status": "completed" }` (obavezno, jedna od vrijednosti statusa).
- **Odgovor `200`:** `TaskResponse`; prelazak u `completed` postavlja `completedAtUtc`, izlazak ga briše.
- **Greške:** `400` nepoznat status · `404`.

## `DELETE /tasks/{id}`

- **Odgovor `204`** (brišu se i podzadaci). **Greške:** `404`.

## Podzadaci

`SubtaskResponse`: `{ "id": 5, "taskId": 42, "title": "Skupiti primjere", "isDone": false, "order": 1 }`.
Svaka promjena podzadatka osvježava `updatedAtUtc` zadatka.

### `POST /tasks/{taskId}/subtasks`

- **Tijelo:** `title` (obavezno, do 200), `isDone` (neobavezno, zadano `false`).
- **Zahtjev:** `{ "title": "Napisati uvod" }`
- **Odgovor `201`:** `SubtaskResponse` na kraju popisa, `Location: /api/v1/tasks/{taskId}/subtasks/{subtaskId}`.
- **Greške:** `400` uz `Title` · `404` zadatak · `409` zadatak već ima 50 podzadataka.

### `GET /tasks/{taskId}/subtasks/{subtaskId}`

- **Odgovor `200`:** `SubtaskResponse`. **Greške:** `404` zadatak ili podzadatak.

### `PUT /tasks/{taskId}/subtasks/{subtaskId}`

- **Tijelo:** `{ "title": "Napisati uvod", "isDone": true }`.
- **Odgovor `200`:** `SubtaskResponse`. **Greške:** `400` uz `Title` · `404`.

### `DELETE /tasks/{taskId}/subtasks/{subtaskId}`

- **Odgovor `204`.** **Greške:** `404`.
