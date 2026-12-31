/**
 * Top bar: mobile menu button, global search, demo/API status badge, command-palette trigger and the notification bell.
 */

import { SearchInput } from '../ui/SearchInput';

interface TopbarProps {
  query: string;
  onQueryChange: (query: string) => void;
  onSearch: () => void;
  onToggleMenu: () => void;
  onOpenPalette: () => void;
  unread: number;
  apiOnline: boolean | null;
}

export function Topbar({
  query,
  onQueryChange,
  onSearch,
  onToggleMenu,
  onOpenPalette,
  unread,
  apiOnline,
}: TopbarProps) {
  return (
    <header className="topbar">
      <button className="btn ghost menu-btn" aria-label="Open menu" onClick={onToggleMenu}>
        ☰
      </button>
      <form
        className="search"
        onSubmit={(e) => {
          e.preventDefault();
          onSearch();
        }}
      >
        <SearchInput
          label="Global search"
          placeholder="Search items, orders, customers… (Enter)"
          value={query}
          onChange={onQueryChange}
        />
      </form>
      <span className="demo-badge">
        {apiOnline ? 'Demo data · API connected' : 'Demo data (API offline)'}
      </span>
      <button className="btn ghost" onClick={onOpenPalette} aria-label="Command palette">
        ⌘K
      </button>
      <a
        className="btn ghost"
        href="#/notifications"
        aria-label={`Notifications, ${unread} unread`}
      >
        🔔{unread > 0 ? ` ${unread}` : ''}
      </a>
    </header>
  );
}
