/**
 * Store shape and React context: demo collections plus CRUD and toast actions.
 */

import { createContext, useContext } from 'react';
import type { Row } from '../lib/types';

export interface Store {
  /** Demo collections keyed by name (items, workOrders, ...). */
  data: Record<string, Row[]>;
  add: (collection: string, row: Row) => void;
  update: (collection: string, id: string, row: Row) => void;
  remove: (collection: string, id: string) => void;
  toast: string;
  notify: (message: string) => void;
  /** null until the first health check resolves. */
  apiOnline: boolean | null;
  setApiOnline: (value: boolean) => void;
}

export const StoreContext = createContext<Store>(null as unknown as Store);

/** Access the ERP store from any view or component. */
export const useStore = (): Store => useContext(StoreContext);
