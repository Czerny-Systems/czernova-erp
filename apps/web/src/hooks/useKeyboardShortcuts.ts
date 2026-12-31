/**
 * Global keyboard shortcuts: Ctrl/Cmd+K command palette, Esc closes it, '?' opens help, and g-chords jump between modules (g then d/i/m/w/s).
 */

import { useEffect } from 'react';

const GO_TO: Record<string, string> = {
  d: 'dashboard',
  i: 'inventory',
  m: 'mrp',
  w: 'work-orders',
  s: 'sales-orders',
};

export function useKeyboardShortcuts(onTogglePalette: () => void, onClosePalette: () => void) {
  useEffect(() => {
    let gPending = false;
    const onKey = (e: KeyboardEvent) => {
      const tag = (e.target as HTMLElement)?.tagName;
      const typing = ['INPUT', 'SELECT', 'TEXTAREA'].includes(tag);
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault();
        onTogglePalette();
      }
      if (e.key === 'Escape') onClosePalette();
      if (typing) return;
      if (e.key === '?') location.hash = '#/help';
      if (gPending) {
        if (GO_TO[e.key]) location.hash = `#/${GO_TO[e.key]}`;
        gPending = false;
      } else if (e.key === 'g') {
        gPending = true;
      }
    };
    addEventListener('keydown', onKey);
    return () => removeEventListener('keydown', onKey);
  }, [onTogglePalette, onClosePalette]);
}
