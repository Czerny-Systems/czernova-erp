/**
 * Primary sidebar: brand block plus grouped module navigation.
 */

import { DEMO_COMPANY, PRODUCT_NAME } from '../../config/product';
import { NAV } from './nav';

interface SidebarProps {
  /** Current hash route path, for the active link highlight. */
  path: string;
  /** Unread notification count shown as a badge. */
  unread: number;
  /** Mobile drawer open state. */
  open: boolean;
  onNavigate: () => void;
}

export function Sidebar({ path, unread, open, onNavigate }: SidebarProps) {
  return (
    <aside className={`sidebar ${open ? 'open' : ''}`} aria-label="Primary">
      <div className="brand">
        <strong>{PRODUCT_NAME}</strong>
        <small>by Czerny Systems · {DEMO_COMPANY} (demo)</small>
      </div>
      {NAV.map((group) => (
        <nav className="nav-group" key={group.group}>
          <h3>{group.group}</h3>
          {group.items.map(({ route, label }) => (
            <a
              key={route}
              href={`#/${route}`}
              onClick={onNavigate}
              className={`nav-link ${path === route ? 'active' : ''}`}
            >
              {label}
              {route === 'notifications' && unread > 0 && (
                <span className="pill warn">{unread}</span>
              )}
            </a>
          ))}
        </nav>
      ))}
    </aside>
  );
}
