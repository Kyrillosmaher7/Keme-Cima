export interface ApiResponse<T> {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string | null;
  errors: string[];
  errorsBag: Record<string, string[]>;
  data: T;
}

export interface PaginatedResult<T> {
  data: T[];
  currentPage: number;
  totalPages: number;
  totalCount: number;
  meta: unknown;
  pageSize: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
  messages: string[];
  succeeded: boolean;
}

export interface Genre { id: number; name: string; posterUrl: string }
export interface ImageDto { id: string; ownerId: string; url: string; isPrimary: boolean }

export interface DigitalContent {
  id: string;
  title: string;
  shortDescription: string;
  countryOfOrigin: number;
  durationByMinutes: number;
  releaseYear: number;
  rate: number;
  ratesCount: number;
  uploadingDate: string;
  type: string;
  genres: Genre[];
  images: ImageDto[];
}
export type Movie = DigitalContent & { revenues: number | null };
export type Series = DigitalContent & { seasonsCount: number; episodesCount: number };
export type Documentary = DigitalContent;

export interface Rate {
  id: string; value: number; review: string | null;
  likesCount: number; dislikesCount: number;
  userId: string; userName: string; digitalContentId: string; date: string;
}
export interface Award {
  id: string; name: string; posterUrl: string; awardedDate: string; category: string; organization: string;
}
export interface Celebrity {
  id: string; firstName: string; middleName: string | null; lastName: string | null;
  bio: string | null; birthDate: string; deathDate: string | null;
  nationality: string; sex: number; images: ImageDto[];
}
export interface Episode {
  id: string; images: ImageDto[]; title: string; shortDescription: string;
  durationByMinutes: number; season: number; episodeNumber: number; seriesId: string;
}
export interface User {
  id: string; firstName: string; lastName: string; userName: string;
  email: string; nationality: number; phoneNumber: string; age: number;
  ratesCount: number; watchListCount: number; watchedHistoryCount: number; favoritesCount: number;
  isWatchedHistoryPublic: boolean; isWatchListPublic: boolean; isRatingsPublic: boolean; isFavoritesPublic: boolean;
}
export interface PrivacySettings { isWatchedHistoryPublic: boolean; isWatchListPublic: boolean; isRatingsPublic: boolean; isFavoritesPublic: boolean }
export interface Role { id: string; name: string; departmentId: string }
export interface Department { id: string; name: string; roles: Role[] }
export interface CelebrityWork {
  id: string; digitalContentId: string; digitalContentTitle: string; workRate: number;
  posterUrl: string | null; celebirtyId: string; role: string;
}
/** Raw `CrewMember` from `GET /DigitalContents/{Id}/crew-and-cast`. */
export interface CrewMember {
  id: string; firstName: string; middleName: string | null; lastName: string | null;
  image: string | null; role: string; roleName: string | null; displayName: number;
}
/** UI shape built from CrewMember. */
export interface ProductionCredit { celebrityId: string; celebrityName: string; role: string; imageUrl: string | null }
