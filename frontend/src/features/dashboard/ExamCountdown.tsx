import { GraduationCap } from 'lucide-react'
import { Link } from 'react-router'
import { Card, CardContent } from '@/components/ui/card'
import { dueCountdown, formatDue } from '@/features/tasks/taskDue'
import { TYPE_LABELS } from '@/features/tasks/taskLabels'
import type { ExamCountdown as Exam } from './dashboardApi'
import { DashboardSection } from './DashboardSection'
import { studyEstimate } from './dashboardFormat'
import { BACK_TO_DASHBOARD } from './dashboardLinks'

type ExamCountdownProps = {
  exams: Exam[]
  today: Date
}

/**
 * „Do ispita“ (7.4): najbliža 3 otvorena ispita ili kolokvija, „Kolokvij — Baze podataka · za 6
 * dana“, uz procjenu učenja ako postoji. Ispit danas ostaje „danas“ i kad mu je vrijeme prošlo (D45).
 */
export function ExamCountdown({ exams, today }: ExamCountdownProps) {
  return (
    <DashboardSection title="Do ispita">
      {exams.length === 0 ? (
        <p className="rounded-xl bg-card px-6 py-5 text-muted-foreground shadow-sm">
          Nema nadolazećih ispita ni kolokvija. Dodaj ih kao zadatke vrste „Ispit“ ili „Kolokvij“.
        </p>
      ) : (
        <ul className="grid grid-cols-3 gap-4">
          {exams.map((exam) => (
            <li key={exam.taskId}>
              <Card className="h-full shadow-sm ring-0">
                <CardContent className="flex h-full flex-col gap-1.5">
                  <span className="flex items-center gap-2 text-sm text-muted-foreground">
                    <GraduationCap className="size-4 shrink-0" aria-hidden />
                    {TYPE_LABELS[exam.type]}
                    {exam.courseName && ` — ${exam.courseName}`}
                  </span>
                  <Link
                    to={`/app/tasks/${exam.taskId}`}
                    state={BACK_TO_DASHBOARD}
                    className="font-semibold break-words hover:underline"
                  >
                    {exam.title}
                  </Link>
                  <p className="text-2xl font-bold text-primary">
                    {/* Ispit se na dashboardu prikazuje i kad je danas prošao (D45), pa ne „kasni“. */}
                    {dueCountdown(exam.dueDate, false, today)}
                  </p>
                  <p className="mt-auto text-sm text-muted-foreground">
                    {formatDue(exam.dueDate, exam.dueTime)}
                    {exam.estimatedMinutes !== null && ` · ${studyEstimate(exam.estimatedMinutes)}`}
                  </p>
                </CardContent>
              </Card>
            </li>
          ))}
        </ul>
      )}
    </DashboardSection>
  )
}
