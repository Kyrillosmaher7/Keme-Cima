import { create } from 'zustand';

interface ConfirmRequest { titleKey: string; messageKey: string; confirmKey?: string; destructive?: boolean; resolve: (v: boolean) => void }
interface ConfirmState { request: ConfirmRequest | null; ask: (r: Omit<ConfirmRequest, 'resolve'>) => Promise<boolean>; close: (v: boolean) => void }

export const useConfirmStore = create<ConfirmState>((set, get) => ({
  request: null,
  ask: (r) => new Promise<boolean>((resolve) => set({ request: { ...r, resolve } })),
  close: (v) => { get().request?.resolve(v); set({ request: null }); },
}));
export const confirmAction = (r: Omit<ConfirmRequest, 'resolve'>) => useConfirmStore.getState().ask(r);
