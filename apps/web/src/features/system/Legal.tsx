/**
 * Legal and honesty notes for the demo.
 */
import { GlassCard, PageHeader } from '../../components/ui';
import { COMPANY_URL, DEMO_COMPANY, PRODUCT_NAME } from '../../config/product';

export function Legal() {
  return (
    <div className="view">
      <PageHeader title="Legal & Honesty" />
      <GlassCard>
        <p>
          {PRODUCT_NAME} by Czerny Systems — <a href={COMPANY_URL}>{COMPANY_URL}</a>
        </p>
        <p>
          This is a demonstration with fictional data for {DEMO_COMPANY}. It is not certified for
          regulated production use; operator validation is required before any real deployment. KPIs
          are computed from the demo dataset, not from real customers. No third-party ERP
          trademarks, UI, or copy are used.
        </p>
      </GlassCard>
    </div>
  );
}
