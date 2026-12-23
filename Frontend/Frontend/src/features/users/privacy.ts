import type { User } from '@/core/types/api';

export const LIST_KINDS = ['favorites', 'ratings', 'watchlist', 'watched'] as const;
export type ListKind = (typeof LIST_KINDS)[number];

const FLAG = { favorites: 'isFavoritesPublic', ratings: 'isRatingsPublic', watchlist: 'isWatchListPublic', watched: 'isWatchedHistoryPublic' } as const;
const COUNT = { favorites: 'favoritesCount', ratings: 'ratesCount', watchlist: 'watchListCount', watched: 'watchedHistoryCount' } as const;

type Privacy = Partial<Pick<User, (typeof FLAG)[ListKind]>>;
/** A list is visible to others only when the owner's flag is explicitly true (missing flag = private). */
export const isListPublic = (u: Privacy, kind: ListKind) => u[FLAG[kind]] === true;
export const countFor = (u: Partial<Pick<User, (typeof COUNT)[ListKind]>>, kind: ListKind) => u[COUNT[kind]] ?? 0;
export const privacyFlagKey = (kind: ListKind) => FLAG[kind];
