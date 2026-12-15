# StudentPlanner API

Vlastiti REST API aplikacije. Frontend koristi isključivo njega (svi ekrani dohvaćaju i mijenjaju
podatke kroz ove endpointe). Ovdje su zajednička pravila i popis svih endpointa; svaki endpoint je
detaljno opisan u datoteci svoje grupe (metoda i putanja, ovlasti, parametri, primjer zahtjeva,
primjer odgovora, moguće greške).

Interaktivni opis istog API-ja (OpenAPI + Scalar) dostupan je dok backend radi u razvoju:
`http://localhost:5282/scalar/v1` (dokument: `/openapi/v1.json`). Primjeri zahtjeva s provjerama su u
Bruno kolekciji `api-tests/` (vidi [testing.md](../testing.md#bruno)).

## Zajednička pravila

| Tema | Pravilo |
|---|---|
| Adresa | `http://localhost:5282/api/v1/…` (prefiks `/api/v1`) |
| Format | Samo **JSON**: zahtjevi `application/json` (osim uploada slike, `multipart/form-data`), uspješni odgovori `application/json`, greške `application/problem+json` |
| Prijava | Kolačić (ASP.NET Identity) iz `POST /auth/login`. Sve osim `auth/register`, `auth/login` i `health` traži prijavu; neprijavljeni dobiva **`401`** (nikad preusmjeravanje) |
| Ovlasti | Uloge `Student`, `Urednik`, `Admin`. `/admin/announcements*` i čitanje `/admin/announcement-categories` = Urednik i Admin; izmjene kategorija i `/admin/users*` = samo Admin. Kriva uloga → **`403`** |
| Vlasništvo | Semestri, kolegiji, raspored, zadaci, događaji i ocjene pripadaju korisniku (id iz kolačića, nikad iz zahtjeva). Tuđi zapis → **`404`**, isto kao nepostojeći |
| CSRF | Svaki `POST`/`PUT`/`PATCH`/`DELETE` mora imati zaglavlje `X-Requested-With: XMLHttpRequest`, inače **`400`** |
| Datumi | Trenuci su UTC (`2026-12-15T08:30:00Z`); rokovi i raspored su lokalni datum `2026-12-15` i vrijeme `14:00:00` |
| Enumi | Tekst u camelCaseu (`"inProgress"`, `"sportHealth"`), ne brojevi |
| Straničenje | `?page=1&pageSize=20` (`pageSize` najviše 100); odgovor `{ "items": [...], "page": 1, "pageSize": 20, "totalCount": 57 }` |
| `PUT`/`PATCH` | `PUT` je puna izmjena resursa; `PATCH` samo za uske akcije (status zadatka, uloga, aktivnost) |
| `204` | Odgovor bez tijela (brisanje, odjava, promjena lozinke) |
| JSON Schema | `POST /tasks` se provjerava i JSON Schemom (`GET /schemas/create-task`), vidi [tasks.md](tasks.md) |

### Greške (ProblemDetails, RFC 9457)

Sve greške imaju isti oblik. `title` je standardni engleski naziv statusa; hrvatsku poruku
korisniku bira frontend prema statusu i ključevima u `errors`.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "Email": ["The Email field is required."] },
  "traceId": "00-…"
}
```

Greška bez polja ima `detail` umjesto `errors`, npr. zahtjev bez CSRF zaglavlja:

```json
{ "type": "…", "title": "Bad Request", "status": 400,
  "detail": "Missing header X-Requested-With: XMLHttpRequest.", "traceId": "00-…" }
```

| Status | Značenje u ovom API-ju |
|---|---|
| `200` | Uspjeh s tijelom |
| `201` | Stvoreno; zaglavlje `Location` pokazuje na novi zapis |
| `204` | Uspjeh bez tijela |
| `400` | Neispravan zahtjev: `errors` po poljima (validacija) ili nedostaje `X-Requested-With` |
| `401` | Nije prijavljen (ili pogrešna prijava kod `POST /auth/login`) |
| `403` | Prijavljen, ali uloga nije dovoljna; Urednik mijenja tuđu obavijest |
| `404` | Ne postoji ili nije tvoje |
| `409` | Konflikt sa stanjem (npr. e-mail zauzet, nedopušten prijelaz statusa, kategorija s obavijestima) |
| `415` | Krivi `Content-Type` tijela (npr. upload slike bez `multipart/form-data`) |
| `429` | Previše pokušaja (rate limit ili zaključan račun); zaglavlje `Retry-After` u sekundama |
| `500` | Neočekivana greška, bez stack tracea; u okruženju Development (i za demo, D62) `detail` sadrži poruku iznimke, u produkciji ni nju |
| `503` | Samo `GET /health`: baza nedostupna |

U opisima endpointa niže `400 (CSRF)`, `401` i `500` vrijede uvijek gdje imaju smisla i ne
ponavljaju se kod svakog endpointa; navedene su samo greške specifične za endpoint.

## Popis endpointa

| Grupa | Endpointi | Opis |
|---|---|---|
| Prijava i profil | `POST /auth/register` · `POST /auth/login` · `POST /auth/logout` · `GET/PUT /auth/me` · `PUT /auth/me/password` | [auth.md](auth.md) |
| Semestri, kolegiji, raspored, ocjene | `/semesters` · `/courses` · `/courses/{id}/schedule` · `/courses/{id}/grade` · `/grades/summary` | [semesters-courses.md](semesters-courses.md) |
| Zadaci i podzadaci | `/tasks` · `/tasks/{id}/status` · `/tasks/{id}/subtasks` · `/schemas/create-task` | [tasks.md](tasks.md) |
| Događaji, kalendar, dashboard, Google | `/events` · `/calendar` · `/dashboard` · `/integrations/google` | [calendar.md](calendar.md) |
| Obavijesti i CMS | `/announcements` · `/announcement-categories` · `/admin/announcements` · `/admin/announcement-categories` | [announcements.md](announcements.md) |
| Korisnici (Admin) | `/admin/users` · `/admin/users/{id}/role` · `/admin/users/{id}/active` | [admin-users.md](admin-users.md) |
| Sustav | `GET /health` | niže |

### `GET /health`

- **Ovlasti:** javno.
- **Odgovor `200`:** `{ "status": "ok", "database": "ok" }`
- **Greške:** `503` ProblemDetails kad baza nije dostupna (bez poruke drivera).
