import { useEffect } from 'react'
import { Route, Routes, useLocation } from 'react-router-dom'

import AppLayout from './layout/AppLayout'
import PublicLayout from './layout/PublicLayout'
import RequireAuth from './layout/RequireAuth'
import HomePage from './pages/HomePage'
import LoginPage from './pages/LoginPage'
import ForgotPasswordPage from './pages/ForgotPasswordPage'
import NotFoundPage from './pages/NotFoundPage'
import ForStudentsPage from './pages/ForStudentsPage'
import ForTeachersPage from './pages/ForTeachersPage'
import ForSchoolsPage from './pages/ForSchoolsPage'
import ReceiptVerifyPage from './pages/ReceiptVerifyPage'
import PrivacyPage from './pages/PrivacyPage'
import TermsPage from './pages/TermsPage'
import AccessRequestPage from './pages/AccessRequestPage'
import ActivationPage from './pages/ActivationPage'
import OverviewPage from './pages/OverviewPage'
import RequestsPage from './pages/RequestsPage'
import OrdersPage from './pages/OrdersPage'
import ItemsPage from './pages/ItemsPage'
import CashPage from './pages/CashPage'
import CollectionsLogPage from './pages/CollectionsLogPage'
import StudentsPage from './pages/StudentsPage'
import StudentDetailPage from './pages/StudentDetailPage'
import StatisticsPage from './pages/StatisticsPage'
import ProposalPage from './pages/ProposalPage'
import NotificationsPage from './pages/NotificationsPage'
import ProfilePage from './pages/ProfilePage'
import PrintListPage from './pages/PrintListPage'
import './App.css'

function ScrollToTop() {
  const location = useLocation()

  useEffect(() => {
    window.scrollTo(0, 0)
  }, [location.pathname])

  return null
}

export default function App() {
  return (
    <>
      <ScrollToTop />
      <Routes>
        <Route element={<PublicLayout />}>
          <Route path="/" element={<HomePage />} />
          <Route path="/diak" element={<ForStudentsPage />} />
          <Route path="/tanar" element={<ForTeachersPage />} />
          <Route path="/admin" element={<ForSchoolsPage />} />
          <Route path="/bizonylat" element={<ReceiptVerifyPage />} />
          <Route path="/bizonylat/:szam" element={<ReceiptVerifyPage />} />
          <Route path="/adatvedelem" element={<PrivacyPage />} />
          <Route path="/feltetelek" element={<TermsPage />} />
          <Route path="/tanar/belepes" element={<LoginPage />} />
          <Route path="/tanar/hozzaferes" element={<AccessRequestPage />} />
          <Route path="/tanar/aktivalas" element={<ActivationPage />} />
          <Route path="/jelszo" element={<ForgotPasswordPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Route>

        <Route element={<RequireAuth />}>
          <Route path="/tanar/app" element={<AppLayout />}>
            <Route index element={<OverviewPage />} />
            <Route path="kerelmek" element={<RequestsPage />} />
            <Route path="kerelmek/:id" element={<RequestsPage />} />
            <Route path="kerelmek/:id/nyomtatas" element={<PrintListPage />} />
            <Route path="rendelesek" element={<OrdersPage />} />
            <Route path="targyak" element={<ItemsPage />} />
            <Route path="penz" element={<CashPage />} />
            <Route path="atvetelek" element={<CollectionsLogPage />} />
            <Route path="diakok" element={<StudentsPage />} />
            <Route path="diakok/:id" element={<StudentDetailPage />} />
            <Route path="statisztika" element={<StatisticsPage />} />
            <Route path="javaslat" element={<ProposalPage />} />
            <Route path="ertesitesek" element={<NotificationsPage />} />
            <Route path="profil" element={<ProfilePage />} />
          </Route>
        </Route>
      </Routes>
    </>
  )
}
