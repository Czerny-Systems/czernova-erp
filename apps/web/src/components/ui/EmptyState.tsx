/**
 * Placeholder shown when a table or list has no matching records.
 */

export const EmptyState = ({ msg = 'No records match.' }: { msg?: string }) => (
  <div className="empty" role="status">
    {msg}
  </div>
);
