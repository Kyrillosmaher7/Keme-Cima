import { useTutStore } from '../store/tutStore';
import type { TutMood } from '../components/TutAvatar';

export function useTutMood(): TutMood {
  return useTutStore((s) => (s.messages.some((m) => m.status === 'pending') ? 'thinking' : 'idle'));
}
