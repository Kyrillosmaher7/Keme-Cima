import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeEach, describe, expect, it } from 'vitest';
import { sessionFromToken, useAuthStore } from '@/core/auth/authStore';
import { GuestRoute, ProtectedRoute } from './guards';

const tree = (start: string) => (
  <MemoryRouter initialEntries={[start]}>
    <Routes>
      <Route element={<GuestRoute />}><Route path="/login" element={<p>login</p>} /></Route>
      <Route element={<ProtectedRoute />}><Route path="/profile" element={<p>profile</p>} /></Route>
      <Route path="/" element={<p>home</p>} />
    </Routes>
  </MemoryRouter>
);
const token = `${btoa('{}')}.${btoa(JSON.stringify({ sub: 'u', exp: 4102444800 }))}.s`;

describe('route guards', () => {
  beforeEach(() => { sessionStorage.clear(); useAuthStore.getState().clear(); });
  it('sends guests away from protected routes', () => { render(tree('/profile')); expect(screen.getByText('login')).toBeInTheDocument(); });
  it('lets authenticated users in and keeps them out of guest routes', () => {
    useAuthStore.getState().setSession(sessionFromToken(token), false);
    render(tree('/profile')); expect(screen.getByText('profile')).toBeInTheDocument();
  });
  it('redirects signed-in users from /login', () => {
    useAuthStore.getState().setSession(sessionFromToken(token), false);
    render(tree('/login')); expect(screen.getByText('home')).toBeInTheDocument();
  });
});
