/**
 * Liquid-glass card container with an optional title and header action.
 */
import type React from 'react';

export const GlassCard = ({
  title,
  children,
  action,
}: {
  title?: string;
  children: React.ReactNode;
  action?: React.ReactNode;
}) => (
  <section className="glass card">
    {title && (
      <div className="card-head">
        <h2>{title}</h2>
        {action}
      </div>
    )}
    {children}
  </section>
);
