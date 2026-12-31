/**
 * Shared view helpers: column/field builders, format-kind constants and hash navigation, so every feature view declares tables the same way.
 */

import type { Col, Field } from '../components/ui';

/** Build a DataTable column definition. */
export const col = (key: string, label: string, format?: string): Col => ({ key, label, format });

/** Build a form field definition; code/sku/name/title are required by default. */
export const field = (
  key: string,
  label: string,
  type?: Field['type'],
  options?: string[],
): Field => ({
  key,
  label,
  type,
  options,
  required: ['code', 'sku', 'name', 'title'].includes(key),
});

/** Format kinds understood by lib/format, named for terse column definitions. */
export const money = 'currency';
export const num = 'number';
export const pctF = 'percent';
export const date = 'date';

/** Navigate by setting the hash route, e.g. navigateTo('inventory'). */
export const navigateTo = (route: string): void => {
  location.hash = `#/${route}`;
};
