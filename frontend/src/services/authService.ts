const API_URL = import.meta.env.VITE_API_BASE_URL
const TENANT_ID = import.meta.env.VITE_TENANT_ID

interface LoginResponse {
  token: string
  expiresIn: number
}

export async function login(
  email: string,
  password: string
): Promise<LoginResponse> {

  const response = await fetch(`${API_URL}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({
      email,
      password,
      tenantId: TENANT_ID
    })
  })

  const data = await response.json().catch(() => ({}))

  if (!response.ok) {
    throw new Error(data.message || 'Login failed')
  }

  return data as LoginResponse
}