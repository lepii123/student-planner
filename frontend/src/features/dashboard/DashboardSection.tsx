import { useId, type ReactNode } from 'react'

type DashboardSectionProps = {
  title: string
  /** Desno od naslova, npr. „Prikaži sve (N)“. */
  action?: ReactNode
  children: ReactNode
}

/** Naslov odjeljka dashboarda i sadržaj ispod njega (6.2). */
export function DashboardSection({ title, action, children }: DashboardSectionProps) {
  // Odjeljak dobiva ime od svog naslova (aria-labelledby), a ne ponovljenim tekstom.
  const titleId = useId()

  return (
    <section className="flex flex-col gap-3" aria-labelledby={titleId}>
      <div className="flex items-center justify-between gap-4">
        <h2 id={titleId} className="text-lg font-semibold">
          {title}
        </h2>
        {action}
      </div>
      {children}
    </section>
  )
}
