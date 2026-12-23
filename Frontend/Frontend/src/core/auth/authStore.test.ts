import { beforeEach, describe, expect, it } from 'vitest';
import { sessionFromToken, useAuthStore } from './authStore';

const b64 = (o: object) => btoa(JSON.stringify(o)).replace(/=+$/, '');
const jwt = (claims: object) => `${b64({ alg: 'none' })}.${b64(claims)}.sig`;

describe('auth session', () => {
  beforeEach(() => { localStorage.clear(); sessionStorage.clear(); useAuthStore.getState().clear(); });
  it('reads identity from JWT claims', () => {
    const s = sessionFromToken(jwt({ sub: 'u1', unique_name: 'amr', exp: 4102444800 }));
    expect(s.user).toMatchObject({ id: 'u1', userName: 'amr' });
    expect(s.expiresAt).toBe(4102444800 * 1000);
  });
  it('stores in sessionStorage unless remembered', () => {
    useAuthStore.getState().setSession(sessionFromToken(jwt({ sub: 'u1' })), false);
    expect(sessionStorage.getItem('keme.session')).toBeTruthy();
    expect(localStorage.getItem('keme.session')).toBeNull();
    useAuthStore.getState().setSession(sessionFromToken(jwt({ sub: 'u1' })), true);
    expect(localStorage.getItem('keme.session')).toBeTruthy();
  });
  it('clears everywhere on logout', () => {
    useAuthStore.getState().setSession(sessionFromToken(jwt({ sub: 'u1' })), true);
    useAuthStore.getState().clear();
    expect(localStorage.getItem('keme.session')).toBeNull();
    expect(useAuthStore.getState().session).toBeNull();
  });
});
