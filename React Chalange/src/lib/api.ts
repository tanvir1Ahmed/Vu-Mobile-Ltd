import type { UserDto } from '../types'

const envBase = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '')
// In dev, default to Vite proxy at /api/User to avoid CORS. In prod, fall back to explicit backend URL.
const base = envBase || (import.meta.env.DEV ? '/api/User' : 'http://localhost:5125/api/User')

export async function createUser(dto: UserDto) {
  const res = await fetch(`${base}/create`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dto),
  })

  if (!res.ok) {
    const text = await res.text()
    throw new Error(text || `Request failed with status ${res.status}`)
  }

  return res.json()
}
