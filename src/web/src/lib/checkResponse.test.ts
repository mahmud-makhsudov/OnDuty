import { describe, expect, it } from 'vitest';
import { NotFoundError } from './NotFoundError';
import { UnauthorizedError } from './UnauthorizedError';
import { checkResponse } from './checkResponse';

function check(status: number) {
  return () => checkResponse(new Response(null, { status }), 'Could not load it');
}

describe('checkResponse', () => {
  it('accepts a good answer', () => {
    expect(check(200)).not.toThrow();
  });

  it('reports that nobody is signed in', () => {
    expect(check(401)).toThrow(UnauthorizedError);
  });

  it.each([403, 404])('does not tell a closed restaurant from a missing one (%i)', (status) => {
    expect(check(status)).toThrow(new NotFoundError('The restaurant was not found.'));
  });

  it('reports any other problem with its status', () => {
    expect(check(500)).toThrow('Could not load it (status 500).');
  });
});
