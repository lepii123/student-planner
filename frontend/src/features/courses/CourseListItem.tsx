import { ChevronRight } from 'lucide-react'
import { Link } from 'react-router'
import type { Course } from './coursesApi'

/** Kolegij u popisu unutar semestra: boja, naziv, kratica, ECTS; vodi na stranicu kolegija. */
export function CourseListItem({ course }: { course: Course }) {
  return (
    <Link
      to={`/app/courses/${course.id}`}
      className="flex items-center gap-3 rounded-lg px-3 py-2 text-sm hover:bg-muted focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none"
    >
      <span
        aria-hidden
        className="size-3 shrink-0 rounded-full"
        style={{ backgroundColor: course.color }}
      />
      <span className="font-medium">{course.name}</span>
      {course.abbreviation && (
        <span className="text-muted-foreground">({course.abbreviation})</span>
      )}
      <span className="ml-auto text-muted-foreground">{course.ects} ECTS</span>
      <ChevronRight className="size-4 text-muted-foreground" aria-hidden />
    </Link>
  )
}
