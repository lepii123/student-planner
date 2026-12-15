# Prijava i profil (`/auth`)

[← Zajednička pravila](README.md). Odgovor prijave, registracije i profila je `MeResponse`:

```json
{ "id": "3f2a…", "email": "ana@primjer.hr", "displayName": "Ana", "role": "Student", "timeZoneId": "Europe/Zagreb" }
```

## `POST /auth/register`

- **Ovlasti:** javno. Rate limit 10 zahtjeva u minuti po IP adresi (zajednički s prijavom i promjenom lozinke).
- **Tijelo:** `email` (obavezno, valjan e-mail do 256 znakova, samo engleska slova, brojke i `. _ - + @`),
  `password` (obavezno, najmanje 8 znakova, barem jedno slovo i jedna brojka), `displayName` (obavezno, do 100).
- **Zahtjev:**
  ```json
  { "email": "ana@primjer.hr", "password": "lozinka123", "displayName": "Ana" }
  ```
- **Odgovor `201`:** `MeResponse` (uloga uvijek `Student`, zona `Europe/Zagreb`). Registracija ne prijavljuje
  korisnika: frontend nakon nje poziva `POST /auth/login`.
- **Greške:** `400` uz `Email`, `Password` ili `DisplayName` · `409` e-mail je već registriran · `429` previše pokušaja.

## `POST /auth/login`

- **Ovlasti:** javno, isti rate limit.
- **Tijelo:** `email`, `password` (oba obavezna).
- **Zahtjev:**
  ```json
  { "email": "ana@primjer.hr", "password": "lozinka123" }
  ```
- **Odgovor `200`:** `MeResponse` i kolačić sesije.
- **Greške:** `400` prazna polja · `401` `"Invalid email or password."` (ista poruka za nepostojeći račun,
  krivu lozinku i deaktiviran račun) · `429` račun zaključan 5 min nakon 5 krivih lozinki ili rate limit
  (zaglavlje `Retry-After`).

## `POST /auth/logout`

- **Ovlasti:** prijavljen.
- **Zahtjev:** bez tijela.
- **Odgovor `204`:** kolačić je obrisan.

## `GET /auth/me`

- **Ovlasti:** prijavljen.
- **Odgovor `200`:** `MeResponse` trenutnog korisnika.
- **Greške:** `401` nije prijavljen ili račun više ne postoji.

## `PUT /auth/me`

Promjena imena i vremenske zone.

- **Ovlasti:** prijavljen.
- **Tijelo:** `displayName` (obavezno, do 100, razmaci na rubovima se miču), `timeZoneId` (obavezno, IANA id
  koji server poznaje, npr. `Europe/Zagreb`, `UTC`).
- **Zahtjev:**
  ```json
  { "displayName": "Ana Horvat", "timeZoneId": "Europe/London" }
  ```
- **Odgovor `200`:** ažurirani `MeResponse`.
- **Greške:** `400` uz `DisplayName` ili `TimeZoneId` (npr. Windows id `Central Europe Standard Time`) ·
  `409` račun je istodobno promijenjen drugim zahtjevom.

## `PUT /auth/me/password`

Promjena lozinke. Nakon uspjeha korisnik je odjavljen na svim uređajima, i u trenutnoj sesiji.

- **Ovlasti:** prijavljen, isti rate limit kao prijava.
- **Tijelo:** `currentPassword` (obavezno), `newPassword` (obavezno, pravila kao kod registracije, različita od trenutne).
- **Zahtjev:**
  ```json
  { "currentPassword": "lozinka123", "newPassword": "novalozinka7" }
  ```
- **Odgovor `204`:** bez tijela; kolačić je obrisan, ostale sesije prestaju vrijediti unutar minute.
- **Greške:** `400` uz `CurrentPassword` (kriva trenutna lozinka) ili `NewPassword` (pravila, ista kao
  trenutna) · `409` račun je istodobno promijenjen · `429` previše pokušaja.
  ```json
  { "title": "One or more validation errors occurred.", "status": 400,
    "errors": { "CurrentPassword": ["Current password is incorrect."] } }
  ```
