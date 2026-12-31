/**
 * Czernova ERP root component: store provider around the application shell. Demo data is fictional and labelled as such throughout the UI.
 */

import { AppShell } from './components/layout/AppShell';
import { StoreProvider } from './store';

export { NAV } from './components/layout/nav';

export default function App() {
  return (
    <StoreProvider>
      <AppShell />
    </StoreProvider>
  );
}
