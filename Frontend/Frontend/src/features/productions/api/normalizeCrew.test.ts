import { describe, expect, it } from 'vitest';
import type { CrewMember } from '@/core/types/api';
import { resolveImageUrl } from '@/core/utilities/format';
import { normalizeCrew } from './productionsApi';

const m = (o: Partial<CrewMember>): CrewMember => ({ id: 'c1', firstName: 'Omar', middleName: null, lastName: 'Sharif', image: null, role: 'Actor', roleName: null, displayName: 0, ...o });

describe('normalizeCrew', () => {
  it('maps CrewMember to a credit, keeping the image', () => {
    expect(normalizeCrew([m({ image: '/images/o.jpg', roleName: 'Lead actor' })])).toEqual([{ celebrityId: 'c1', celebrityName: 'Omar Sharif', role: 'Lead actor', imageUrl: '/images/o.jpg' }]);
  });
  it('falls back to role and tolerates empty values', () => {
    expect(normalizeCrew([m({ image: '  ' })])[0]).toMatchObject({ role: 'Actor', imageUrl: null });
    expect(normalizeCrew(undefined)).toEqual([]);
  });
});

describe('resolveImageUrl', () => {
  it('keeps absolute and data URLs', () => {
    expect(resolveImageUrl('https://x.com/a.jpg')).toBe('https://x.com/a.jpg');
    expect(resolveImageUrl('data:image/png;base64,AA')).toBe('data:image/png;base64,AA');
  });
  it('resolves relative paths against the API host', () => {
    expect(resolveImageUrl('/images/a.jpg')).toBe('https://localhost:5001/images/a.jpg');
    expect(resolveImageUrl('images\\a.jpg')).toBe('https://localhost:5001/images/a.jpg');
    expect(resolveImageUrl('')).toBeNull();
  });
});
