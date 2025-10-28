import { useState } from 'react'
import { createUser } from '../lib/api'
import type { UserDto } from '../types'

const initial: UserDto = { name: '', age: 0, email: '' }

export default function UserForm() {
  const [form, setForm] = useState<UserDto>(initial)
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [status, setStatus] = useState<'idle' | 'loading' | 'success' | 'error'>('idle')
  const [message, setMessage] = useState<string>('')

  function validate(values: UserDto) {
    const e: Record<string, string> = {}
    if (!values.name.trim()) e.name = 'Name is required'
    if (!Number.isFinite(values.age) || values.age <= 0) e.age = 'Age must be a positive number'
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(values.email)) e.email = 'Enter a valid email'
    return e
  }

  async function onSubmit(ev: React.FormEvent) {
    ev.preventDefault()
    const e = validate(form)
    setErrors(e)
    if (Object.keys(e).length) return

    try {
      setStatus('loading')
      setMessage('')
      const created = await createUser({ ...form, age: Number(form.age) })
      setStatus('success')
      setMessage(`Created user with id ${created.id ?? '(unknown)'}`)
      setForm(initial)
    } catch (err: any) {
      setStatus('error')
      setMessage(err?.message || 'Failed to create user')
    }
  }

  return (
    <form onSubmit={onSubmit} style={{ display: 'grid', gap: '0.75rem', maxWidth: 420 }}>
      <div>
        <label htmlFor="name">Name</label>
        <input
          id="name"
          type="text"
          value={form.name}
          onChange={(e) => setForm((f) => ({ ...f, name: e.target.value }))}
          placeholder="Jane Doe"
        />
        {errors.name && <div style={{ color: 'crimson', fontSize: 12 }}>{errors.name}</div>}
      </div>

      <div>
        <label htmlFor="age">Age</label>
        <input
          id="age"
          type="number"
          min={1}
          value={form.age}
          onChange={(e) => setForm((f) => ({ ...f, age: Number(e.target.value) }))}
          placeholder="30"
        />
        {errors.age && <div style={{ color: 'crimson', fontSize: 12 }}>{errors.age}</div>}
      </div>

      <div>
        <label htmlFor="email">Email</label>
        <input
          id="email"
          type="email"
          value={form.email}
          onChange={(e) => setForm((f) => ({ ...f, email: e.target.value }))}
          placeholder="jane@example.com"
        />
        {errors.email && <div style={{ color: 'crimson', fontSize: 12 }}>{errors.email}</div>}
      </div>

      <button type="submit" disabled={status === 'loading'}>
        {status === 'loading' ? 'Submitting…' : 'Create User'}
      </button>

      {message && (
        <div style={{
          color: status === 'success' ? 'green' : 'crimson',
          fontSize: 14
        }}>
          {message}
        </div>
      )}

      <small style={{ color: '#666' }}>
        POST to {(import.meta.env.VITE_API_BASE_URL as string) || (import.meta.env.DEV ? '/api/User' : 'http://localhost:5125/api/User')}/create
      </small>
    </form>
  )
}
