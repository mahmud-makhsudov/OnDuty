import type { AnchorHTMLAttributes, ButtonHTMLAttributes } from 'react';
import { cn } from '../../lib/cn';

export type ButtonVariant = 'primary' | 'secondary' | 'outline';

const base =
  'inline-flex h-11 items-center justify-center gap-2 rounded px-4 text-sm font-medium ' +
  'transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 ' +
  'focus-visible:outline-paper disabled:cursor-not-allowed disabled:opacity-50';

const variants: Record<ButtonVariant, string> = {
  primary: 'bg-paper font-semibold text-ink hover:bg-white',
  secondary: 'bg-raised text-paper hover:bg-[#2a2a2a]',
  outline: 'border border-[#333] text-paper hover:border-muted',
};

type ButtonProps = ButtonHTMLAttributes<HTMLButtonElement> & { variant?: ButtonVariant };

/** A real <button>. Use for actions on this page. */
export function Button({
  variant = 'secondary',
  className,
  type = 'button',
  ...props
}: ButtonProps) {
  return <button type={type} className={cn(base, variants[variant], className)} {...props} />;
}

type ButtonLinkProps = AnchorHTMLAttributes<HTMLAnchorElement> & {
  href: string;
  variant?: ButtonVariant;
};

/** A link styled as a button. Use for navigation and tel:/sms: links. */
export function ButtonLink({ variant = 'secondary', className, ...props }: ButtonLinkProps) {
  return <a className={cn(base, 'no-underline', variants[variant], className)} {...props} />;
}
