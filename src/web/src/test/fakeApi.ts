import { vi } from 'vitest';

type Answer = () => Response | Promise<Response>;

const signedOut: Answer = () => new Response(null, { status: 401 });

export function fakeApi(answers: Record<string, Answer>) {
  return vi.spyOn(globalThis, 'fetch').mockImplementation(async (input) => {
    const { pathname } = new URL(String(input), 'http://localhost');
    const answer = { '/api/auth/me': signedOut, ...answers }[pathname];

    if (!answer) {
      throw new Error(`The test has no answer for ${pathname}.`);
    }

    return answer();
  });
}
