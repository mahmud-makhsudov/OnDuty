export function Notice({ children }: { children: string }) {
  return (
    <p role="alert" className="border-l-2 border-warn bg-surface px-3.5 py-3">
      {children}
    </p>
  );
}
