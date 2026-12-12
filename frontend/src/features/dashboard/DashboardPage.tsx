import { ErrorState } from '@/components/shared/ErrorState'
import { PageLoader } from '@/components/shared/PageLoader'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { ExamCountdown } from './ExamCountdown'
import { LatestAnnouncementBanner } from './LatestAnnouncementBanner'
import { NoSemesterBanner } from './NoSemesterBanner'
import { ProductivitySection } from './ProductivitySection'
import { TodaySchedule } from './TodaySchedule'
import { UrgentTasksSection } from './UrgentTasksSection'
import { useDashboard } from './useDashboard'

/**
 * Dashboard (PLAN 6.2, 7.2–7.4, D45, D46): traka najnovije obavijesti na vrhu, hitni zadaci,
 * odbrojavanje do ispita i produktivnost lijevo, današnji raspored desno. Sve iz jednog poziva
 * GET /dashboard (D50).
 */
export function DashboardPage() {
  const user = useAuthenticatedUser()
  const dashboard = useDashboard()

  if (dashboard.isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (dashboard.isError) {
    return (
      <ErrorState message="Dashboard nije moguće učitati." onRetry={() => dashboard.refetch()} />
    )
  }

  const data = dashboard.data
  // „Danas“ za „za 3 dana“ i isticanje dana: trenutak dohvaćanja, kao na popisu zadataka (D39).
  const now = new Date(dashboard.dataUpdatedAt)

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-2xl font-semibold">Bok, {user.displayName}!</h1>
      {data.latestAnnouncement && (
        <LatestAnnouncementBanner announcement={data.latestAnnouncement} />
      )}
      {!data.hasSemesters && <NoSemesterBanner />}

      <div className="grid grid-cols-[minmax(0,1fr)_18rem] items-start gap-6">
        <div className="flex min-w-0 flex-col gap-8">
          <UrgentTasksSection
            tasks={data.urgent.items}
            totalCount={data.urgent.totalCount}
            today={now}
          />
          <ExamCountdown exams={data.exams} today={now} />
          <ProductivitySection today={data.today} week={data.week} onTime={data.onTime} now={now} />
        </div>
        <TodaySchedule items={data.schedule} now={now} />
      </div>
    </div>
  )
}
