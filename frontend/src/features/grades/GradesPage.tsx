import { GraduationCap } from 'lucide-react'
import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router'
import { EmptyState } from '@/components/shared/EmptyState'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { SelectField } from '@/components/shared/SelectField'
import { useSemesters } from '@/features/semesters/useSemesters'
import { cn } from '@/lib/utils'
import { resolveGradeScope } from './gradeSemester'
import { GradeSummaryTiles } from './GradeSummaryTiles'
import { GradeTable } from './GradeTable'
import { useGradeMutation } from './useGradeMutation'
import { useGradeSummary } from './useGrades'

/**
 * Ocjene (PLAN 6.4, 7.7, D47): prosjek, ECTS i kolegiji odabranog semestra ili ukupno. Odabir je
 * u adresi (?semester=3 ili ?semester=all), zadano trenutni semestar; ocjena se mijenja u retku.
 */
export function GradesPage() {
  const navigate = useNavigate()
  const [params, setParams] = useSearchParams()
  const semesters = useSemesters()
  const scope = semesters.data ? resolveGradeScope(params.get('semester'), semesters.data) : null
  const summary = useGradeSummary(scope === 'all' ? null : scope, scope !== null)
  const setGrade = useGradeMutation()
  const [error, setError] = useState<string>()

  if (semesters.isError || summary.isError) {
    const retry = () => (semesters.isError ? semesters.refetch() : summary.refetch())
    return <ErrorState message="Ocjene nije moguće učitati." onRetry={retry} />
  }
  if (!semesters.data || !summary.data || scope === null) {
    return <PageLoader fullScreen={false} />
  }

  if (semesters.data.length === 0) {
    return (
      <div className="flex flex-col gap-6">
        <h1 className="text-2xl font-semibold">Ocjene</h1>
        <EmptyState
          icon={GraduationCap}
          title="Još nemaš kolegija"
          description="Ocjene se upisuju kolegijima. Dodaj semestar i kolegije, pa se vrati ovamo."
          action={{ label: 'Semestri i kolegiji', onClick: () => navigate('/app/semesters') }}
        />
      </div>
    )
  }

  const loadingScope = summary.isPlaceholderData

  const changeGrade = (courseId: number, grade: number | null) => {
    setError(undefined)
    setGrade.mutate(
      { courseId, finalGrade: grade },
      { onError: () => setError('Ocjena nije spremljena. Pokušaj ponovno.') },
    )
  }

  return (
    <div className="flex flex-col gap-6">
      <div className="flex items-end justify-between gap-6">
        <h1 className="text-2xl font-semibold">Ocjene</h1>
        <div className="w-72">
          <SelectField
            id="grades-semester"
            label="Prikaz"
            value={String(scope)}
            onChange={(value) => setParams({ semester: value })}
            options={[
              { value: 'all', label: 'Ukupno (svi semestri)' },
              ...semesters.data.map((semester) => ({
                value: String(semester.id),
                label: semester.name,
              })),
            ]}
          />
        </div>
      </div>

      {error && <FormAlert variant="error">{error}</FormAlert>}
      {/* Dok stiže pregled novog odabira, prethodni ostaje (keepPreviousData), ali zatamnjen. */}
      <div
        className={cn('flex flex-col gap-6 transition-opacity', loadingScope && 'opacity-60')}
        aria-busy={loadingScope}
      >
        <GradeSummaryTiles summary={summary.data} />

        {summary.data.courses.length === 0 ? (
          <p className="rounded-xl bg-card px-6 py-5 text-muted-foreground shadow-sm">
            {scope === 'all'
              ? 'Još nemaš kolegija ni u jednom semestru. '
              : 'U ovom semestru još nema kolegija. '}
            <Link to="/app/semesters" className="font-medium text-primary hover:underline">
              Dodaj kolegije u Semestrima
            </Link>
          </p>
        ) : (
          <GradeTable
            courses={summary.data.courses}
            showSemester={scope === 'all'}
            busyCourseId={setGrade.isPending ? setGrade.variables.courseId : undefined}
            onGradeChange={changeGrade}
          />
        )}
      </div>
    </div>
  )
}
