import { StrictMode, lazy, Suspense } from 'react';
import { createRoot } from 'react-dom/client';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import './index.css';
import App from './App';

const DesignGallery = import.meta.env.DEV ? lazy(() => import('./dev/DesignGallery')) : null;
const showGallery = DesignGallery !== null && window.location.pathname === '/ui';

const queryClient = new QueryClient();

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      {showGallery && DesignGallery ? (
        <Suspense>
          <DesignGallery />
        </Suspense>
      ) : (
        <App />
      )}
    </QueryClientProvider>
  </StrictMode>,
);
