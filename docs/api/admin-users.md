# Korisnici (Admin)

[← Zajednička pravila](README.md). Svi endpointi su **samo za Admina**: neprijavljeni `401`, Student i
Urednik `403`. Korisnici se ne brišu, nego deaktiviraju.

`AdminUserResponse`:

```json
{ "id": "5d1c…", "email": "ivan.novak@primjer.hr", "displayName": "Ivan Novak", "role": "Student",
  "isActive": true, "createdAtUtc": "2026-10-02T12:00:00Z" }
```

## `GET /admin/users`

- **Parametri (upit, neobavezni):** `search` (dio e-maila ili imena, bez razlike velikih i malih slova),
  `page` (1–1000), `pageSize` (1–100, zadano 20).
- **Primjer:** `GET /api/v1/admin/users?search=novak&page=1`
- **Odgovor `200`:** `{ "items": [ AdminUserResponse, … ], "page": 1, "pageSize": 20, "totalCount": 1 }`,
  poredak po imenu pa e-mailu.
- **Greške:** `400` parametri izvan granica · `403`.

## `PATCH /admin/users/{id}/role`

Mijenja ulogu (zamjenjuje staru). Korisnik se mora ponovno prijaviti: njegove sesije prestaju
vrijediti unutar minute.

- **Parametri:** `id` (id korisnika, putanja).
- **Tijelo:** `role` (obavezno, točno `Student`, `Urednik` ili `Admin`).
- **Zahtjev:** `{ "role": "Urednik" }`
- **Odgovor `200`:** ažurirani `AdminUserResponse` (ista uloga kao dosad → `200` bez promjene, i za Admina na sebi).
- **Greške:** `400` uz `Role` (`"Role must be Student, Urednik or Admin."`) · `403` · `404` korisnik ne postoji ·
  `409` `"You cannot change your own role."` ili `"There must always be at least one active admin."`.
  ```json
  { "title": "Conflict", "status": 409, "detail": "You cannot change your own role." }
  ```

## `PATCH /admin/users/{id}/active`

Deaktivacija ili ponovna aktivacija. Deaktiviran korisnik se ne može prijaviti, a postojeće sesije
prestaju vrijediti unutar minute.

- **Tijelo:** `isActive` (obavezno, `true`/`false`).
- **Zahtjev:** `{ "isActive": false }`
- **Odgovor `200`:** ažurirani `AdminUserResponse` (ista vrijednost kao dosad → `200` bez promjene).
- **Greške:** `400` polje nedostaje · `403` · `404` · `409` `"You cannot deactivate yourself."` ili
  `"There must always be at least one active admin."`.
