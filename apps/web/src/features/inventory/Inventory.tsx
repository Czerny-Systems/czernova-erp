/**
 * Item master with stock levels and computed ABC classification.
 */
import { useStore } from '../../store';
import { DataTable, EntityView, GlassCard } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { abcClassify, inventoryValue, lowStock } from '../../lib/inventory';
import { col, field, money, navigateTo, num, pctF } from '../shared';

export function Inventory() {
  const { data } = useStore();
  const abc = abcClassify(data.items);
  return (
    <EntityView
      title="Inventory"
      subtitle="Items, stock levels and ABC classification computed from annual usage value."
      collection="items"
      onRow={(r) => navigateTo(`item-detail?id=${r.id}`)}
      kpis={[
        { label: 'Inventory value', value: fmtCurrency(inventoryValue(data.items)) },
        { label: 'SKUs', value: String(data.items.length) },
        { label: 'Low stock', value: String(lowStock(data.items).length) },
        { label: 'A-class items', value: String(abc.filter((i) => i.abcClass === 'A').length) },
      ]}
      cols={[
        col('sku', 'SKU'),
        col('name', 'Name'),
        col('type', 'Type'),
        col('uom', 'UoM'),
        col('onHand', 'On hand', num),
        col('allocated', 'Allocated', num),
        col('reorderPoint', 'Reorder pt', num),
        col('unitCost', 'Unit cost', money),
        col('location', 'Location'),
        col('plant', 'Plant'),
        col('status', 'Status'),
      ]}
      fields={[
        field('sku', 'SKU'),
        field('name', 'Name'),
        field('type', 'Type', 'select', ['Raw', 'WIP', 'Finished', 'Service']),
        field('uom', 'UoM', 'select', ['EA', 'LB', 'FT', 'GAL', 'HR', 'BOX']),
        field('onHand', 'On hand', 'number'),
        field('allocated', 'Allocated', 'number'),
        field('safetyStock', 'Safety stock', 'number'),
        field('reorderPoint', 'Reorder point', 'number'),
        field('unitCost', 'Unit cost', 'number'),
        field('price', 'Price', 'number'),
        field('leadTimeDays', 'Lead time (days)', 'number'),
        field('location', 'Location'),
        field('plant', 'Plant', 'select', ['Derry Plant', 'Nashua Plant']),
        field('status', 'Status', 'select', ['Active', 'Low Stock', 'Obsolete']),
      ]}
    >
      <GlassCard title="ABC analysis (computed)">
        <DataTable
          rows={abc.slice(0, 12)}
          cols={[
            col('sku', 'SKU'),
            col('name', 'Name'),
            col('annualValue', 'Annual value', money),
            col('cumulativePct', 'Cumulative %', pctF),
            col('abcClass', 'Class'),
          ]}
        />
      </GlassCard>
    </EntityView>
  );
}
