import { describe, expect, it } from 'vitest';
import { extractTokens } from './tokens';

describe('extractTokens', () => {
  it('reads the real login payload (refreshToken is an object)', () => {
    const t = extractTokens({ accessToken: 'a.b.c', refreshToken: { userName: 'u', tokenString: 'rt-1', expireAt: '2026-11-15T08:57:00.8490775Z' } });
    expect(t.access).toBe('a.b.c');
    expect(t.refresh).toBe('rt-1');
    expect(t.refreshExpiresAt).toBe(Date.parse('2026-11-15T08:57:00.8490775Z'));
  });
  it('still accepts flat and bare-string payloads', () => {
    expect(extractTokens({ token: 'a.b.c', refreshToken: 'r' })).toMatchObject({ access: 'a.b.c', refresh: 'r' });
    expect(extractTokens('a.b.c').access).toBe('a.b.c');
    expect(extractTokens(null)).toEqual({});
  });
});
