const API_URL = 'http://localhost:5171/api/candidates/search'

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
    throw new Error('Please login again.')
  }

  const params = new URLSearchParams()

  Object.entries(filters).forEach(([key, value]) => {
    if (value !== undefined && value !== '') {
      if (Array.isArray(value)) {
        if (value.length > 0) {
          params.append(key, value.join(','))
        }
      } else {
        params.append(key, String(value))
      }
    }
  })

  const response = await fetch(`${API_URL}?${params.toString()}`, {
    method: 'GET',
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  })

  if (response.status === 401) {
    localStorage.removeItem('token')
    window.location.href = '/login'
    throw new Error('Session expired. Please login again.')
  }

  if (!response.ok) {
    const error = await response.json().catch(() => null)
    throw new Error(error?.message || 'Failed to search candidates.')
  }

  return response.json()
}
