import { useId, type InputHTMLAttributes } from 'react';
import { MonoLabel } from './Typography';

type TextFieldProps = Omit<InputHTMLAttributes<HTMLInputElement>, 'id' | 'className'> & {
  label: string;
};

export function TextField({ label, ...props }: TextFieldProps) {
  const id = useId();

  return (
    <div className="flex flex-col gap-2">
      <label htmlFor={id}>
        <MonoLabel>{label}</MonoLabel>
      </label>
      <input
        id={id}
        className="h-12 rounded border border-[#333] bg-surface px-3.5 text-base text-paper focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-paper"
        {...props}
      />
    </div>
  );
}
