import { Navigate, Route, Routes } from 'react-router-dom'
import { useAppSelector } from './app/hooks'
import LoginPage from './features/auth/LoginPage'
import Dashboard from './features/dashboard/Dashboard'

function RequireAuth({ children }: { children: React.ReactElement }) {
    const token = useAppSelector((s) => s.auth.token)
    return token ? children : <Navigate to="/login" replace />
}

export default function App() {
    return (
        <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route path="/" element={<RequireAuth><Dashboard /></RequireAuth>} />
        </Routes>
    )
}