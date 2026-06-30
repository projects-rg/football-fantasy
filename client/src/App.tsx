import { Routes, Route, Navigate, Link } from 'react-router-dom';
import { PlayersPage } from './pages/PlayersPage';

/*
  PURPOSE: The root component of the React application.
  Defines top-level routing and the navigation bar.

  HOW REACT ROUTER WORKS:
  React Router v7 listens to the browser's URL.
  When the URL changes (user clicks a link or navigates), React Router renders
  the matching <Route> component without reloading the page (Single Page App behavior).

  <Routes>: Container for all your route definitions.
  <Route path="..." element={<Component />}>: When URL matches 'path', render 'element'.
  <Navigate to="...">: Redirect — when matched, immediately navigate to the target URL.

  ADDING A NEW PAGE:
  1. Create the page component in src/pages/YourPage.tsx
  2. Import it here
  3. Add <Route path="/your-path" element={<YourPage />} />
  4. Add a <Link to="/your-path">Label</Link> in the nav below

  INTERACTIONS:
  - Wrapped by BrowserRouter in main.tsx (which provides the routing context)
  - Imports and routes to PlayersPage
*/
function App() {
  return (
    <>
      {/* Navigation Bar */}
      <nav style={styles.nav}>
        <div style={styles.navContent}>
          <Link to="/" style={styles.brand}>
            ⚽ Football Fantasy
          </Link>
          <div style={styles.navLinks}>
            {/*
              <Link> renders an <a> tag that React Router intercepts.
              Clicking it changes the URL without a page reload — the matching
              <Route> re-renders the content area below.
            */}
            <Link to="/players" style={styles.navLink}>Players</Link>
            {/* Add more nav links here as you add pages */}
          </div>
        </div>
      </nav>

      {/* Page Content */}
      <main style={styles.main}>
        <Routes>
          {/* Redirect / to /players */}
          <Route path="/" element={<Navigate to="/players" replace />} />

          {/* Players CRUD page */}
          <Route path="/players" element={<PlayersPage />} />

          {/*
            Add more routes here as you build the application:
            <Route path="/teams" element={<TeamsPage />} />
            <Route path="/leagues" element={<LeaguesPage />} />

            Catch-all 404:
            <Route path="*" element={<NotFoundPage />} />
          */}
        </Routes>
      </main>
    </>
  );
}

export default App;

const styles = {
  nav: {
    background: '#1565c0',
    padding: '0 24px',
    boxShadow: '0 2px 4px rgba(0,0,0,0.2)',
  },
  navContent: {
    maxWidth: '960px',
    margin: '0 auto',
    display: 'flex' as const,
    alignItems: 'center' as const,
    height: '56px',
    gap: '32px',
  },
  brand: {
    color: 'white',
    textDecoration: 'none',
    fontWeight: 700 as const,
    fontSize: '20px',
  },
  navLinks: {
    display: 'flex' as const,
    gap: '24px',
  },
  navLink: {
    color: 'rgba(255,255,255,0.85)',
    textDecoration: 'none',
    fontSize: '15px',
    fontWeight: 500 as const,
  },
  main: {
    minHeight: 'calc(100vh - 56px)',
    background: '#f5f5f5',
  },
};
