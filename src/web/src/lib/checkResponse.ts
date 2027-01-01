import { NotFoundError } from './NotFoundError';
import { UnauthorizedError } from './UnauthorizedError';

export function checkResponse(response: Response, failure: string): void {
  if (response.status === 401) {
    throw new UnauthorizedError('Nobody is signed in.');
  }

  if (response.status === 403 || response.status === 404) {
    throw new NotFoundError('The restaurant was not found.');
  }

  if (!response.ok) {
    throw new Error(`${failure} (status ${response.status}).`);
  }
}
