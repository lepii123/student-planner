import type { Dashboard } from './dashboardApi'
import { DashboardSection } from './DashboardSection'
import { toWeekBars } from './dashboardFormat'
import { MetricCard } from './MetricCard'
import { OnTimeStat } from './OnTimeStat'
import { TodayProgressChart } from './TodayProgressChart'
import { WeekChart } from './WeekChart'

type ProductivitySectionProps = Pick<Dashboard, 'today' | 'week' | 'onTime'> & {
  /** Za isticanje današnjeg stupca (trenutak dohvaćanja). */
  now: Date
}

/** „Tvoja produktivnost“ (6.2, 7.3): napredak danas, tjedan i predano na vrijeme. */
export function ProductivitySection({ today, week, onTime, now }: ProductivitySectionProps) {
  return (
    <DashboardSection title="Tvoja produktivnost">
      <div className="grid grid-cols-[1fr_1.6fr_1fr] gap-4">
        <MetricCard title="Napredak danas">
          <TodayProgressChart completed={today.completed} total={today.total} />
        </MetricCard>
        <MetricCard title="Ovaj tjedan">
          <WeekChart bars={toWeekBars(week, now)} />
        </MetricCard>
        <MetricCard title="Predano na vrijeme">
          <OnTimeStat {...onTime} />
        </MetricCard>
      </div>
    </DashboardSection>
  )
}
