
import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  searchCandidates,
  type Candidate,
} from '../services/candidateService'

function CandidateSearch() {
  const navigate = useNavigate()

  // Search filters
  const [name, setName] = useState('')
  const [minAge, setMinAge] = useState('')
  const [maxAge, setMaxAge] = useState('')
  const [gender, setGender] = useState('')
  const [location, setLocation] = useState('')
  const [education, setEducation] = useState<string[]>([])

  const [createdFrom, setCreatedFrom] = useState('')
  const [createdTo, setCreatedTo] = useState('')
  const [lastLoginFrom, setLastLoginFrom] = useState('')
  const [lastLoginTo, setLastLoginTo] = useState('')

  // Results and status
  const [candidates, setCandidates] = useState<Candidate[]>([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [searched, setSearched] = useState(false)

  // Pagination
  const [page, setPage] = useState(1)
  const pageSize = 20
  const [totalCount, setTotalCount] = useState(0)

  const totalPages = Math.ceil(totalCount / pageSize)

  // Sorting
  const [sortBy, setSortBy] = useState('createdAt')
  const [sortOrder, setSortOrder] = useState('desc')

  // Styling
  const inputClass =
    'w-full rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition placeholder:text-slate-400 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-100'

  const labelClass =
    'mb-2 block text-sm font-medium text-slate-700'

  // Calculate candidate age
  const calculateAge = (dob: string | null) => {
    if (!dob) return '-'

    const birthDate = new Date(dob)

    if (Number.isNaN(birthDate.getTime())) return '-'

    const today = new Date()

    let age = today.getFullYear() - birthDate.getFullYear()

    const monthDifference = today.getMonth() - birthDate.getMonth()

    if (
      monthDifference < 0 ||
      (monthDifference === 0 &&
        today.getDate() < birthDate.getDate())
    ) {
      age--
    }

    return age
  }

  // Education selection
  const handleEducationChange = (value: string) => {
    setEducation((previous) =>
      previous.includes(value)
        ? previous.filter((item) => item !== value)
        : [...previous, value]
    )
  }

  // Validate search filters
  const validateFilters = () => {
    if (
      (minAge && Number(minAge) < 0) ||
      (maxAge && Number(maxAge) < 0)
    ) {
      return 'Age cannot be negative.'
    }

    if (
      (minAge && !Number.isInteger(Number(minAge))) ||
      (maxAge && !Number.isInteger(Number(maxAge)))
    ) {
      return 'Age must be a whole number.'
    }

    if (
      minAge &&
      maxAge &&
      Number(minAge) > Number(maxAge)
    ) {
      return 'Minimum age cannot exceed maximum age.'
    }

    if (
      createdFrom &&
      createdTo &&
      createdFrom > createdTo
    ) {
      return 'Created From date cannot be after Created To date.'
    }

    if (
      lastLoginFrom &&
      lastLoginTo &&
      lastLoginFrom > lastLoginTo
    ) {
      return 'Last Login From date cannot be after Last Login To date.'
    }

    return ''
  }

  // Search candidates
  const handleSearch = async (currentPage = 1) => {
    const validationError = validateFilters()

    if (validationError) {
      setError(validationError)
      return
    }

    setLoading(true)
    setError('')
    setSearched(true)

    try {
      const response = await searchCandidates({
        name: name.trim() || undefined,
        minAge: minAge || undefined,
        maxAge: maxAge || undefined,
        gender: gender || undefined,
        location: location.trim() || undefined,
        education: education.length ? education : undefined,

        createdFrom: createdFrom || undefined,
        createdTo: createdTo || undefined,

        lastLoginFrom: lastLoginFrom || undefined,
        lastLoginTo: lastLoginTo || undefined,

        page: currentPage,
        pageSize,

        sortBy,
        sortOrder,
      })

      setCandidates(response.items || [])
      setTotalCount(response.totalCount || 0)
      setPage(currentPage)

    } catch (err) {
      setCandidates([])
      setTotalCount(0)

      setError(
        err instanceof Error
          ? err.message
          : 'Something went wrong. Please try again.'
      )
    } finally {
      setLoading(false)
    }
  }

  // Reset filters and results
  const handleReset = () => {
    setName('')
    setMinAge('')
    setMaxAge('')
    setGender('')
    setLocation('')
    setEducation([])

    setCreatedFrom('')
    setCreatedTo('')
    setLastLoginFrom('')
    setLastLoginTo('')

    setCandidates([])
    setTotalCount(0)
    setPage(1)

    setError('')
    setSearched(false)

    setSortBy('createdAt')
    setSortOrder('desc')
  }

  // Logout
  const handleLogout = () => {
    localStorage.removeItem('token')
    navigate('/login')
  }

  // Available education options
  const educationOptions = [
    'Btech',
    'M.Tech',
    'MBA',
    'MCA',
    'PhD',
  ]

  return (
    <div className="min-h-screen bg-slate-50 text-slate-800">

      {/* Header */}
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">

          <div className="flex items-center gap-3">
            <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-indigo-600 font-bold text-white">
              C
            </div>

            <span className="text-lg font-semibold text-slate-800">
              CandidateSearch
            </span>
          </div>

          <button
            onClick={handleLogout}
            className="rounded-md border border-slate-300 px-4 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-50 hover:text-red-600"
          >
            Logout
          </button>

        </div>
      </header>

      <main className="mx-auto max-w-7xl px-6 py-8">

        {/* Page heading */}
        <div className="mb-6">
          <p className="text-xs font-semibold uppercase tracking-widest text-indigo-600">
            Dashboard / Candidates
          </p>

          <h2 className="mt-2 text-2xl font-bold text-slate-900">
            Candidate Search
          </h2>

          <p className="mt-1 text-sm text-slate-500">
            Search and filter candidates using multiple criteria.
          </p>
        </div>

        {/* Filters card */}
        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">

          <div className="mb-6 flex items-center justify-between">
            <h3 className="text-lg font-semibold text-slate-900">
              Search Filters
            </h3>

            <span className="rounded-full bg-indigo-50 px-3 py-1 text-xs font-medium text-indigo-600">
              Filter candidates
            </span>
          </div>

          <div className="grid grid-cols-1 gap-5 md:grid-cols-2 lg:grid-cols-3">

            {/* Name */}
            <div>
              <label className={labelClass}>
                Candidate Name
              </label>

              <input
                type="text"
                placeholder="Enter candidate name"
                value={name}
                onChange={(e) => setName(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Minimum Age */}
            <div>
              <label className={labelClass}>
                Minimum Age
              </label>

              <input
                type="number"
                min="0"
                placeholder="Enter minimum age"
                value={minAge}
                onChange={(e) => setMinAge(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Maximum Age */}
            <div>
              <label className={labelClass}>
                Maximum Age
              </label>

              <input
                type="number"
                min="0"
                placeholder="Enter maximum age"
                value={maxAge}
                onChange={(e) => setMaxAge(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Gender */}
            <div>
              <label className={labelClass}>
                Gender
              </label>

              <select
                value={gender}
                onChange={(e) => setGender(e.target.value)}
                className={inputClass}
              >
                <option value="">All genders</option>
                <option value="Male">Male</option>
                <option value="Female">Female</option>
                <option value="Other">Other</option>
              </select>
            </div>

            {/* Location */}
            <div>
              <label className={labelClass}>
                Location
              </label>

              <input
                type="text"
                placeholder="Enter location"
                value={location}
                onChange={(e) => setLocation(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Created From */}
            <div>
              <label className={labelClass}>
                Created Date - From
              </label>

              <input
                type="date"
                value={createdFrom}
                onChange={(e) => setCreatedFrom(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Created To */}
            <div>
              <label className={labelClass}>
                Created Date - To
              </label>

              <input
                type="date"
                value={createdTo}
                onChange={(e) => setCreatedTo(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Last Login From */}
            <div>
              <label className={labelClass}>
                Last Login - From
              </label>

              <input
                type="date"
                value={lastLoginFrom}
                onChange={(e) => setLastLoginFrom(e.target.value)}
                className={inputClass}
              />
            </div>

            {/* Last Login To */}
            <div>
              <label className={labelClass}>
                Last Login - To
              </label>

              <input
                type="date"
                value={lastLoginTo}
                onChange={(e) => setLastLoginTo(e.target.value)}
                className={inputClass}
              />
            </div>

          </div>

          {/* Education */}
          <div className="mt-6">
            <label className={labelClass}>
              Education
            </label>

            <div className="flex flex-wrap gap-3">
              {educationOptions.map((item) => {
                const selected = education.includes(item)

                return (
                  <label
                    key={item}
                    className={`flex cursor-pointer items-center gap-2 rounded-lg border px-4 py-2 text-sm transition ${
                      selected
                        ? 'border-indigo-500 bg-indigo-50 text-indigo-700'
                        : 'border-slate-200 bg-white text-slate-600 hover:border-indigo-300'
                    }`}
                  >
                    <input
                      type="checkbox"
                      checked={selected}
                      onChange={() => handleEducationChange(item)}
                      className="accent-indigo-600"
                    />

                    {item}
                  </label>
                )
              })}
            </div>
          </div>

          {/* Actions */}
          <div className="mt-7 flex flex-wrap items-center gap-3 border-t border-slate-100 pt-5">

            <button
              onClick={() => handleSearch(1)}
              disabled={loading}
              className="rounded-lg bg-indigo-600 px-6 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {loading ? 'Searching...' : 'Search Candidates'}
            </button>

            <button
              onClick={handleReset}
              disabled={loading}
              className="rounded-lg border border-slate-300 bg-white px-6 py-2.5 text-sm font-semibold text-slate-600 transition hover:bg-slate-50 disabled:opacity-60"
            >
              Reset
            </button>

          </div>
        </section>

        {/* Sorting */}
        <div className="mb-4 mt-6 flex flex-wrap items-center gap-3">

          <label className="text-sm font-medium text-slate-700">
            Sort by:
          </label>

          <select
            value={sortBy}
            onChange={(e) => setSortBy(e.target.value)}
            className="rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            <option value="createdAt">Created Date</option>
            <option value="lastLoginAt">Last Login</option>
            <option value="age">Age</option>
          </select>

          <select
            value={sortOrder}
            onChange={(e) => setSortOrder(e.target.value)}
            className="rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            <option value="desc">Descending</option>
            <option value="asc">Ascending</option>
          </select>

          <button
            onClick={() => handleSearch(1)}
            disabled={loading}
            className="rounded-lg bg-slate-800 px-4 py-2 text-sm font-medium text-white transition hover:bg-slate-700 disabled:opacity-50"
          >
            Apply Sort
          </button>

        </div>

        {/* Results card */}
        <section className="mt-7 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">

          {/* Results header */}
          <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 px-6 py-5">

            <h3 className="text-lg font-semibold text-slate-900">
              Search Results
            </h3>

            <span className="rounded-full bg-slate-100 px-3 py-1 text-sm font-medium text-slate-600">
              {totalCount} candidates found
            </span>

          </div>

          {/* Loading */}
          {loading && (
            <div className="flex items-center justify-center gap-3 px-6 py-14 text-sm text-slate-500">

              <div className="h-5 w-5 animate-spin rounded-full border-2 border-indigo-600 border-t-transparent" />

              Loading candidates...
            </div>
          )}

          {/* Error */}
          {!loading && error && (
            <div className="m-6 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
              {error}
            </div>
          )}

          {/* Initial state */}
          {!loading && !error && !searched && (
            <div className="px-6 py-14 text-center">

              <p className="text-sm font-medium text-slate-600">
                Ready to search
              </p>

              <p className="mt-1 text-sm text-slate-400">
                Apply filters and click Search Candidates.
              </p>

            </div>
          )}

          {/* Empty state */}
          {!loading && !error && searched && candidates.length === 0 && (
            <div className="px-6 py-14 text-center">

              <p className="text-sm font-semibold text-slate-700">
                No candidates found
              </p>

              <p className="mt-1 text-sm text-slate-400">
                Try changing your search filters.
              </p>

            </div>
          )}

          {/* Candidate table */}
          {!loading && !error && candidates.length > 0 && (
            <>

              <div className="overflow-x-auto">

                <table className="w-full text-left text-sm">

                  <thead className="bg-slate-50 text-xs uppercase tracking-wider text-slate-500">

                    <tr>
                      <th className="px-6 py-4 font-semibold">ID</th>
                      <th className="px-6 py-4 font-semibold">Name</th>
                      <th className="px-6 py-4 font-semibold">Age</th>
                      <th className="px-6 py-4 font-semibold">Gender</th>
                      <th className="px-6 py-4 font-semibold">Education</th>
                      <th className="px-6 py-4 font-semibold">Location</th>
                      <th className="px-6 py-4 font-semibold">Created At</th>
                      <th className="px-6 py-4 font-semibold">Last Login</th>
                    </tr>

                  </thead>

                  <tbody className="divide-y divide-slate-100">

                    {candidates.map((candidate) => (
                      <tr
                        key={candidate.id}
                        className="transition hover:bg-slate-50"
                      >

                        <td className="whitespace-nowrap px-6 py-4 text-slate-500">
                          {candidate.id}
                        </td>

                        <td className="whitespace-nowrap px-6 py-4 font-medium text-slate-900">
                          {candidate.name}
                        </td>

                        <td className="px-6 py-4">
                          {calculateAge(candidate.dateOfBirth)}
                        </td>

                        <td className="px-6 py-4">
                          {candidate.gender}
                        </td>

                        <td className="px-6 py-4">
                          {candidate.education}
                        </td>

                        <td className="px-6 py-4">
                          {candidate.location}
                        </td>

                        <td className="whitespace-nowrap px-6 py-4 text-slate-500">
                          {candidate.createdAt
                            ? new Date(candidate.createdAt).toLocaleDateString()
                            : '-'}
                        </td>

                        <td className="whitespace-nowrap px-6 py-4 text-slate-500">
                          {candidate.lastLoginAt
                            ? new Date(candidate.lastLoginAt).toLocaleDateString()
                            : 'Never'}
                        </td>

                      </tr>
                    ))}

                  </tbody>

                </table>

              </div>

              {/* Pagination */}
              <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 px-6 py-4">

                <p className="text-sm text-slate-500">
                  Page{' '}
                  <span className="font-semibold text-slate-800">
                    {page}
                  </span>

                  {totalPages > 0 && (
                    <>
                      {' '}of{' '}
                      <span className="font-semibold text-slate-800">
                        {totalPages}
                      </span>
                    </>
                  )}
                </p>

                <div className="flex gap-2">

                  <button
                    onClick={() => handleSearch(page - 1)}
                    disabled={page <= 1 || loading}
                    className="rounded-lg border border-slate-300 px-4 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
                  >
                    Previous
                  </button>

                  <button
                    onClick={() => handleSearch(page + 1)}
                    disabled={page >= totalPages || loading || totalPages === 0}
                    className="rounded-lg border border-slate-300 px-4 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
                  >
                    Next
                  </button>

                </div>
              </div>

            </>
          )}

        </section>

      </main>
    </div>
  )
}

export default CandidateSearch
