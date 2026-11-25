import { apiGet } from '@/lib/apiClient'

/** Odgovor GET /api/v1/health (backend: Dtos/HealthResponse.cs). */
export type HealthResponse = {
  status: string
  database: string
}

export function getHealth(): Promise<HealthResponse> {
  return apiGet<HealthResponse>('/health')
}
