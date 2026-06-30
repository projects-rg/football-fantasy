import axios from 'axios';

/*
  PURPOSE: Creates and exports a configured Axios instance for all API calls.

  WHY NOT USE fetch() DIRECTLY?
  Axios provides:
  - Automatic JSON serialization/deserialization (no .json() calls)
  - A cleaner error model (errors throw instead of returning ok:false)
  - Interceptors (middleware for requests/responses — useful for auth tokens)
  - Better TypeScript generics (axios.get<Player[]>() types the response)
  - Request cancellation support

  WHY A SHARED INSTANCE?
  Instead of calling axios.get() directly everywhere, we create one instance
  with shared configuration. Benefits:
  1. Change the base URL once here, affects all API calls
  2. Add authentication headers here once (when you add auth later):
       apiClient.defaults.headers.common['Authorization'] = `Bearer ${token}`;
  3. Add response interceptors here to handle 401 Unauthorized globally
  4. Add request interceptors for logging, loading indicators, etc.

  HOW import.meta.env WORKS:
  Vite replaces 'import.meta.env.VITE_*' variables with their actual values
  at BUILD TIME. The value is read from:
    - .env.development (during 'vite dev')
    - .env.production (during 'vite build')
  If VITE_API_BASE_URL is empty, baseURL defaults to '' (same origin — uses Vite proxy in dev).
*/
export const apiClient = axios.create({
  /*
    baseURL: Prepended to all request URLs.
    If VITE_API_BASE_URL='' (empty), then calling apiClient.get('/api/v1/players')
    sends to the same origin — Vite's proxy forwards it to the backend in development.

    In production with a separate domain (e.g., VITE_API_BASE_URL=https://api.yourapp.com),
    calls go directly to that URL.
  */
  baseURL: import.meta.env.VITE_API_BASE_URL as string ?? '',

  /*
    headers: Sent with every request.
    'Content-Type: application/json' tells the server to expect and return JSON.
    ASP.NET Core's [ApiController] requires this for proper model binding.
  */
  headers: {
    'Content-Type': 'application/json',
  },
});

/*
  ADDING AUTHENTICATION LATER (when you implement JWT):
  --------------------------------------------------
  When you add JWT authentication to the backend, you'll need to send a token
  with every request. Here's how you'll do it:

  apiClient.interceptors.request.use((config) => {
    const token = localStorage.getItem('authToken');  // or from a store/context
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  });

  This interceptor runs before every request is sent — no need to add the
  Authorization header manually in every service function.

  HANDLING 401 UNAUTHORIZED GLOBALLY:
  apiClient.interceptors.response.use(
    (response) => response,
    (error) => {
      if (error.response?.status === 401) {
        // Redirect to login page
        window.location.href = '/login';
      }
      return Promise.reject(error);
    }
  );
*/
