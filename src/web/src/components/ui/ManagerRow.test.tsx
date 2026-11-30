import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ManagerRow } from './ManagerRow';

describe('ManagerRow', () => {
  it('shows Call and Text links when a phone number is given', () => {
    render(<ManagerRow name="Maya Chen" detail="Until 11:00 PM" phone="+14165550142" />);

    expect(screen.getByRole('link', { name: 'Call Maya Chen' })).toHaveAttribute(
      'href',
      'tel:+14165550142',
    );
    expect(screen.getByRole('link', { name: 'Text Maya Chen' })).toHaveAttribute(
      'href',
      'sms:+14165550142',
    );
  });

  it('shows no contact links without a phone number (anonymous visitors)', () => {
    render(<ManagerRow name="Maya Chen" detail="Until 11:00 PM" />);

    expect(screen.queryByRole('link')).not.toBeInTheDocument();
    expect(screen.getByText('Maya Chen')).toBeInTheDocument();
  });
});
