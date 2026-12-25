import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import Login from './pages/Login'
import CandidateSearch from './pages/CandidateSearch'
import './App.css'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Navigate to="/login" replace />} />
        <Route path="/login" element={<Login />} />
        <Route path="/candidates" element={<CandidateSearch />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App