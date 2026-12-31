/**
 * Workspace settings (demo-local).
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { GlassCard, PageHeader, Toggle } from '../../components/ui';
import { DEMO_COMPANY } from '../../config/product';

export function Settings() {
  const [demo, setDemo] = useState(true);
  const [email, setEmail] = useState(false);
  const { notify } = useStore();
  return (
    <div className="view">
      <PageHeader title="Settings" />
      <GlassCard title="Workspace">
        <div style={{ display: 'grid', gap: 14 }}>
          <label className="field">
            <span>Company (demo)</span>
            <input defaultValue={DEMO_COMPANY} />
          </label>
          <label className="field">
            <span>Default plant</span>
            <select>
              <option>Derry Plant</option>
              <option>Nashua Plant</option>
            </select>
          </label>
          <label className="field">
            <span>Currency</span>
            <select>
              <option>USD</option>
            </select>
          </label>
          <Toggle label="Demo data mode (seeded demo dataset)" value={demo} onChange={setDemo} />
          <Toggle label="Email notifications" value={email} onChange={setEmail} />
          <div>
            <button className="btn primary" onClick={() => notify('Settings saved locally (demo)')}>
              Save settings
            </button>
          </div>
        </div>
      </GlassCard>
    </div>
  );
}
