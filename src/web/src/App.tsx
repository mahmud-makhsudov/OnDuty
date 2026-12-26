import { Route, Routes, useParams, useSearchParams } from 'react-router';
import { NotFoundPage } from './NotFoundPage';
import { HomePage } from './features/duty/HomePage';
import { SchedulePage } from './features/schedule/SchedulePage';
import { isDate } from './lib/dates';

export default function App() {
  return (
    <Routes>
      <Route path="/r/:slug" element={<HomeRoute />} />
      <Route path="/r/:slug/schedule" element={<ScheduleRoute />} />
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}

function HomeRoute() {
  const { slug = '' } = useParams();

  return <HomePage slug={slug} />;
}

function ScheduleRoute() {
  const { slug = '' } = useParams();
  const [searchParams] = useSearchParams();
  const week = searchParams.get('week') ?? '';

  return <SchedulePage slug={slug} week={isDate(week) ? week : undefined} />;
}
