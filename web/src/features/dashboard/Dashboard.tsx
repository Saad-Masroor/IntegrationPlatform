import { useGetStatusQuery } from '../../app/api'
import { useAppDispatch, useAppSelector } from '../../app/hooks'
import { loggedOut } from '../auth/authSlice'

export default function Dashboard() {
    const username = useAppSelector((s) => s.auth.username)
    const dispatch = useAppDispatch()
    const { data, isLoading, error } = useGetStatusQuery()

    return (
        <div>
            <h2>Welcome, {username}</h2>
            <button onClick={() => dispatch(loggedOut())}>Log out</button>
            {isLoading && <p>Loading…</p>}
            {error && <p>Could not reach the API</p>}
            {data && <pre>{JSON.stringify(data, null, 2)}</pre>}
        </div>
    )
}