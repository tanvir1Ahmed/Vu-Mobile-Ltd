import UserForm from './components/UserForm'

export default function App() {
  return (
    <div style={{
      fontFamily: 'system-ui, -apple-system, Segoe UI, Roboto, Ubuntu, Cantarell, Noto Sans, Arial, sans-serif',
      padding: '2rem',
      lineHeight: 1.5,
      maxWidth: 960,
      margin: '0 auto'
    }}>
      <h1>React Challenge Starter</h1>
      <p>Fill the form below to create a user.</p>
      <UserForm />
    </div>
  )
}
