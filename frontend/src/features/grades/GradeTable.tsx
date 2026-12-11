import type { GradeCourse } from './gradesApi'
import { GradeRow } from './GradeRow'

type GradeTableProps = {
  courses: GradeCourse[]
  showSemester: boolean
  /** Kolegij čija se ocjena upravo sprema (izbornik je tada onemogućen). */
  busyCourseId: number | undefined
  onGradeChange: (courseId: number, grade: number | null) => void
}

/** Tablica kolegija s ocjenama (7.7); ocjena se mijenja izravno u retku. */
export function GradeTable({
  courses,
  showSemester,
  busyCourseId,
  onGradeChange,
}: GradeTableProps) {
  return (
    <div className="rounded-xl bg-card px-6 py-4 shadow-sm">
      <table className="w-full text-sm">
        <caption className="sr-only">Kolegiji i konačne ocjene</caption>
        <thead>
          <tr className="text-left text-muted-foreground">
            <th scope="col" className="pb-2 font-medium">
              Kolegij
            </th>
            {showSemester && (
              <th scope="col" className="pb-2 font-medium">
                Semestar
              </th>
            )}
            <th scope="col" className="pb-2 font-medium">
              ECTS
            </th>
            <th scope="col" className="pb-2 font-medium">
              Ocjena
            </th>
            <th scope="col" className="pb-2 font-medium">
              Stanje
            </th>
          </tr>
        </thead>
        <tbody>
          {courses.map((course) => (
            <GradeRow
              key={course.courseId}
              course={course}
              showSemester={showSemester}
              busy={busyCourseId === course.courseId}
              onGradeChange={(grade) => onGradeChange(course.courseId, grade)}
            />
          ))}
        </tbody>
      </table>
    </div>
  )
}
