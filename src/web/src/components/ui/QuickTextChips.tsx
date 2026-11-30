type QuickTextChipsProps = {
  options: string[];
  onSelect: (option: string) => void;
};

/** Ready-made message buttons, e.g. "Running late". */
export function QuickTextChips({ options, onSelect }: QuickTextChipsProps) {
  return (
    <div className="flex flex-wrap gap-2">
      {options.map((option) => (
        <button
          key={option}
          type="button"
          onClick={() => onSelect(option)}
          className="h-11 rounded border border-[#333] px-3.5 text-sm font-medium text-paper hover:border-muted"
        >
          {option}
        </button>
      ))}
    </div>
  );
}
