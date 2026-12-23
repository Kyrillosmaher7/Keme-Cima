import { describe, expect, it } from 'vitest';
import { yearsInRange } from './productionsApi';

describe('yearsInRange', () => {
  it('lists each year inclusively', () => expect(yearsInRange(2003, 2005, 2000, 2026)).toEqual([2003, 2004, 2005]));
  it('clamps to the catalogue window', () => {
    expect(yearsInRange(1990, 2002, 2000, 2026)).toEqual([2000, 2001, 2002]);
    expect(yearsInRange(2025, null, 2000, 2026)).toEqual([2025, 2026]);
    expect(yearsInRange(null, 2001, 2000, 2026)).toEqual([2000, 2001]);
  });
  it('returns nothing for an empty window', () => expect(yearsInRange(1980, 1999, 2000, 2026)).toEqual([]));
});
