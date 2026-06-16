import { Routes, Route, Navigate } from 'react-router-dom'
import { Navbar } from './components/Navbar'
import { Footer } from './components/Footer'
import { useBranches } from './api/hooks'
import { RequireAuth } from './auth/RequireAuth'
import { AdminLayout } from './pages/admin/AdminLayout'
import { Home } from './pages/Home'
import { Catalog } from './pages/Catalog'
import { CourseDetail } from './pages/CourseDetail'
import { Quiz } from './pages/Quiz'
import { Enrollment } from './pages/Enrollment'
import { EnrollmentStatus } from './pages/EnrollmentStatus'
import { DiplomaVerify } from './pages/DiplomaVerify'
import { Contact } from './pages/Contact'
import { Login } from './pages/admin/Login'
import { Dashboard } from './pages/admin/Dashboard'
import { Enrollments } from './pages/admin/Enrollments'
import { Leads } from './pages/admin/Leads'
import { Series } from './pages/admin/Series'
import { Financial } from './pages/admin/Financial'
import { Materials } from './pages/admin/Materials'
import { Exams } from './pages/admin/Exams'
import { Diplomas } from './pages/admin/Diplomas'
import { DiplomaPrint } from './pages/admin/DiplomaPrint'
import { Vouchers } from './pages/admin/Vouchers'
import { Notifications } from './pages/admin/Notifications'
import { QuizBank } from './pages/admin/QuizBank'
import { Reports } from './pages/admin/Reports'

function PublicLayout() {
  const { data: branches = [] } = useBranches()
  return (
    <div className="flex flex-col min-h-screen">
      <Navbar />
      <main className="flex-1">
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/cursuri" element={<Catalog />} />
          <Route path="/cursuri/:slug" element={<CourseDetail />} />
          <Route path="/cursuri/:slug/test" element={<Quiz />} />
          <Route path="/inscriere/:seriesId" element={<Enrollment />} />
          <Route path="/status/:publicRef" element={<EnrollmentStatus />} />
          <Route path="/verificare" element={<DiplomaVerify />} />
          <Route path="/verificare/:code" element={<DiplomaVerify />} />
          <Route path="/contact" element={<Contact />} />
        </Routes>
      </main>
      <Footer branches={branches} />
    </div>
  )
}

function App() {
  return (
    <Routes>
      {/* Admin login (no auth, no layout) */}
      <Route path="/admin/login" element={<Login />} />

      {/* Printable diploma (auth required, full-page, no sidebar) */}
      <Route
        path="/admin/diploma/:id"
        element={
          <RequireAuth>
            <DiplomaPrint />
          </RequireAuth>
        }
      />

      {/* Admin routes (auth required, AdminLayout sidebar) */}
      <Route
        path="/admin"
        element={
          <RequireAuth>
            <AdminLayout />
          </RequireAuth>
        }
      >
        <Route index element={<Dashboard />} />
        <Route path="inscrieri" element={<Enrollments />} />
        <Route path="lead-uri" element={<Leads />} />
        <Route path="serii" element={<Series />} />
        <Route path="examene" element={<Exams />} />
        <Route path="diplome" element={<Diplomas />} />
        <Route path="financiar" element={<Financial />} />
        <Route path="materiale" element={<Materials />} />
        <Route path="vouchere" element={<Vouchers />} />
        <Route path="notificari" element={<Notifications />} />
        <Route path="teste" element={<QuizBank />} />
        <Route path="rapoarte" element={<Reports />} />
      </Route>

      {/* Public routes */}
      <Route path="/*" element={<PublicLayout />} />

      {/* Fallback */}
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}

export default App
