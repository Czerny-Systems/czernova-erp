/**
 * Attendance and shift records.
 */
import { EntityView } from '../../components/ui';
import { col, date, field, num } from '../shared';

export const Attendance = () => (
  <EntityView
    title="Attendance & Shifts"
    collection="attendance"
    cols={[
      col('employee', 'Employee'),
      col('date', 'Date', date),
      col('shift', 'Shift'),
      col('hours', 'Hours', num),
      col('overtime', 'Overtime', num),
      col('status', 'Status'),
    ]}
    fields={[
      field('employee', 'Employee'),
      field('date', 'Date', 'date'),
      field('shift', 'Shift', 'select', ['1st', '2nd', '3rd']),
      field('hours', 'Hours', 'number'),
      field('overtime', 'Overtime', 'number'),
      field('status', 'Status', 'select', ['Present', 'Late', 'Absent']),
    ]}
  />
);
