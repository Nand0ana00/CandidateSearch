const API_URL = import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, '')

if (!API_URL) {
  throw new Error('VITE_API_BASE_URL is not configured.')
}

export interface Candidate {
  id: number
  name: string
  dateOfBirth: string | null
  gender: string
  education: string
  location: string
  createdAt: string
  lastLoginAt: string | null
}

export interface CandidateResponse {
  page: number
  pageSize: number
  totalCount: number
  items: Candidate[]
}

export interface SearchFilters {
  name?: string
  minAge?: string
  maxAge?: string
  gender?: string
  location?: string
  education?: string[]
  createdFrom?: string
  createdTo?: string
  lastLoginFrom?: string
  lastLoginTo?: string
  page?: number
  pageSize?: number
  sortBy?: string
  sortOrder?: string
}

export async function searchCandidates(
  filters: SearchFilters
): Promise<CandidateResponse> {
  const token = localStorage.getItem('token')

  if (!token) {
    window.location.href = '/login'
    throw new Error('Please login again.')
  }

  const params = new URLSearchParams()

  Object.entries(filters).forEach(([key, value]) => {
    if (value === undefined || value === '') return

    if (Array.isArray(value)) {
      if (value.length > 0) {
        params.set(key, value.join(','))
      }
    } else {
      params.set(key, String(value))
    }
  })

  try {
    const response = await fetch(
      `${API_URL}/api/candidates/search?${params.toString()}`,
      {
        method: 'GET',
        headers: {
          Authorization: `Bearer ${token}`,
          Accept: 'application/json'
        }
      }
    )

    if (response.status === 401) {
      localStorage.removeItem('token')
      window.location.href = '/login'
      throw new Error('Session expired. Please login again.')
    }

    if (!response.ok) {
      throw new Error(
        `Candidate search failed (HTTP ${response.status}).`
      )
    }

    return await response.json() as CandidateResponse

  } catch (error) {
    if (error instanceof Error) throw error
    throw new Error('Unable to connect to the server.', { cause: error })
  }
}
