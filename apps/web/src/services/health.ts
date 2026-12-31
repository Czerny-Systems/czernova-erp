/**
 * API health probe that drives the demo/API-connected badge in the topbar.
 */

import { apiGet } from './client';
import { API_ENDPOINTS } from './endpoints';

/** True when the API answers /health; the UI falls back to labelled demo data. */
export async function checkHealth(): Promise<{ online: boolean; error?: string }> {
  const result = await apiGet(API_ENDPOINTS.health, 1800);
  return { online: !result.demo, error: result.error };
}
