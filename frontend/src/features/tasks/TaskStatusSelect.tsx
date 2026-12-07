import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import { STATUS_LABELS } from './taskLabels'
import { TASK_STATUSES, type TaskStatus } from './tasksApi'

type TaskStatusSelectProps = {
  status: TaskStatus
  /** Naziv zadatka, da čitač zaslona zna čiji se status mijenja. */
  taskTitle: string
  onChange: (status: TaskStatus) => void
  disabled?: boolean
}

/** Promjena statusa na kartici (PATCH …/status); vrijeme završetka postavlja server (D15). */
export function TaskStatusSelect({ status, taskTitle, onChange, disabled }: TaskStatusSelectProps) {
  return (
    <Select
      value={status}
      onValueChange={(value) => onChange(value as TaskStatus)}
      disabled={disabled}
    >
      <SelectTrigger size="sm" className="w-36" aria-label={`Status zadatka „${taskTitle}“`}>
        <SelectValue />
      </SelectTrigger>
      <SelectContent>
        {TASK_STATUSES.map((value) => (
          <SelectItem key={value} value={value}>
            {STATUS_LABELS[value]}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  )
}
