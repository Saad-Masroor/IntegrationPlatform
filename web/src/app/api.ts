import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react'
import type { RootState } from './store'

export const api = createApi({
    reducerPath: 'api',
    baseQuery: fetchBaseQuery({
        baseUrl: '/api',
        prepareHeaders: (headers, { getState }) => {
            const token = (getState() as RootState).auth.token
            if (token) headers.set('Authorization', `Bearer ${token}`)
            return headers
        },
    }),
    endpoints: (build) => ({
        login: build.mutation<{ token: string; username: string }, { username: string; password: string }>({
            query: (body) => ({ url: 'auth/login', method: 'POST', body }),
        }),
        getStatus: build.query<{ service: string; status: string; utcNow: string }, void>({
            query: () => 'status',
        }),
    }),
})

export const { useLoginMutation, useGetStatusQuery } = api