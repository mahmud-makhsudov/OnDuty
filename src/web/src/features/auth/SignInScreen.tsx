import type { FormEvent } from 'react';
import {
  AppShell,
  Button,
  MonoLabel,
  Notice,
  PageHeader,
  TextField,
  TopBar,
} from '../../components/ui';
import type { Credentials } from './types';

type SignInScreenProps = {
  notice?: string;
  isSubmitting: boolean;
  onSubmit: (credentials: Credentials) => void;
};

export function SignInScreen({ notice, isSubmitting, onSubmit }: SignInScreenProps) {
  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);

    onSubmit({ email: String(form.get('email')), password: String(form.get('password')) });
  }

  return (
    <AppShell topBar={<TopBar />}>
      <PageHeader title="Sign in">
        <MonoLabel>Staff access</MonoLabel>
      </PageHeader>
      {notice ? (
        <Notice>{notice}</Notice>
      ) : (
        <p className="text-muted">Sign in to see who’s on duty.</p>
      )}
      <form onSubmit={handleSubmit} className="mt-6 flex flex-col gap-5">
        <TextField label="Email" name="email" type="email" autoComplete="username" required />
        <TextField
          label="Password"
          name="password"
          type="password"
          autoComplete="current-password"
          required
        />
        <Button type="submit" variant="primary" disabled={isSubmitting} className="mt-1 h-12">
          {isSubmitting ? 'Signing in…' : 'Sign in'}
        </Button>
      </form>
    </AppShell>
  );
}
