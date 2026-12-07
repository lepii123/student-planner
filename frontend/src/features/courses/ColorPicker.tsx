import { Check } from 'lucide-react'
import { labelId } from '@/lib/fieldIds'
import { cn } from '@/lib/utils'
import { COURSE_COLORS } from './courseColors'

type ColorPickerProps = {
  /** id polja u FieldShellu (oznaka je labelId(id)). */
  id: string
  value: string
  onChange: (color: string) => void
  describedBy?: string
}

/**
 * Odabir boje kolegija iz palete. Svaka boja je gumb s nazivom (aria-label) i oznakom
 * odabranosti (aria-pressed + kvačica), pa izbor ne ovisi samo o boji (PLAN 6.5).
 */
export function ColorPicker({ id, value, onChange, describedBy }: ColorPickerProps) {
  return (
    // aria-labelledby: grupa dobiva ime iz oznake polja ("Boja …"), pa čitač zaslona kaže
    // "Boja, grupa — Ljubičasta, gumb, pritisnut" umjesto same boje bez konteksta.
    <div
      id={id}
      role="group"
      aria-labelledby={labelId(id)}
      aria-describedby={describedBy}
      className="flex flex-wrap gap-2"
    >
      {COURSE_COLORS.map((color) => {
        const selected = color.value === value.toUpperCase()
        return (
          <button
            key={color.value}
            type="button"
            aria-label={color.name}
            aria-pressed={selected}
            onClick={() => onChange(color.value)}
            style={{ backgroundColor: color.value }}
            className={cn(
              'flex size-8 items-center justify-center rounded-full text-white transition-transform',
              'focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none',
              selected ? 'scale-110 ring-2 ring-foreground ring-offset-2' : 'hover:scale-105',
            )}
          >
            {selected && <Check className="size-4" aria-hidden />}
          </button>
        )
      })}
    </div>
  )
}
