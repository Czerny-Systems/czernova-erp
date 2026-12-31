/**
 * Demo onboarding wizard; nothing is submitted.
 */
import { useState } from 'react';
import { GlassCard, PageHeader } from '../../components/ui';
import { navigateTo } from '../shared';

export function Onboarding() {
  const [step, setStep] = useState(0);
  const steps = [
    'Company & plants',
    'Import items & BOMs',
    'Suppliers & customers',
    'Users & roles',
    'Go-live checklist',
  ];
  return (
    <div className="view">
      <PageHeader title="Onboarding" subtitle="Demo setup wizard — nothing is submitted." />
      <GlassCard>
        <div className="progress">
          <i style={{ width: `${((step + 1) / steps.length) * 100}%` }} />
        </div>
        <h2>
          {step + 1}. {steps[step]}
        </h2>
        <p className="muted">
          {
            [
              'Confirm plants: Derry Plant and Nashua Plant (demo).',
              'Load items, locations and multi-level BOMs, then run MRP.',
              'Add trading partners and credit terms.',
              'Assign least-privilege roles per plant.',
              'Validate balances, open orders and quality holds before go-live.',
            ][step]
          }
        </p>
        <p style={{ display: 'flex', gap: 8 }}>
          <button className="btn" disabled={step === 0} onClick={() => setStep(step - 1)}>
            Back
          </button>
          {step < steps.length - 1 ? (
            <button className="btn primary" onClick={() => setStep(step + 1)}>
              Next
            </button>
          ) : (
            <button className="btn primary" onClick={() => navigateTo('dashboard')}>
              Open dashboard
            </button>
          )}
        </p>
      </GlassCard>
    </div>
  );
}
