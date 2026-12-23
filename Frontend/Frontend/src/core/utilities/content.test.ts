import { describe, expect, it } from 'vitest';
import { normalizeContentList } from './content';

const item = (id: string, extra = {}) => ({ id, title: `T${id}`, releaseYear: 2020, rate: 4, ratesCount: 3, images: [], genres: [], ...extra });

describe('normalizeContentList', () => {
  it('reads a plain array, paginated and wrapped shapes', () => {
    expect(normalizeContentList([item('1'), item('2')]).map((x) => x.id)).toEqual(['1', '2']);
    expect(normalizeContentList({ data: [item('1')], totalPages: 1 }).map((x) => x.id)).toEqual(['1']);
    expect(normalizeContentList({ items: [item('3')] }).map((x) => x.id)).toEqual(['3']);
  });
  it('unwraps rows with a score into a percentage', () => {
    const [a, b] = normalizeContentList([{ digitalContent: item('1'), score: 0.874 }, { ...item('2'), similarity: 62 }]);
    expect(a.matchPercent).toBe(87);
    expect(b.matchPercent).toBe(62);
  });
  it('drops junk and duplicates', () => {
    expect(normalizeContentList([null, 5, { id: 'x' }, item('1'), item('1')])).toHaveLength(1);
    expect(normalizeContentList(undefined)).toEqual([]);
    expect(normalizeContentList('')).toEqual([]);
  });
});
