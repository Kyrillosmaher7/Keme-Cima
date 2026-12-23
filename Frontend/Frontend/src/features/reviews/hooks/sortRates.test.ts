import { describe, expect, it } from 'vitest';
import { REVIEW_SORT } from '@/core/constants';
import type { Rate } from '@/core/types/api';
import { sortRates } from './useReviews';

const r = (id: string, date: string, likes: number, dislikes = 0): Rate => ({ id, value: 5, review: null, likesCount: likes, dislikesCount: dislikes, userId: 'u', userName: 'n', digitalContentId: 'c', date });
const rates = [r('a', '2024-01-01', 1), r('b', '2025-01-01', 5, 4), r('c', '2023-01-01', 3)];

describe('sortRates', () => {
  it('newest', () => expect(sortRates(rates, REVIEW_SORT.NEWEST).map((x) => x.id)).toEqual(['b', 'a', 'c']));
  it('oldest', () => expect(sortRates(rates, REVIEW_SORT.OLDEST).map((x) => x.id)).toEqual(['c', 'a', 'b']));
  it('helpful uses likes minus dislikes', () => expect(sortRates(rates, REVIEW_SORT.HELPFUL).map((x) => x.id)).toEqual(['c', 'a', 'b']));
});
