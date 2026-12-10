import { describe, expect, it } from 'vitest'
import { defaultSlot, fromUtcIso, shiftedEnd, slotFromSelection, toUtcIso } from './eventTimes'

// Testovi se pokreću u zoni Europe/Zagreb (vite.config.ts, test.env.TZ).

describe('toUtcIso', () => {
  it.each([
    ['2026-12-15', '18:00', '2026-12-15T17:00:00.000Z'], // zimsko (+01:00)
    ['2026-07-10', '18:00', '2026-07-10T16:00:00.000Z'], // ljetno (+02:00)
    ['2026-12-01', '00:00', '2026-11-30T23:00:00.000Z'], // ponoć je prethodni dan u UTC-u
    ['2027-03-28', '02:30', '2027-03-28T01:30:00.000Z'], // ne postoji (sat ide 02→03): +1 h, kao backend
  ])('%s %s → %s', (date, time, expected) => {
    expect(toUtcIso(date, time)).toBe(expected)
  })
})

describe('fromUtcIso', () => {
  it('UTC s API-ja → lokalni datum i vrijeme forme', () => {
    expect(fromUtcIso('2026-12-15T17:00:00Z')).toEqual({ date: '2026-12-15', time: '18:00' })
    expect(fromUtcIso('2026-11-30T23:30:00Z')).toEqual({ date: '2026-12-01', time: '00:30' })
  })
})

describe('defaultSlot', () => {
  it('od idućeg punog sata, 1 h', () => {
    expect(defaultSlot(new Date(2026, 11, 15, 14, 20))).toEqual({
      startDate: '2026-12-15',
      startTime: '15:00',
      endDate: '2026-12-15',
      endTime: '16:00',
    })
  })

  it('kasno navečer prelazi u idući dan', () => {
    expect(defaultSlot(new Date(2026, 11, 15, 23, 10))).toEqual({
      startDate: '2026-12-16',
      startTime: '00:00',
      endDate: '2026-12-16',
      endTime: '01:00',
    })
  })
})

describe('slotFromSelection', () => {
  it('odabir s vremenom ostaje kakav jest', () => {
    expect(
      slotFromSelection(new Date(2026, 11, 15, 10, 30), new Date(2026, 11, 15, 11, 0), false),
    ).toEqual({
      startDate: '2026-12-15',
      startTime: '10:30',
      endDate: '2026-12-15',
      endTime: '11:00',
    })
  })

  it('cjelodnevni odabir: 09:00 prvog do 10:00 zadnjeg dana (kraj FullCalendara nije uključen)', () => {
    expect(slotFromSelection(new Date(2026, 11, 15), new Date(2026, 11, 16), true)).toEqual({
      startDate: '2026-12-15',
      startTime: '09:00',
      endDate: '2026-12-15',
      endTime: '10:00',
    })
    expect(slotFromSelection(new Date(2026, 11, 15), new Date(2026, 11, 18), true)).toMatchObject({
      endDate: '2026-12-17',
    })
  })
})

describe('shiftedEnd', () => {
  const old = {
    startDate: '2026-12-15',
    startTime: '22:00',
    endDate: '2026-12-16',
    endTime: '01:00',
  }

  it('pomak početka pomiče i kraj, trajanje ostaje 3 h (i preko ponoći)', () => {
    expect(shiftedEnd(old, '2026-12-20', '23:30')).toEqual({
      endDate: '2026-12-21',
      endTime: '02:30',
    })
  })

  it('trajanje se broji na satu, i preko prelaska na ljetno vrijeme', () => {
    // 27. → 28. 3. 2027. noć ima samo 11 stvarnih sati, ali 20:00–08:00 ostaje 20:00–08:00.
    const overnight = {
      startDate: '2027-03-27',
      startTime: '20:00',
      endDate: '2027-03-28',
      endTime: '08:00',
    }
    expect(shiftedEnd(overnight, '2027-03-28', '20:00')).toEqual({
      endDate: '2027-03-29',
      endTime: '08:00',
    })
  })

  it('neispravan stari raspon: kraj ostaje', () => {
    const broken = { ...old, endDate: '2026-12-15', endTime: '21:00' }
    expect(shiftedEnd(broken, '2026-12-20', '10:00')).toEqual({
      endDate: '2026-12-15',
      endTime: '21:00',
    })
  })
})
