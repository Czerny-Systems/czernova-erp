/**
 * Column and field definitions shared by DataTable, FormField and EntityView.
 */

/** One DataTable column. format is a lib/format kind: currency | number | percent | date. */
export interface Col {
  key: string;
  label: string;
  format?: string;
}

/** One form field in an EntityView create/edit modal. */
export interface Field {
  key: string;
  label: string;
  type?: 'text' | 'number' | 'date' | 'select' | 'checkbox';
  options?: string[];
  required?: boolean;
}
