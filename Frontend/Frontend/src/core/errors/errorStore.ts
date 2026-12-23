import { create } from 'zustand';
import type { AppError } from './AppError';

interface ErrorState {
  current: AppError | null;
  lastKey: string | null;
  lastAt: number;
  retry: (() => void) | null;
  show: (error: AppError, retry?: () => void) => void;
  dismiss: () => void;
}

const DEDUPE_MS = 4000;
const keyOf = (e: AppError) => `${e.code}:${e.status ?? ''}:${e.message}`;

/** Global error dialog state. Identical errors within DEDUPE_MS are suppressed. */
export const useErrorStore = create<ErrorState>((set, get) => ({
  current: null, lastKey: null, lastAt: 0, retry: null,
  show: (error, retry) => {
    const k = keyOf(error);
    const s = get();
    if (s.lastKey === k && Date.now() - s.lastAt < DEDUPE_MS) return;
    set({ current: error, lastKey: k, lastAt: Date.now(), retry: retry ?? null });
  },
  dismiss: () => set({ current: null, retry: null }),
}));
