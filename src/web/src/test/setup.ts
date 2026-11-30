import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';

// Remove everything rendered by a test before the next one starts.
// (Testing Library only does this automatically when Vitest globals are enabled.)
afterEach(() => {
  cleanup();
});
