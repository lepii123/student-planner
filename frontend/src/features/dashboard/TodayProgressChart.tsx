import { Pie, PieChart } from 'recharts'
import { describeToday } from './dashboardFormat'

type TodayProgressChartProps = {
  completed: number
  total: number
}

const SIZE = 132

/**
 * Napredak danas (7.3) kao prsten: gotovi dio u primarnoj boji, ostatak na svijetloj podlozi,
 * broj „1/3“ u sredini i rečenica ispod. Bez rokova danas nema prstena, nego poruka.
 */
export function TodayProgressChart({ completed, total }: TodayProgressChartProps) {
  if (total === 0) {
    return (
      <p className="py-10 text-center text-muted-foreground">
        Danas nemaš rokova <span aria-hidden>🎉</span>
      </p>
    )
  }

  const data = [
    // Boja ide u podatke dijela prstena (Recharts 3; Cell je zastario).
    { name: 'Gotovo', value: completed, fill: 'var(--primary)' },
    { name: 'Preostalo', value: total - completed, fill: 'var(--muted)' },
  ]

  return (
    <div className="flex flex-col items-center gap-2">
      {/* Graf je samo slika; isti podatak čitač zaslona dobije iz rečenice ispod (6.5). */}
      <div className="relative" aria-hidden>
        {/* Bez accessibilityLayer: skriven graf ne smije primati fokus tipkovnice (6.5). */}
        <PieChart width={SIZE} height={SIZE} accessibilityLayer={false}>
          <Pie
            data={data}
            dataKey="value"
            innerRadius={46}
            outerRadius={62}
            startAngle={90}
            endAngle={-270}
            stroke="none"
            isAnimationActive={false}
          />
        </PieChart>
        <span className="absolute inset-0 flex items-center justify-center text-2xl font-bold">
          {completed}/{total}
        </span>
      </div>
      <p className="text-center text-sm text-muted-foreground">{describeToday(completed, total)}</p>
    </div>
  )
}
