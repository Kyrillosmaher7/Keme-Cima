import { describe, expect, it } from 'vitest';
import { redact } from './logger';

describe('redact', () => {
  it('masks sensitive keys at any depth', () => {
    expect(redact({ password: 'p', nested: { accessToken: 't', ok: 1 }, list: [{ code: '123456' }] })).toEqual({
      password: '[REDACTED]', nested: { accessToken: '[REDACTED]', ok: 1 }, list: [{ code: '[REDACTED]' }],
    });
  });
});
