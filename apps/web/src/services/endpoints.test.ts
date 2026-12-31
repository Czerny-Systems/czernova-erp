/**
 * Endpoint map sanity: absolute paths and collection endpoints.
 */

import { describe, expect, it } from 'vitest';
import { API_ENDPOINTS, collectionEndpoint } from './endpoints';

describe('API_ENDPOINTS', () => {
  it('every endpoint is an absolute path', () => {
    for (const path of Object.values(API_ENDPOINTS)) {
      expect(path.startsWith('/')).toBe(true);
    }
  });
  it('health and mrp run match the contract', () => {
    expect(API_ENDPOINTS.health).toBe('/health');
    expect(API_ENDPOINTS.mrpRun).toBe('/mrp/run');
  });
  it('collectionEndpoint prefixes the collection name', () => {
    expect(collectionEndpoint('items')).toBe('/items');
  });
});
