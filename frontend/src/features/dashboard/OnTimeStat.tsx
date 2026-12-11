import { describeOnTime } from './dashboardFormat'

type OnTimeStatProps = {
  completed: number
  onTime: number
  percent: number | null
}

/** Predano na vrijeme (7.3): jedan veliki broj; bez završenih s rokom „Još nema podataka“. */
export function OnTimeStat({ completed, onTime, percent }: OnTimeStatProps) {
  if (percent === null) {
    return <p className="py-10 text-center text-muted-foreground">Još nema podataka</p>
  }

  return (
    <div className="flex flex-col items-center gap-2 py-4 text-center">
      <span className="text-5xl font-bold text-primary">{percent} %</span>
      <p className="text-sm text-muted-foreground">{describeOnTime(onTime, completed)}</p>
      <p className="text-xs text-muted-foreground">zadnjih 30 dana</p>
    </div>
  )
}
