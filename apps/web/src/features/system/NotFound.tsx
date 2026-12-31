/**
 * 404 view for unknown hash routes.
 */
import { PageHeader } from '../../components/ui';
import { navigateTo } from '../shared';

export const NotFound = () => (
  <div className="view">
    <PageHeader title="404 — Page not found" subtitle="That route does not exist in this demo." />
    <button className="btn primary" onClick={() => navigateTo('dashboard')}>
      Go to dashboard
    </button>
  </div>
);
