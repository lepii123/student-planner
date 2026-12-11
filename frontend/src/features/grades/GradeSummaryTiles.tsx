import type { GradeSummary } from './gradesApi'
import { formatAverage } from './gradeFormat'
import { GradeTile } from './GradeTile'

/** Tri brojke iznad tablice (7.7): prosjek, ECTS ostvaren / upisan i broj položenih kolegija. */
export function GradeSummaryTiles({ summary }: { summary: GradeSummary }) {
  const scope = summary.semesterId === null ? 'svi semestri' : 'ovaj semestar'

  return (
    <div className="grid grid-cols-3 gap-4">
      <GradeTile
        label="Težinski prosjek"
        value={formatAverage(summary.average)}
        hint={summary.average === null ? 'Još nema položenih kolegija' : `po ECTS-u, ${scope}`}
      />
      <GradeTile
        label="ECTS ostvaren / upisan"
        value={`${summary.earnedEcts} / ${summary.enrolledEcts}`}
        hint="ostvaren = položeni kolegiji"
      />
      <GradeTile
        label="Položeni kolegiji"
        value={`${summary.passedCount} / ${summary.courses.length}`}
        hint="ocjena 2–5"
      />
    </div>
  )
}
