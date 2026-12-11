import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { describeWeek, type WeekBar } from './dashboardFormat'

type WeekChartProps = {
  bars: WeekBar[]
}

// Današnji stupac je pune boje, ostali svjetliji; današnji dan ima i podebljanu oznaku (ne samo boju).
const TODAY_FILL = 'var(--primary)'
const OTHER_FILL = 'color-mix(in srgb, var(--primary) 45%, transparent)'

/** Tjedan (7.3): broj završenih zadataka po danu, pon–ned, s oblačićem po stupcu. */
export function WeekChart({ bars }: WeekChartProps) {
  // Boja ide u podatke stupca (Recharts 3; Cell je zastario).
  const data = bars.map((bar) => ({ ...bar, fill: bar.isToday ? TODAY_FILL : OTHER_FILL }))

  return (
    <figure className="flex flex-col gap-2">
      <div className="h-36" aria-hidden>
        <ResponsiveContainer width="100%" height="100%">
          {/* accessibilityLayer isključen: graf je skriven od čitača zaslona (opis je u figcaption),
              pa ne smije ni primati fokus tipkovnice (6.5). */}
          <BarChart
            data={data}
            margin={{ top: 8, right: 4, bottom: 0, left: -28 }}
            accessibilityLayer={false}
          >
            <CartesianGrid vertical={false} stroke="var(--border)" />
            <XAxis
              dataKey="label"
              tickLine={false}
              axisLine={false}
              // Svih 7 oznaka uvijek vidljivo, pa index oznake odgovara danu u podacima.
              interval={0}
              tick={({ x, y, payload, index }) => (
                <text
                  x={x}
                  y={Number(y) + 12}
                  textAnchor="middle"
                  fontSize={12}
                  fontWeight={bars[index]?.isToday ? 700 : 400}
                  fill="var(--muted-foreground)"
                >
                  {payload.value}
                </text>
              )}
            />
            <YAxis
              allowDecimals={false}
              tickLine={false}
              axisLine={false}
              fontSize={12}
              stroke="var(--muted-foreground)"
            />
            <Tooltip
              cursor={{ fill: 'var(--muted)' }}
              formatter={(value) => [value, 'Završeno']}
              labelFormatter={(_, payload) => payload?.[0]?.payload.fullDate ?? ''}
            />
            <Bar
              dataKey="completed"
              radius={[4, 4, 0, 0]}
              maxBarSize={28}
              isAnimationActive={false}
            />
          </BarChart>
        </ResponsiveContainer>
      </div>
      <figcaption className="sr-only">{describeWeek(bars)}</figcaption>
    </figure>
  )
}
