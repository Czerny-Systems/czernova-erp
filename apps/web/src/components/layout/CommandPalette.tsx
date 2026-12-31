/**
 * Command palette (Ctrl/Cmd+K): fuzzy-jump to any module by name or group.
 */

import { useMemo, useState } from 'react';
import { ALL_NAV_ITEMS } from './nav';

interface CommandPaletteProps {
  open: boolean;
  onClose: () => void;
}

export function CommandPalette({ open, onClose }: CommandPaletteProps) {
  const [query, setQuery] = useState('');
  const matches = useMemo(
    () =>
      ALL_NAV_ITEMS.filter((x) =>
        `${x.label} ${x.group}`.toLowerCase().includes(query.toLowerCase()),
      ),
    [query],
  );
  if (!open) return null;
  const go = (route: string) => {
    location.hash = `#/${route}`;
    onClose();
  };
  return (
    <div className="overlay" onMouseDown={onClose}>
      <div
        className="glass modal palette"
        role="dialog"
        aria-label="Command palette"
        onMouseDown={(e) => e.stopPropagation()}
      >
        <input
          autoFocus
          aria-label="Command search"
          placeholder="Jump to a module…"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onKeyDown={(e) => {
            if (e.key === 'Enter' && matches[0]) go(matches[0].route);
          }}
        />
        {matches.slice(0, 12).map((m) => (
          <a key={m.route} href={`#/${m.route}`} onClick={onClose}>
            <span>{m.label}</span>
            <small className="muted">{m.group}</small>
          </a>
        ))}
        {matches.length === 0 && <div className="empty">No matching module.</div>}
      </div>
    </div>
  );
}
