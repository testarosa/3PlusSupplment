import BillingAssistantChat from './components/BillingAssistantChat'
import { useEffect, useRef, useState } from 'react'
import axios from 'axios'
import { useDispatch, useSelector } from 'react-redux'
import { NavLink, useLocation } from 'react-router-dom'
import Login from './components/Login'
import Dashboard from './Dashboard'
import { PortalIcon, portalSections } from './components/PortalNav'
import { logout, selectAuth } from './store/slices/authSlice'
import { endPortalSession } from './api/auth'
import { PORTAL_API_PATH } from './api/config'
import './App.css'
import './Billing.css'

function Brand() {
  return (
    <div className="portal-brand">
      <div className="portal-wordmark"><strong aria-label="3PLUS"><span className="portal-brand-three">3</span><span className="portal-brand-name">PLUS</span></strong><span className="portal-brand-subtitle" aria-label="Logistic System">{Array.from("LOGISTIC SYSTEM").map((letter,index)=><span aria-hidden="true" key={index}>{letter===' '?'\u00a0':letter}</span>)}</span></div>
    </div>
  )
}

function App() {
  const [loggedIn, setLoggedIn] = useState(false)
  const [menuOpen, setMenuOpen] = useState(false)
  const [signOutState, setSignOutState] = useState('')
  const activeSession = useRef(null)
  const { pathname } = useLocation()
  const { user } = useSelector(selectAuth)
  const dispatch = useDispatch()

  useEffect(() => {
    if (!PORTAL_API_PATH) return
    const requestSessions = new WeakMap()
    const requestId = axios.interceptors.request.use((config) => {
      requestSessions.set(config, activeSession.current)
      return config
    }, undefined, { synchronous: true })
    const responseId = axios.interceptors.response.use(undefined, (error) => {
      const config = error.config
      if (activeSession.current && requestSessions.get(config) === activeSession.current &&
          error.response?.status === 401) {
        const url = new URL(axios.getUri(config), window.location.origin)
        if (url.origin === window.location.origin && url.pathname.startsWith(PORTAL_API_PATH + '/')) {
          activeSession.current = null
          dispatch(logout())
          setMenuOpen(false)
          setLoggedIn(false)
          setSignOutState('expired')
        }
      }
      return Promise.reject(error)
    })
    return () => {
      axios.interceptors.request.eject(requestId)
      axios.interceptors.response.eject(responseId)
    }
  }, [dispatch])

  const signOut = async () => {
    activeSession.current = null
    dispatch(logout())
    setMenuOpen(false)
    setLoggedIn(false)
    setSignOutState('pending')
    try {
      await endPortalSession()
      setSignOutState('')
    } catch {
      setSignOutState('failed')
    }
  }

  if (!loggedIn) {
    return (
      <main className="sign-in-screen">
        <div className="sign-in-content">
          <Brand />
          <div className="sign-in-form">
            <h1>Sign in</h1>
            <p>Manage your shipments, operations, and billing in one place.</p>
            {signOutState === 'pending' ? <p role="status">Signing out…</p> :
              signOutState === 'failed' ? <>
                <p role="alert">Couldn’t complete sign-out. Try again.</p>
                <button type="button" className="btn btn-primary" onClick={signOut}>Retry sign-out</button>
              </> : <>
                {signOutState === 'expired' && <p role="status">Your session ended. Sign in again to continue.</p>}
                <Login onSuccess={() => {
                  activeSession.current = {}
                  setSignOutState('')
                  setLoggedIn(true)
                }} />
              </>}
          </div>
          <p className="sign-in-help">Need access? Contact your operations team.</p>
        </div>
        <div className="sign-in-photo" aria-hidden="true" />
      </main>
    )
  }

  const displayName = user?.userName ?? user?.username ?? user?.name ??
    user?.userId ?? user?.F_UserName ?? 'User'
  const initials = String(displayName).trim().split(/\s+/).slice(0, 2)
    .map((part) => part[0]).join('').toUpperCase() || 'U'
  const activeSection = portalSections.flatMap((group) => group.links)
    .find(({ to }) => pathname === to || pathname.startsWith(`${to}/`))
  const action = pathname.endsWith('/create') ? 'Create' : /\/edit(?:\/|$)/.test(pathname) ? 'Edit' : ''

  return (
    <div className="portal">
      <aside className={`portal-sidebar${menuOpen ? ' is-open' : ''}`}>
        <NavLink className="portal-brand-link" to="/" onClick={() => setMenuOpen(false)} aria-label="3PLUS Logistic System overview">
          <Brand />
        </NavLink>
        <nav id="portal-navigation" aria-label="Main navigation">
          {portalSections.map(({ label, links }) => (
            <div className="portal-nav-group" key={label}>
              <p>{label}</p>
              {links.map(({ label: linkLabel, to, icon }) => (
                <NavLink key={to} to={to} end={to === '/'} onClick={() => setMenuOpen(false)}>
                  <PortalIcon name={icon} /><span>{linkLabel}</span>
                </NavLink>
              ))}
            </div>
          ))}
        </nav>
        <div className="portal-sidebar-footer">
          <span className="portal-avatar" aria-hidden="true">{initials}</span>
          <div className="portal-account"><strong title={displayName}>{displayName}</strong><button type="button" onClick={signOut}>Sign out</button></div>
        </div>
      </aside>
      <div className="portal-workspace">
        <header className="portal-topbar">
          <button className="portal-menu-toggle" type="button" aria-expanded={menuOpen} aria-controls="portal-navigation" onClick={() => setMenuOpen((open) => !open)}>
            <PortalIcon name={menuOpen ? 'close' : 'menu'} /><span>Menu</span>
          </button>
          <div className="portal-breadcrumb">
            <span>{activeSection?.to==='/ocean-inbound'?'Shipment workspace':'Billing workspace'}</span>
            <span aria-hidden="true">/</span>
            <strong>{activeSection?.label ?? 'Page not found'}</strong>
            {action && <><span aria-hidden="true">/</span><strong>{action}</strong></>}
          </div>
        </header>
        <main id="workspace-content" className="workspace-content"
          data-billing={['/invoices', '/ap-invoices', '/crdr'].includes(activeSection?.to) || undefined}>
          <Dashboard embedLayout />
        </main>
      </div>
      <BillingAssistantChat key={String(user?.userId ?? user?.userName ?? '')} />
    </div>
  )
}

export default App
