import { Badge } from '@/components/ui/badge'
import {
  OVERDUE_TAG_CLASS,
  PRIORITY_LABELS,
  PRIORITY_TAG_CLASSES,
  STATUS_LABELS,
  STATUS_TAG_CLASSES,
  TYPE_LABELS,
  TYPE_TAG_CLASS,
} from './taskLabels'
import type { TaskListItem } from './tasksApi'

type TaskTagsProps = Pick<TaskListItem, 'status' | 'type' | 'priority' | 'isOverdue'>

/** Tagovi kartice (PLAN 6.2): status · vrsta · prioritet · "Kasni" (računa backend, 7.2). */
export function TaskTags({ status, type, priority, isOverdue }: TaskTagsProps) {
  return (
    <div className="flex flex-wrap gap-1.5">
      {isOverdue && <Badge className={OVERDUE_TAG_CLASS}>Kasni</Badge>}
      <Badge className={STATUS_TAG_CLASSES[status]}>{STATUS_LABELS[status]}</Badge>
      <Badge className={TYPE_TAG_CLASS}>{TYPE_LABELS[type]}</Badge>
      <Badge className={PRIORITY_TAG_CLASSES[priority]}>{PRIORITY_LABELS[priority]}</Badge>
    </div>
  )
}
