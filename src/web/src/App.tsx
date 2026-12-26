import { Route, Routes, useParams } from 'react-router';
import { NotFoundPage } from './NotFoundPage';
import { HomePage } from './features/duty/HomePage';

export default function App() {
  return (
    <Routes>
      <Route path="/r/:slug" element={<HomeRoute />} />
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}

function HomeRoute() {
  const { slug = '' } = useParams();

  return <HomePage slug={slug} />;
}
