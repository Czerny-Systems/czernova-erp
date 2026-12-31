/**
 * Application shell: sidebar, topbar, routed content, footer and the command palette. Owns palette/menu/search state and the API health probe.
 */

import { useCallback, useEffect, useState } from 'react';
import { COMPANY_URL, DEMO_COMPANY, PRODUCT_NAME } from '../../config/product';
import { useHashRoute } from '../../hooks/useHashRoute';
import { useKeyboardShortcuts } from '../../hooks/useKeyboardShortcuts';
import { renderRoute } from '../../routes';
import { checkHealth } from '../../services/health';
import { useStore } from '../../store';
import { CommandPalette } from './CommandPalette';
import { Sidebar } from './Sidebar';
import { Topbar } from './Topbar';

export function AppShell() {
  const { path, params } = useHashRoute();
  const [paletteOpen, setPaletteOpen] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);
  const [query, setQuery] = useState('');
  const { data, apiOnline, setApiOnline } = useStore();
  const unread = data.notifications.filter((n) => !n.read).length;

  useEffect(() => {
    checkHealth().then((r) => setApiOnline(r.online));
    // Health is probed once on load; the badge then reflects API reachability.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const togglePalette = useCallback(() => setPaletteOpen((p) => !p), []);
  const closePalette = useCallback(() => setPaletteOpen(false), []);
  useKeyboardShortcuts(togglePalette, closePalette);

  return (
    <div className="layout">
      <Sidebar path={path} unread={unread} open={menuOpen} onNavigate={() => setMenuOpen(false)} />
      <div className="main">
        <Topbar
          query={query}
          onQueryChange={setQuery}
          onSearch={() => {
            location.hash = `#/search?q=${encodeURIComponent(query)}`;
          }}
          onToggleMenu={() => setMenuOpen(!menuOpen)}
          onOpenPalette={() => setPaletteOpen(true)}
          unread={unread}
          apiOnline={apiOnline}
        />
        <main className="content">{renderRoute(path, params)}</main>
        <footer className="footer">
          {PRODUCT_NAME} demo — fictional data for {DEMO_COMPANY}. Not certified for regulated
          production; operator validation required. <a href={COMPANY_URL}>{COMPANY_URL}</a>
        </footer>
      </div>
      <CommandPalette open={paletteOpen} onClose={closePalette} />
    </div>
  );
}
