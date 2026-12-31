/**
 * Skills matrix with certification expiry.
 */
import { EntityView } from '../../components/ui';
import { col, date, field, num } from '../shared';

export const Skills = () => (
  <EntityView
    title="Skills Matrix"
    collection="skills"
    cols={[
      col('employee', 'Employee'),
      col('skill', 'Skill'),
      col('level', 'Level (1-5)', num),
      col('certified', 'Certified'),
      col('expiry', 'Expiry', date),
    ]}
    fields={[
      field('employee', 'Employee'),
      field('skill', 'Skill'),
      field('level', 'Level', 'number'),
      field('certified', 'Certified', 'checkbox'),
      field('expiry', 'Expiry', 'date'),
    ]}
  />
);
