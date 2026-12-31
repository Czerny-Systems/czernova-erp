/**
 * Store provider: holds the demo dataset in memory, applies CRUD locally, mirrors creates to the API when reachable, and renders the toast.
 */

import React, { useMemo, useState } from 'react';
import { Toast } from '../components/ui/Toast';
import { cloneDemo } from '../data';
import { useToastState } from '../hooks/useToastState';
import { uid } from '../lib/ids';
import { apiPost, collectionEndpoint } from '../services';
import { StoreContext, type Store } from './context';

export function StoreProvider({ children }: { children: React.ReactNode }) {
  const [data, setData] = useState(cloneDemo);
  const { toast, notify } = useToastState();
  const [apiOnline, setApiOnline] = useState<boolean | null>(null);

  const value = useMemo<Store>(
    () => ({
      data,
      toast,
      notify,
      apiOnline,
      setApiOnline,
      add: (collection, row) => {
        const record = { id: uid(collection), ...row };
        setData((d) => ({ ...d, [collection]: [record, ...(d[collection] || [])] }));
        notify(
          `Created in demo store${apiOnline ? '' : ' (API offline — not persisted to server)'}`,
        );
        void apiPost(collectionEndpoint(collection), record, uid('idem'));
      },
      update: (collection, id, row) => {
        setData((d) => ({
          ...d,
          [collection]: (d[collection] || []).map((x) => (x.id === id ? { ...x, ...row } : x)),
        }));
        notify('Saved to demo store');
      },
      remove: (collection, id) => {
        setData((d) => ({
          ...d,
          [collection]: (d[collection] || []).filter((x) => x.id !== id),
        }));
        notify('Deleted from demo store');
      },
    }),
    [data, toast, notify, apiOnline],
  );

  return (
    <StoreContext.Provider value={value}>
      {children}
      <Toast message={toast} />
    </StoreContext.Provider>
  );
}
