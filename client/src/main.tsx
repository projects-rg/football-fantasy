import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import './index.css'
import App from './App.tsx'

/*
  PURPOSE: The application entry point. This is the very first file that runs.
  It mounts the React component tree into the HTML document.

  WHY BrowserRouter HERE (not in App.tsx)?
  BrowserRouter provides the "routing context" that React Router needs to work.
  All components inside BrowserRouter can use React Router hooks (useNavigate, useParams, etc.).
  We put it here (not in App.tsx) so that App itself can be easily tested without routing.

  HOW createRoot WORKS:
  document.getElementById('root') finds the <div id="root"> in index.html.
  createRoot() tells React "this is where the app goes".
  .render() mounts the component tree into that div.
  After this, React manages all DOM updates inside #root.

  WHY StrictMode?
  In development, StrictMode intentionally renders components twice to detect side effects.
  It also warns about deprecated APIs and other potential issues.
  It has NO effect in production builds — it's purely a development tool.

  INDEX.CSS:
  Global CSS styles applied to the entire document (body, *, etc.).
  Component-specific styles are in the component files as inline styles or CSS modules.
*/
createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </StrictMode>,
)
