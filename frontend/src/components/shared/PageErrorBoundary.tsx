import { Component, type ReactNode } from 'react'
import { ErrorState } from './ErrorState'

type PageErrorBoundaryProps = { children: ReactNode }
type PageErrorBoundaryState = { failed: boolean }

/**
 * Hvata grešku pri iscrtavanju stranice, npr. kad se lijeno učitani dio koda (Kalendar, Dashboard)
 * ne može preuzeti jer je pala mreža. Bez ovoga bi cijela aplikacija ostala prazna. React to
 * podržava samo u klasnoj komponenti (getDerivedStateFromError); ponovni pokušaj osvježi stranicu.
 */
export class PageErrorBoundary extends Component<PageErrorBoundaryProps, PageErrorBoundaryState> {
  state: PageErrorBoundaryState = { failed: false }

  static getDerivedStateFromError(): PageErrorBoundaryState {
    return { failed: true }
  }

  render() {
    if (this.state.failed) {
      return (
        <ErrorState
          message="Stranicu nije moguće učitati. Provjeri vezu i pokušaj ponovno."
          onRetry={() => window.location.reload()}
        />
      )
    }
    return this.props.children
  }
}
