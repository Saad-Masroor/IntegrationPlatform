import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useLoginMutation } from '../../app/api'
import { useAppDispatch } from '../../app/hooks'
import { loggedIn } from './authSlice'

export default function LoginPage() {
    const [username, setUsername] = useState('admin')
    const [password, setPassword] = useState('')
    const [login, { isLoading, error }] = useLoginMutation()
    const dispatch = useAppDispatch()
    const navigate = useNavigate()

    const submit = async (e: React.FormEvent) => {
        e.preventDefault()
        try {
            const result = await login({ username, password }).unwrap()
            dispatch(loggedIn(result))
            navigate('/')
        } catch { /* error shown below */ }
    }

    return (
        <form onSubmit={submit}>
            <h2>Login</h2>
            <input value={username} onChange={(e) => setUsername(e.target.value)} placeholder="Username" />
            <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Password" />
            <button disabled={isLoading}>Sign in</button>
            {error && <p style={{ color: 'red' }}>Login failed</p>}
        </form>
    )
}