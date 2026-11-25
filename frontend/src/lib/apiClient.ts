/** Greška HTTP poziva: nosi statusni kod, prema kojem sučelje bira hrvatsku poruku (D19). */
export class ApiError extends Error {
  readonly status: number

  constructor(status: number) {
    super(`HTTP ${status}`)
    this.name = 'ApiError'
    this.status = status
  }
}

/**
 * GET prema našem API-ju. Putanja je relativna na /api/v1 (npr. "/health");
 * u razvoju je Vite proxy prosljeđuje backendu.
 * (Preusmjeravanje 401 → /login dolazi u Fazi 2, s prijavom.)
 */
export async function apiGet<T>(path: string): Promise<T> {
  const response = await fetch(`/api/v1${path}`, {
    headers: { Accept: 'application/json' },
  })

  if (!response.ok) {
    throw new ApiError(response.status)
  }

  return (await response.json()) as T
}
