/**
 * Global search results across every demo collection.
 */
import { useMemo } from 'react';
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { filterRows } from '../../lib/table';
import { col } from '../shared';

export function SearchResults({ q }: { q: string }) {
  const { data } = useStore();
  const hits = useMemo(() => {
    const out: any[] = [];
    Object.entries(data).forEach(([coll, rows]) =>
      filterRows(rows, q)
        .slice(0, 5)
        .forEach((r) =>
          out.push({
            id: coll + r.id,
            entity: coll,
            label: r.code || r.sku || r.name || r.title || r.id,
            detail: r.name || r.description || r.company || '',
            route: coll,
          }),
        ),
    );
    return out;
  }, [data, q]);
  return (
    <div className="view">
      <PageHeader
        title={`Search: “${q}”`}
        subtitle={`${hits.length} demo results across modules.`}
      />
      <GlassCard>
        <DataTable
          rows={hits}
          cols={[col('entity', 'Module'), col('label', 'Ref'), col('detail', 'Detail')]}
        />
      </GlassCard>
    </div>
  );
}
