type SubtaskProgressProps = {
  done: number
  total: number
}

/** "2/5 podzadataka gotovo" s trakom napretka (kartica zadatka, detalj u 3.6b). */
export function SubtaskProgress({ done, total }: SubtaskProgressProps) {
  return (
    <div className="flex flex-col gap-1">
      <span className="text-muted-foreground">
        {done}/{total} podzadataka gotovo
      </span>
      <div
        role="progressbar"
        aria-label="Napredak podzadataka"
        aria-valuemin={0}
        aria-valuemax={total}
        aria-valuenow={done}
        className="h-1.5 overflow-hidden rounded-full bg-muted"
      >
        <div
          className="h-full rounded-full bg-primary"
          style={{ width: `${total === 0 ? 0 : (done / total) * 100}%` }}
        />
      </div>
    </div>
  )
}
