import { StrictMode, lazy, Suspense } from 'react';
import { createRoot } from 'react-dom/client';
import { QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter } from 'react-router';
import './index.css';
import App from './App';
import { createQueryClient } from './lib/createQueryClient';

const DesignGallery = import.meta.env.DEV ? lazy(() => import('./dev/DesignGallery')) : null;
const showGallery = DesignGallery !== null && window.location.pathname === '/ui';

const queryClient = createQueryClient();

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        {showGallery && DesignGallery ? (
          <Suspense>
            <DesignGallery />
          </Suspense>
        ) : (
          <App />
        )}
      </BrowserRouter>
    </QueryClientProvider>
  </StrictMode>,
);
