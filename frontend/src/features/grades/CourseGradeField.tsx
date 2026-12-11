import { useState } from 'react'
import type { Course } from '@/features/courses/coursesApi'
import { GradeSelect } from './GradeSelect'
import { useGradeMutation } from './useGradeMutation'

/** Konačna ocjena na stranici kolegija (6.4: kolegij prikazuje i ocjenu), isti izbornik kao u Ocjenama. */
export function CourseGradeField({ course }: { course: Course }) {
  const setGrade = useGradeMutation()
  const [error, setError] = useState<string>()

  return (
    <div className="flex items-center gap-2 text-sm">
      <span className="text-muted-foreground">Konačna ocjena:</span>
      <GradeSelect
        grade={course.finalGrade}
        courseName={course.name}
        disabled={setGrade.isPending}
        onChange={(grade) => {
          setError(undefined)
          setGrade.mutate(
            { courseId: course.id, finalGrade: grade },
            { onError: () => setError('Ocjena nije spremljena. Pokušaj ponovno.') },
          )
        }}
      />
      {error && (
        <span role="alert" className="text-destructive">
          {error}
        </span>
      )}
    </div>
  )
}
