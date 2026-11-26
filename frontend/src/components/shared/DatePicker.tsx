import { CalendarDays } from 'lucide-react'
import { useState } from 'react'
import { hr } from 'react-day-picker/locale'
import { Button } from '@/components/ui/button'
import { Calendar } from '@/components/ui/calendar'
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover'
import { formatDate, fromIsoDate, toIsoDate } from '@/lib/dates'
import { cn } from '@/lib/utils'

type DatePickerProps = {
  id: string
  /** Naziv polja; čitač zaslona čuje "Početak nastave: 05/10/2026" (ne samo naziv). */
  label: string
  /** "yyyy-MM-dd" ili "" kad datum nije odabran. */
  value: string
  onChange: (isoDate: string) => void
  /** Za povezivanje s porukom greške (aria-describedby) i crveni okvir. */
  invalid?: boolean
  describedBy?: string
}

/**
 * Birač datuma u obliku dd/MM/yyyy (D30): gumb s datumom i kalendar s hrvatskim nazivima,
 * tjedan od ponedjeljka. Ugrađeno <input type="date"> bi format uzelo iz jezika preglednika.
 */
export function DatePicker({ id, label, value, onChange, invalid, describedBy }: DatePickerProps) {
  const [open, setOpen] = useState(false)
  const selected = value ? fromIsoDate(value) : undefined

  return (
    <Popover open={open} onOpenChange={setOpen}>
      <PopoverTrigger asChild>
        <Button
          id={id}
          type="button"
          variant="outline"
          aria-label={`${label}: ${value ? formatDate(value) : 'datum nije odabran'}`}
          aria-invalid={invalid ? true : undefined}
          aria-describedby={describedBy}
          className={cn(
            'h-10 w-full justify-between font-normal',
            !value && 'text-muted-foreground',
          )}
        >
          {value ? formatDate(value) : 'dd/mm/gggg'}
          <CalendarDays aria-hidden />
        </Button>
      </PopoverTrigger>
      <PopoverContent className="w-auto p-0" align="start">
        <Calendar
          mode="single"
          locale={hr}
          selected={selected}
          defaultMonth={selected}
          onSelect={(date) => {
            if (date) {
              onChange(toIsoDate(date))
              setOpen(false)
            }
          }}
        />
      </PopoverContent>
    </Popover>
  )
}
