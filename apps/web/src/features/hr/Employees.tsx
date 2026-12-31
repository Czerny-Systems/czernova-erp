/**
 * Employee roster with headcount by department.
 */
import { useStore } from '../../store';
import { EntityView, GlassCard } from '../../components/ui';
import { BarChart } from '../../components/charts';
import { groupCount } from '../../lib/table';
import { col, field, money } from '../shared';

export const Employees = () => {
  const { data } = useStore();
  return (
    <EntityView
      title="Employees"
      collection="employees"
      kpis={[
        { label: 'Headcount', value: String(data.employees.length) },
        {
          label: 'Departments',
          value: String(new Set(data.employees.map((e) => e.department)).size),
        },
      ]}
      cols={[
        col('code', 'Code'),
        col('name', 'Name'),
        col('department', 'Department'),
        col('role', 'Role'),
        col('shift', 'Shift'),
        col('plant', 'Plant'),
        col('status', 'Status'),
        col('rate', 'Rate/hr', money),
      ]}
      fields={[
        field('code', 'Code'),
        field('name', 'Name'),
        field('department', 'Department'),
        field('role', 'Role'),
        field('shift', 'Shift', 'select', ['1st', '2nd', '3rd']),
        field('plant', 'Plant', 'select', ['Derry Plant', 'Nashua Plant']),
        field('status', 'Status', 'select', ['Active', 'On Leave', 'Inactive']),
        field('hireDate', 'Hire date', 'date'),
        field('rate', 'Rate', 'number'),
      ]}
    >
      <GlassCard title="Headcount by department">
        <BarChart data={groupCount(data.employees, 'department')} />
      </GlassCard>
    </EntityView>
  );
};
