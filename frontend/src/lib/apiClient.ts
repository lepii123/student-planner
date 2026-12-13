/** Tijelo greške s backenda (ProblemDetails, RFC 9457). */
export type ProblemDetails = {
  title?: string
  status?: number
  detail?: string
  /** Greške validacije po polju, npr. { Email: ['…'] } (ključ = naziv svojstva na backendu). */
  errors?: Record<string, string[]>
}

/**
 * Greška HTTP poziva. Sučelje prema statusu i `errors` bira hrvatsku poruku (D19);
 * engleski tekst s backenda se korisniku ne prikazuje.
 */
export class ApiError extends Error {
  readonly status: number
  readonly errors: Record<string, string[]>
  /**
   * Engleski detail s backenda (npr. razlog 409). Ne prikazuje se korisniku; služi samo da sučelje
   * razlikuje dva sukoba istog statusa i za njih odabere hrvatsku poruku (D19).
   */
  readonly detail: string | undefined
  /** Sekunde iz headera Retry-After (429), ili null. */
  readonly retryAfterSeconds: number | null

  constructor(status: number, problem?: ProblemDetails, retryAfterSeconds: number | null = null) {
    super(problem?.title ?? `HTTP ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.errors = problem?.errors ?? {}
    this.detail = problem?.detail
    this.retryAfterSeconds = retryAfterSeconds
  }
}

const BASE_URL = '/api/v1'

/**
 * Jedan HTTP poziv prema našem API-ju. U razvoju ga Vite proxy prosljeđuje backendu (D4),
 * pa preglednik sam šalje kolačić za prijavu (ista adresa).
 */
async function request<T>(method: string, path: string, body?: unknown): Promise<T> {
  // FormData (upload datoteke) ide kakva jest: preglednik sam postavlja Content-Type
  // multipart/form-data s granicom (boundary), pa ga ovdje ne smijemo zadati.
  const isForm = body instanceof FormData
  const response = await fetch(`${BASE_URL}${path}`, {
    method,
    headers: {
      Accept: 'application/json',
      // CSRF zaštita: backend odbija POST/PUT/PATCH/DELETE bez ovog headera (PLAN 10.1).
      'X-Requested-With': 'XMLHttpRequest',
      ...(body !== undefined && !isForm && { 'Content-Type': 'application/json' }),
    },
    body: body === undefined ? undefined : isForm ? body : JSON.stringify(body),
  })

  if (!response.ok) {
    throw await toApiError(response)
  }

  if (response.status === 204) {
    return undefined as T // npr. odjava: nema tijela
  }

  return (await response.json()) as T
}

async function toApiError(response: Response): Promise<ApiError> {
  let problem: ProblemDetails | undefined
  if (response.headers.get('Content-Type')?.includes('json')) {
    try {
      problem = (await response.json()) as ProblemDetails
    } catch {
      // tijelo nije ispravan JSON — dovoljan je status
    }
  }

  const retryAfter = Number(response.headers.get('Retry-After'))
  return new ApiError(response.status, problem, retryAfter > 0 ? retryAfter : null)
}

export function apiGet<T>(path: string): Promise<T> {
  return request<T>('GET', path)
}

export function apiPost<T>(path: string, body?: unknown): Promise<T> {
  return request<T>('POST', path, body)
}

/** POST s datotekom (multipart/form-data), npr. slika obavijesti. */
export function apiPostForm<T>(path: string, form: FormData): Promise<T> {
  return request<T>('POST', path, form)
}

export function apiPut<T>(path: string, body: unknown): Promise<T> {
  return request<T>('PUT', path, body)
}

export function apiPatch<T>(path: string, body: unknown): Promise<T> {
  return request<T>('PATCH', path, body)
}

export function apiDelete(path: string): Promise<void> {
  return request<void>('DELETE', path)
}
