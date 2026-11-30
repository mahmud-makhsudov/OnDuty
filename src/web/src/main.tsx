import { StrictMode, lazy, Suspense } from 'react';
import { createRoot } from 'react-dom/client';
import './index.css';
import App from './App';

// The design gallery only exists in development builds.
const DesignGallery = import.meta.env.DEV ? lazy(() => import('./dev/DesignGallery')) : null;
const showGallery = DesignGallery !== null && window.location.pathname === '/ui';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    {showGallery && DesignGallery ? (
      <Suspense>
        <DesignGallery />
      </Suspense>
    ) : (
      <App />
    )}
  </StrictMode>,
);
