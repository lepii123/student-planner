# Obavijesti i CMS

[← Zajednička pravila](README.md). Čitanje je za sve prijavljene i vidi **samo objavljene** obavijesti.
CMS (`/admin/…`) je za Urednika i Admina: Urednik piše nove i mijenja **samo svoje** obavijesti
(tuđa → **`403`**), Admin mijenja sve; kategorije mijenja samo Admin. Student na `/admin/…` dobiva **`403`**.

Sadržaj obavijesti je običan tekst (bez HTML-a), s očuvanim prelascima redova. Slug nastaje iz
naslova pri stvaranju i ne mijenja se.

## Čitanje

### `GET /announcements`

- **Ovlasti:** prijavljen.
- **Parametri (upit, neobavezni):** `category` (slug kategorije; nepostojeća daje praznu stranicu),
  `search` (do 100 znakova; u naslovu, sažetku ili sadržaju, bez razlike velikih/malih slova i
  dijakritika), `page` (1–1000), `pageSize` (1–100, zadano 20).
- **Primjer:** `GET /api/v1/announcements?category=rokovi-i-upisi&search=upis&page=1&pageSize=10`
- **Odgovor `200`** (najnovije prve):
  ```json
  { "items": [ { "id": 3, "title": "Upisi u ljetni semestar", "slug": "upisi-u-ljetni-semestar",
                 "summary": "Upisi traju do 20. veljače.", "categoryName": "Rokovi i upisi",
                 "categorySlug": "rokovi-i-upisi", "authorName": "Urednik Demo",
                 "publishedAtUtc": "2026-12-10T09:00:00Z" } ],
    "page": 1, "pageSize": 10, "totalCount": 1 }
  ```
  Pretraga bez rezultata vraća `200` s `"items": []` i `"totalCount": 0`.
- **Greške:** `400` `search` dulji od 100, `page`/`pageSize` izvan granica.

### `GET /announcements/{slug}`

- **Odgovor `200`:** stavka popisa uz `content` i `imageUrl` (npr. `"/uploads/9c1e….png"` ili `null`).
- **Greške:** `404` ne postoji, **skica ili povučena** (neobjavljena se ne može dohvatiti).

### `GET /announcement-categories`

- **Odgovor `200`:** `[ { "id": 1, "name": "Obavijesti", "slug": "obavijesti" }, … ]` po nazivu.

## CMS obavijesti (Urednik, Admin)

`AdminAnnouncementResponse`:

```json
{ "id": 3, "title": "Upisi u ljetni semestar", "slug": "upisi-u-ljetni-semestar",
  "summary": "Upisi traju do 20. veljače.", "content": "Upisi se rade u Studomatu…\n\nRok je…",
  "imageUrl": null, "categoryId": 3, "categoryName": "Rokovi i upisi",
  "authorId": "5d1c…", "authorName": "Urednik Demo", "status": "published",
  "publishedAtUtc": "2026-12-10T09:00:00Z", "createdAtUtc": "…", "updatedAtUtc": "…" }
```

`status`: `draft` · `published` · `withdrawn`. Dopušteni prijelazi: skica → objavljena, objavljena →
povučena, povučena → objavljena.

### `GET /admin/announcements`

- **Parametri (upit, neobavezni):** `status`, `category` (slug), `search`, `page`, `pageSize` (kao kod čitanja).
- **Odgovor `200`:** stranica stavki (`id`, `title`, `slug`, `categoryName`, `authorId`, `authorName`,
  `status`, `publishedAtUtc`, `updatedAtUtc`) u svim statusima, zadnje mijenjane prve.
- **Greške:** `400` nepoznat `status`, granice kao kod čitanja · `403` Student.

### `GET /admin/announcements/{id}`

- **Odgovor `200`:** `AdminAnnouncementResponse` (i tuđe obavijesti, samo za čitanje). **Greške:** `403` Student · `404`.

### `POST /admin/announcements`

Nova obavijest se uvijek sprema kao skica; autor je prijavljeni korisnik.

- **Tijelo:** `title` (obavezno, 3–200, barem jedno slovo ili brojka), `summary` (obavezno, do 300),
  `content` (obavezno, do 10 000), `categoryId` (obavezno, postojeća kategorija).
- **Zahtjev:**
  ```json
  { "title": "Upisi u ljetni semestar", "summary": "Upisi traju do 20. veljače.",
    "content": "Upisi se rade u Studomatu…", "categoryId": 3 }
  ```
- **Odgovor `201`:** `AdminAnnouncementResponse` sa `"status": "draft"`, `Location: /api/v1/admin/announcements/{id}`.
- **Greške:** `400` uz `Title`, `Summary`, `Content` ili `CategoryId` (`"Category does not exist."`) ·
  `403` Student · `409` istodobni zahtjev zauzeo isti slug.

### `PUT /admin/announcements/{id}`

- **Tijelo i pravila:** kao `POST`; status se ne mijenja ovdje.
- **Odgovor `200`:** `AdminAnnouncementResponse`.
- **Greške:** `400` kao `POST` · `403` Student ili Urednik na tuđoj obavijesti · `404`.

### `DELETE /admin/announcements/{id}`

- **Odgovor `204`** (briše se i slika). **Greške:** `403` kao `PUT` · `404`.

### `POST /admin/announcements/{id}/publish`

- **Zahtjev:** bez tijela.
- **Odgovor `200`:** `AdminAnnouncementResponse` sa `"status": "published"` i novim `publishedAtUtc`.
- **Greške:** `403` kao `PUT` · `404` · `409` već je objavljena.

### `POST /admin/announcements/{id}/withdraw`

- **Odgovor `200`:** `AdminAnnouncementResponse` sa `"status": "withdrawn"` (studenti je više ne vide).
- **Greške:** `403` kao `PUT` · `404` · `409` skica ili već povučena.

### `POST /admin/announcements/{id}/image`

- **Tijelo:** `multipart/form-data`, polje `Image`: JPEG, PNG ili WebP do 2 MB. Vrsta se provjerava po
  stvarnim prvim bajtovima datoteke, ne po nastavku; SVG nije dopušten. Nova slika zamjenjuje staru.
- **Zahtjev (cURL):**
  ```
  curl -X POST http://localhost:5282/api/v1/admin/announcements/3/image \
    -H "X-Requested-With: XMLHttpRequest" -b kolacic.txt -F "Image=@slika.png"
  ```
- **Odgovor `200`:** `AdminAnnouncementResponse` s `imageUrl` (`/uploads/{guid}.png`, samo za prijavljene).
- **Greške:** `400` uz `Image` (`"Image must be a JPEG, PNG or WebP file."`, `"Image must be at most 2 MB."`,
  prazna datoteka ili polje nedostaje) · `403` kao `PUT` · `404` · `415` tijelo nije `multipart/form-data`.

### `DELETE /admin/announcements/{id}/image`

- **Odgovor `204`** (i kad slike nema). **Greške:** `403` kao `PUT` · `404`.

## CMS kategorije

`AdminCategoryResponse`: `{ "id": 3, "name": "Rokovi i upisi", "slug": "rokovi-i-upisi", "announcementCount": 4 }`.
Naziv: 2–50 znakova, barem jedno slovo ili brojka, jedinstven bez obzira na velika/mala slova i dijakritike.

### `GET /admin/announcement-categories` · `GET /admin/announcement-categories/{id}`

- **Ovlasti:** Urednik, Admin.
- **Odgovor `200`:** niz `AdminCategoryResponse` po nazivu, odnosno jedna kategorija. **Greške:** `403` Student · `404`.

### `POST /admin/announcement-categories`

- **Ovlasti:** samo Admin.
- **Zahtjev:** `{ "name": "Studentski život" }`
- **Odgovor `201`:** `AdminCategoryResponse`, `Location: /api/v1/admin/announcement-categories/{id}`.
- **Greške:** `400` uz `Name` (prekratak, bez slova/brojki, `"A category with this name already exists."`) ·
  `403` Student i Urednik.

### `PUT /admin/announcement-categories/{id}`

- **Ovlasti:** samo Admin. **Tijelo:** kao `POST` (slug se ne mijenja).
- **Odgovor `200`:** `AdminCategoryResponse`. **Greške:** `400` kao `POST` · `403` · `404`.

### `DELETE /admin/announcement-categories/{id}`

- **Ovlasti:** samo Admin.
- **Odgovor `204`.**
- **Greške:** `403` · `404` · `409` `"Category has announcements and cannot be deleted."`.
