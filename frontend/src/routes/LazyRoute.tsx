import { Suspense, type ReactNode } from 'react'
import { PageErrorBoundary } from '@/components/shared/PageErrorBoundary'
import { PageLoader } from '@/components/shared/PageLoader'

/** Lijeno učitana stranica (lazyPages): indikator dok se kod preuzima, poruka ako ne uspije. */
export function LazyRoute({ children }: { children: ReactNode }) {
  return (
    <PageErrorBoundary>
      <Suspense fallback={<PageLoader fullScreen={false} />}>{children}</Suspense>
    </PageErrorBoundary>
  )
}
