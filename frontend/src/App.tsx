import { useEffect, useState } from 'react'

const API = '/api'

interface Plan {
  id: string
  name: string
  description: string
  pricePerMonth: number
  billingCycleMonths: number
  isActive: boolean
}

export default function App() {
  const [plans, setPlans] = useState<Plan[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [message, setMessage] = useState<string | null>(null)
  const [subscribingId, setSubscribingId] = useState<string | null>(null)

  useEffect(() => {
    fetch(`${API}/plans`)
      .then((res) => res.json())
      .then((data) => { setPlans(data); setError(null) })
      .catch(() => setError('Failed to load plans'))
      .finally(() => setLoading(false))
  }, [])

  const handleSubscribe = (planId: string) => {
    setSubscribingId(planId)
    setMessage(null)
    const userId = '00000000-0000-0000-0000-000000000001'
    fetch(`${API}/subscriptions`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ userId, planId }),
    })
      .then((res) => {
        if (!res.ok) return res.json().then((d) => { throw new Error(d.error || 'Subscribe failed') })
        return res.json()
      })
      .then(() => {
        setMessage('Subscription created successfully.')
      })
      .catch((e) => setMessage(e.message || 'Subscribe failed'))
      .finally(() => setSubscribingId(null))
  }

  return (
    <div className="app">
      <h1>Finite Loop Subscription Platform</h1>
      <p className="subtitle">Choose a plan to subscribe.</p>
      {loading && <p>Loading plans…</p>}
      {error && <p className="error">{error}</p>}
      {message && <p className={message.startsWith('Subscription') ? 'success' : 'error'}>{message}</p>}
      <div className="plans">
        {plans.map((plan) => (
          <div key={plan.id} className="plan-card">
            <div className="plan-name">{plan.name}</div>
            <div className="plan-desc">{plan.description}</div>
            <div className="plan-price">${plan.pricePerMonth}/month</div>
            <button
              onClick={() => handleSubscribe(plan.id)}
              disabled={!!subscribingId}
            >
              {subscribingId === plan.id ? 'Subscribing…' : 'Subscribe'}
            </button>
          </div>
        ))}
      </div>
    </div>
  )
}
