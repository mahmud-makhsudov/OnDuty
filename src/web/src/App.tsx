import { Navigate, Route, Routes, useParams, useSearchParams } from 'react-router';
import { NotFoundPage } from './NotFoundPage';
import { RequireSignIn } from './features/auth/RequireSignIn';
import { SignInPage } from './features/auth/SignInPage';
import { useAccount } from './features/auth/useAccount';
import { HomePage } from './features/duty/HomePage';
import { RestaurantsPage } from './features/restaurants/RestaurantsPage';
import { SchedulePage } from './features/schedule/SchedulePage';
import { isDate } from './lib/dates';

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/sign-in" replace />} />
      <Route path="/sign-in" element={<SignInPage />} />
      <Route element={<RequireSignIn />}>
        <Route path="/restaurants" element={<RestaurantsRoute />} />
        <Route path="/r/:slug" element={<HomeRoute />} />
        <Route path="/r/:slug/schedule" element={<ScheduleRoute />} />
      </Route>
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}

function RestaurantsRoute() {
  const account = useAccount();

  return <RestaurantsPage account={account} />;
}

function HomeRoute() {
  const { slug = '' } = useParams();
  const account = useAccount();

  return <HomePage slug={slug} account={account} />;
}

function ScheduleRoute() {
  const { slug = '' } = useParams();
  const [searchParams] = useSearchParams();
  const account = useAccount();
  const week = searchParams.get('week') ?? '';

  return <SchedulePage slug={slug} week={isDate(week) ? week : undefined} account={account} />;
}
