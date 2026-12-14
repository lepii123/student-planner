import { FormAlert } from '@/components/shared/FormAlert'
import { Button } from '@/components/ui/button'

type ZoneMismatchNoticeProps = {
  computerZone: string
  onUseComputerZone: () => void
}

/**
 * Upozorenje kad se zona profila razlikuje od zone računala (D61): prikaz je u zoni računala
 * (D44), a pravila iz pogl. 7 računaju se u zoni profila, pa se mogu razilaziti.
 */
export function ZoneMismatchNotice({ computerZone, onUseComputerZone }: ZoneMismatchNoticeProps) {
  return (
    <div className="flex flex-col items-start gap-2">
      <FormAlert variant="warning">
        Kalendar i vremena prikazuju se u zoni ovog računala ({computerZone}). Rokovi, „danas“ i
        „kasni“ računaju se u zoni profila, pa se mogu razlikovati.
      </FormAlert>
      <Button type="button" variant="outline" size="sm" onClick={onUseComputerZone}>
        Koristi zonu računala
      </Button>
    </div>
  )
}
