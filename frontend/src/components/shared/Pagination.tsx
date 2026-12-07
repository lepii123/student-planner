import { ChevronLeft, ChevronRight } from 'lucide-react'
import { Button } from '@/components/ui/button'

type PaginationProps = {
  page: number
  pageSize: number
  totalCount: number
  onPageChange: (page: number) => void
}

/** "Prethodna / Sljedeća" s brojem stranice; ne prikazuje se ako sve stane na jednu stranicu. */
export function Pagination({ page, pageSize, totalCount, onPageChange }: PaginationProps) {
  const pageCount = Math.max(1, Math.ceil(totalCount / pageSize))
  if (pageCount <= 1) {
    return null
  }

  return (
    <nav aria-label="Stranice" className="flex items-center justify-center gap-3">
      <Button variant="outline" disabled={page <= 1} onClick={() => onPageChange(page - 1)}>
        <ChevronLeft data-icon="inline-start" />
        Prethodna
      </Button>
      <span className="text-sm text-muted-foreground tabular-nums">
        Stranica {page} od {pageCount}
      </span>
      <Button variant="outline" disabled={page >= pageCount} onClick={() => onPageChange(page + 1)}>
        Sljedeća
        <ChevronRight data-icon="inline-end" />
      </Button>
    </nav>
  )
}
