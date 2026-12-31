/**
 * Client-side identifier and document-code generation for demo records.
 */

import type { Row } from './types';

/** Generate a short unique id with a readable prefix, e.g. uid('wo'). */

export const uid = (p = 'id') => `${p}-${Math.random().toString(36).slice(2, 9)}`;

/** Next sequential document code for a collection, e.g. WO-0019. */

export function nextCode(prefix: string, rows: Row[]) {
  return `${prefix}-${String(rows.length + 1).padStart(4, '0')}`;
}
