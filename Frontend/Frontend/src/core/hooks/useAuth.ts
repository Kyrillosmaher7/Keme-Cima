import { useAuthStore } from '../auth/authStore';
export function useAuth() {
  const session = useAuthStore((s) => s.session);
  const authed = !!session;
  return { session, user: session?.user ?? null, isAuthenticated: authed };
}
