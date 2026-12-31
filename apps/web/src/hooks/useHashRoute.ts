/**
 * Hash routing: parse location.hash into a route path plus query params.
 */

import { useEffect, useState } from 'react';

export interface HashRoute {
  path: string;
  params: URLSearchParams;
}

/** Parse a hash like '#/item-detail?id=item-1' into path + params. */
export function parseHashRoute(hash: string): HashRoute {
  const raw = hash.replace(/^#\/?/, '');
  const [path, qs] = raw.split('?');
  return { path: path || 'dashboard', params: new URLSearchParams(qs || '') };
}

/** Subscribe to hash changes and return the current route. */
export function useHashRoute(): HashRoute {
  const [hash, setHash] = useState(location.hash);
  useEffect(() => {
    const onChange = () => setHash(location.hash);
    addEventListener('hashchange', onChange);
    return () => removeEventListener('hashchange', onChange);
  }, []);
  return parseHashRoute(hash);
}
