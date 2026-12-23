import { afterEach, describe, expect, it, vi } from 'vitest';

describe('runtime env', () => {
  afterEach(() => { vi.resetModules(); delete (window as unknown as { __ENV__?: unknown }).__ENV__; });
  it('runtime values win over build values, and an empty API host is kept (same origin)', async () => {
    (window as unknown as { __ENV__: Record<string, string> }).__ENV__ = { VITE_API_HOST: '', VITE_API_PREFIX: 'EyeSceneAPI', VITE_FACEBOOK_APP_ID: '123' };
    const { ENV } = await import('./index');
    expect(ENV.API_HOST).toBe('');
    expect(ENV.FACEBOOK_APP_ID).toBe('123');
  });
  it('same-origin API host resolves relative image paths against the site origin', async () => {
    (window as unknown as { __ENV__: Record<string, string> }).__ENV__ = { VITE_API_HOST: '' };
    const { resolveImageUrl } = await import('../utilities/format');
    expect(resolveImageUrl('images/a.jpg')).toBe(`${window.location.origin}/images/a.jpg`);
  });
});
