import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';

export function ProtectedRoute() {
  const { isAuthenticated } = useAuth();
  const loc = useLocation();
  return isAuthenticated ? <Outlet /> : <Navigate to={ROUTES.LOGIN} replace state={{ from: loc.pathname + loc.search }} />;
}
export function GuestRoute() {
  const { isAuthenticated } = useAuth();
  return isAuthenticated ? <Navigate to={ROUTES.HOME} replace /> : <Outlet />;
}
