import { create } from 'zustand';
import { createJSONStorage, persist } from 'zustand/middleware';
import type { ContentMatch } from '@/core/utilities/content';

export interface TutMessage {
  id: string;
  role: 'user' | 'tut';
  /** Free text typed by the user. */
  text?: string;
  /** i18n key + params for TUT's own lines, so they follow the interface language. */
  textKey?: string;
  params?: Record<string, string | number>;
  results?: ContentMatch[];
  status?: 'pending' | 'done' | 'error';
  /** Query to repeat when an error offers "Try again". */
  retryQuery?: string;
  /** Set when the results are "more like this". */
  similarTo?: { id: string; title: string };
}

const MAX_MESSAGES = 24;
interface TutState {
  messages: TutMessage[];
  add: (m: TutMessage) => void;
  patch: (id: string, p: Partial<TutMessage>) => void;
  clear: () => void;
}

/** Conversation lives for the browser session (sessionStorage), never on the server. */
export const useTutStore = create<TutState>()(
  persist(
    (set) => ({
      messages: [],
      add: (m) => set((s) => ({ messages: [...s.messages, m].slice(-MAX_MESSAGES) })),
      patch: (id, p) => set((s) => ({ messages: s.messages.map((m) => (m.id === id ? { ...m, ...p } : m)) })),
      clear: () => set({ messages: [] }),
    }),
    {
      name: 'keme.tut',
      storage: createJSONStorage(() => sessionStorage),
      // A request that was in flight when the page closed can never finish: turn it into a retryable error.
      onRehydrateStorage: () => (state) => {
        state?.messages.forEach((m) => { if (m.status === 'pending') { m.status = 'error'; m.textKey = 'tut.error'; } });
      },
    },
  ),
);
