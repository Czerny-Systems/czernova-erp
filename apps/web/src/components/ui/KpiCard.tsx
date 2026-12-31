/**
 * Single headline metric: label, big value, optional sub-caption.
 */

export const KpiCard = ({ label, value, sub }: { label: string; value: string; sub?: string }) => (
  <div className="glass kpi">
    <span>{label}</span>
    <strong>{value}</strong>
    {sub && <small>{sub}</small>}
  </div>
);
