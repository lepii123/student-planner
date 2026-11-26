export type Step = {
  title: string
  description: string
}

/** Jedan korak u "Kako radi": redni broj, naslov i opis. */
export function StepCard({ number, title, description }: Step & { number: number }) {
  return (
    <li className="flex flex-col gap-3">
      <span
        aria-hidden
        className="flex size-10 items-center justify-center rounded-full bg-primary text-base font-semibold text-primary-foreground"
      >
        {number}
      </span>
      <h3 className="text-base font-semibold">{title}</h3>
      <p className="text-sm text-muted-foreground">{description}</p>
    </li>
  )
}
