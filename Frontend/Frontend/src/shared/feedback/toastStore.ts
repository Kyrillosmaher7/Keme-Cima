import { create } from 'zustand';

export type ToastKind = 'success' | 'error' | 'warning' | 'info';
export interface Toast { id: number; kind: ToastKind; messageKey: string; text?: string }

interface ToastState {
  toasts: Toast[];
  push: (t: Omit<Toast, 'id'>) => void;
  remove: (id: number) => void;
}
let seq = 0;
export const useToastStore = create<ToastState>((set, get) => ({
  toasts: [],
  push: (t) => {
    const id = ++seq;
    set({ toasts: [...get().toasts.slice(-3), { ...t, id }] });
    setTimeout(() => get().remove(id), 4500);
  },
  remove: (id) => set({ toasts: get().toasts.filter((x) => x.id !== id) }),
}));
export const notify = {
  success: (messageKey: string) => useToastStore.getState().push({ kind: 'success', messageKey }),
  info: (messageKey: string) => useToastStore.getState().push({ kind: 'info', messageKey }),
  warning: (messageKey: string) => useToastStore.getState().push({ kind: 'warning', messageKey }),
  error: (messageKey: string, text?: string) => useToastStore.getState().push({ kind: 'error', messageKey, text }),
};
