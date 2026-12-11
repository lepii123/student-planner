// Screenshot se dodaje ručno (src/assets/dashboard.png). glob ne pada kad datoteke nema, nego vrati
// prazan objekt, pa se sekcija tada jednostavno ne prikaže (D46).
const screenshots = import.meta.glob<string>('/src/assets/dashboard.png', {
  eager: true,
  query: '?url',
  import: 'default',
})
const screenshotUrl = Object.values(screenshots)[0]

/** Screenshot dashboarda na početnoj stranici (PLAN 6.3, točka 4). */
export function DashboardPreviewSection() {
  if (!screenshotUrl) {
    return null
  }

  return (
    <section className="mx-auto max-w-6xl px-8 pt-16">
      <h2 className="text-center text-3xl font-bold tracking-tight">Sve važno na jednom mjestu</h2>
      <p className="mx-auto mt-3 max-w-2xl text-center text-muted-foreground">
        Hitni zadaci, odbrojavanje do ispita, današnji raspored i tvoja produktivnost čim se
        prijaviš.
      </p>
      <img
        src={screenshotUrl}
        alt="Dashboard: hitni zadaci, odbrojavanje do ispita, grafovi produktivnosti i današnji raspored"
        // Stvarne dimenzije screenshota: preglednik unaprijed rezervira mjesto, pa stranica ne poskoči.
        width={1919}
        height={923}
        className="mt-10 h-auto w-full rounded-2xl border shadow-lg"
        loading="lazy"
      />
    </section>
  )
}
