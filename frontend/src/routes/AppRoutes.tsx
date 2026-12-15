import { BrowserRouter, Route, Routes } from 'react-router'
import { NotFoundPage } from '@/components/shared/NotFoundPage'
import { LoginPage } from '@/features/auth/LoginPage'
import { RegisterPage } from '@/features/auth/RegisterPage'
import { Roles } from '@/features/auth/roles'
import { AnnouncementDetailPage } from '@/features/announcements/AnnouncementDetailPage'
import { AnnouncementsPage } from '@/features/announcements/AnnouncementsPage'
import { CourseDetailPage } from '@/features/courses/CourseDetailPage'
import { GradesPage } from '@/features/grades/GradesPage'
import { AboutPage } from '@/features/about/AboutPage'
import { LandingPage } from '@/features/landing/LandingPage'
import { SemestersPage } from '@/features/semesters/SemestersPage'
import { SettingsPage } from '@/features/settings/SettingsPage'
import { TaskDetailPage } from '@/features/tasks/TaskDetailPage'
import { TasksPage } from '@/features/tasks/TasksPage'
import { AppLayout } from '@/layouts/AppLayout'
import { AuthLayout } from '@/layouts/AuthLayout'
import { LandingLayout } from '@/layouts/LandingLayout'
import { GuestRoute } from './GuestRoute'
import { LazyRoute } from './LazyRoute'
import {
  LazyAdminAnnouncementsPage,
  LazyAdminUsersPage,
  LazyAnnouncementEditorPage,
  LazyCalendarPage,
  LazyDashboardPage,
} from './lazyPages'
import { ProtectedRoute } from './ProtectedRoute'
import { RoleRoute } from './RoleRoute'

/** Sve rute aplikacije na jednom mjestu (PLAN 6.4). */
export function AppRoutes() {
  return (
    <BrowserRouter>
      <Routes>
        {/* Javno, samo za neprijavljene */}
        <Route element={<GuestRoute />}>
          <Route element={<LandingLayout />}>
            <Route path="/" element={<LandingPage />} />
            <Route path="/about" element={<AboutPage />} />
          </Route>
          <Route element={<AuthLayout />}>
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />
          </Route>
        </Route>

        {/* Samo za prijavljene */}
        <Route element={<ProtectedRoute />}>
          <Route element={<AppLayout />}>
            <Route
              path="/app"
              element={
                <LazyRoute>
                  <LazyDashboardPage />
                </LazyRoute>
              }
            />
            <Route
              path="/app/calendar"
              element={
                <LazyRoute>
                  <LazyCalendarPage />
                </LazyRoute>
              }
            />
            <Route path="/app/semesters" element={<SemestersPage />} />
            <Route path="/app/courses/:id" element={<CourseDetailPage />} />
            <Route path="/app/tasks" element={<TasksPage />} />
            <Route path="/app/tasks/:id" element={<TaskDetailPage />} />
            <Route path="/app/grades" element={<GradesPage />} />
            <Route path="/app/announcements" element={<AnnouncementsPage />} />
            <Route path="/app/announcements/:slug" element={<AnnouncementDetailPage />} />
            <Route path="/app/settings" element={<SettingsPage />} />

            <Route element={<RoleRoute roles={[Roles.Editor, Roles.Admin]} />}>
              <Route
                path="/admin/announcements"
                element={
                  <LazyRoute>
                    <LazyAdminAnnouncementsPage />
                  </LazyRoute>
                }
              />
              <Route
                path="/admin/announcements/new"
                element={
                  <LazyRoute>
                    <LazyAnnouncementEditorPage />
                  </LazyRoute>
                }
              />
              <Route
                path="/admin/announcements/:id"
                element={
                  <LazyRoute>
                    <LazyAnnouncementEditorPage />
                  </LazyRoute>
                }
              />
            </Route>
            <Route element={<RoleRoute roles={[Roles.Admin]} />}>
              <Route
                path="/admin/users"
                element={
                  <LazyRoute>
                    <LazyAdminUsersPage />
                  </LazyRoute>
                }
              />
            </Route>
          </Route>
        </Route>

        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </BrowserRouter>
  )
}
