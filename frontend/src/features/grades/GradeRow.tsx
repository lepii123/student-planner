import { Link } from 'react-router'
import { cn } from '@/lib/utils'
import type { GradeCourse } from './gradesApi'
import { gradeStatus } from './gradeFormat'
import { GradeSelect } from './GradeSelect'

type GradeRowProps = {
  course: GradeCourse
  /** U prikazu „Ukupno“ red ima i stupac semestra. */
  showSemester: boolean
  busy: boolean
  onGradeChange: (grade: number | null) => void
}

/** Red tablice ocjena: kolegij (link), semestar, ECTS, ocjena (izbornik) i stanje tekstom (6.5). */
export function GradeRow({ course, showSemester, busy, onGradeChange }: GradeRowProps) {
  return (
    <tr className="border-t">
      <th scope="row" className="py-2.5 pr-4 text-left font-normal">
        <span className="flex items-center gap-2">
          <span
            className="size-2.5 shrink-0 rounded-full"
            style={{ backgroundColor: course.color }}
            aria-hidden
          />
          <Link to={`/app/courses/${course.courseId}`} className="font-medium hover:underline">
            {course.name}
          </Link>
        </span>
      </th>
      {showSemester && <td className="py-2.5 pr-4 text-muted-foreground">{course.semesterName}</td>}
      <td className="py-2.5 pr-4 tabular-nums">{course.ects}</td>
      <td className="py-2.5 pr-4">
        <GradeSelect
          grade={course.finalGrade}
          courseName={course.name}
          onChange={onGradeChange}
          disabled={busy}
        />
      </td>
      <td
        className={cn(
          'py-2.5',
          course.finalGrade === null && 'text-muted-foreground',
          course.finalGrade !== null && !course.passed && 'font-medium text-destructive',
        )}
      >
        {gradeStatus(course.finalGrade, course.passed)}
      </td>
    </tr>
  )
}
