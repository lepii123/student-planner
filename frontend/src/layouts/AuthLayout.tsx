import { Link, Outlet } from 'react-router'

/** Okvir za prijavu i registraciju: naziv aplikacije i kartica s formom na sredini. */
export function AuthLayout() {
  return (
    <main className="flex min-h-screen items-center justify-center p-8">
      <div className="flex w-full max-w-sm flex-col gap-6">
        <Link to="/" className="text-center text-2xl font-bold tracking-tight text-primary">
          StudentPlanner
        </Link>
        <Outlet />
      </div>
    </main>
  )
}
