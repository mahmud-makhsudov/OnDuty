import {
  AppShell,
  Button,
  DisplayHeading,
  ManagerRow,
  MonoLabel,
  QuickTextChips,
  Section,
  TopBar,
  UserIcon,
} from '../components/ui';

// Development-only page that shows the design system with fake data.
// Open http://localhost:5173/ui while `npm run dev` is running.
export default function DesignGallery() {
  return (
    <AppShell
      topBar={
        <TopBar
          title="Demo Kitchen"
          nav={[
            { label: 'Now', href: '/ui', active: true },
            { label: 'Schedule', href: '/ui#schedule' },
          ]}
          action={
            <button
              type="button"
              aria-label="Account"
              className="flex size-11 items-center justify-center"
            >
              <UserIcon />
            </button>
          }
        />
      }
    >
      <div className="flex justify-between">
        <MonoLabel>Tue 24 Nov</MonoLabel>
        <MonoLabel>6:42 PM</MonoLabel>
      </div>
      <DisplayHeading className="mt-2 mb-6">On duty</DisplayHeading>

      <div className="flex flex-col gap-6">
        <Section title="Front of house" count={2}>
          <ManagerRow name="Maya Chen" detail="Until 11:00 PM" phone="+14165550142" />
          <ManagerRow
            name="Jordan Reyes"
            detail="Leaves 8:00 PM → Maya"
            detailTone="warn"
            phone="+14165550187"
          />
        </Section>

        <Section title="Back of house" count={1}>
          <ManagerRow name="Daniel Okafor" detail="Until 11:59 PM" />
        </Section>

        <div className="flex flex-col gap-2.5">
          <MonoLabel>Quick text</MonoLabel>
          <QuickTextChips
            options={['Running late', 'Need cover', 'Calling in sick']}
            onSelect={() => {}}
          />
        </div>

        <div className="flex flex-col gap-2.5">
          <MonoLabel>Buttons</MonoLabel>
          <div className="flex flex-wrap gap-2">
            <Button variant="primary">Primary</Button>
            <Button>Secondary</Button>
            <Button variant="outline">Outline</Button>
            <Button disabled>Disabled</Button>
          </div>
        </div>
      </div>
    </AppShell>
  );
}
