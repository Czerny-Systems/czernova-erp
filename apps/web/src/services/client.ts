/**
 * API client for the Czernova ERP backend (/api/v1). Every call degrades honestly: on timeout or network failure it returns demo:true with the error, and the UI labels itself 'Demo data (API offline)'.
 */

export const API_BASE: string =
  (import.meta as { env?: Record<string, string> }).env?.VITE_API_BASE || 'http://localhost:5080';

export interface ApiResult<T> {
  data: T | null;
  /** True when the API could not be reached and demo data is in use. */
  demo: boolean;
  error?: string;
}

async function request<T>(
  path: string,
  init: RequestInit,
  timeoutMs: number,
  timeoutLabel?: string,
): Promise<ApiResult<T>> {
  const ctrl = new AbortController();
  const timer = setTimeout(() => ctrl.abort(), timeoutMs);
  try {
    const response = await fetch(`${API_BASE}/api/v1${path}`, {
      ...init,
      signal: ctrl.signal,
    });
    if (!response.ok) throw new Error(`API ${response.status}`);
    return { data: (await response.json()) as T, demo: false };
  } catch (e) {
    const err = e as { name?: string; message?: string };
    const error =
      timeoutLabel && err?.name === 'AbortError' ? timeoutLabel : String(err?.message || e);
    return { data: null, demo: true, error };
  } finally {
    clearTimeout(timer);
  }
}

/** GET a JSON resource from /api/v1. */
export function apiGet<T>(path: string, timeoutMs = 2500): Promise<ApiResult<T>> {
  return request<T>(path, { headers: { Accept: 'application/json' } }, timeoutMs, 'API timeout');
}

/** POST JSON to /api/v1, optionally with an Idempotency-Key header. */
export function apiPost<T>(
  path: string,
  body: unknown,
  idempotencyKey?: string,
): Promise<ApiResult<T>> {
  return request<T>(
    path,
    {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        ...(idempotencyKey ? { 'Idempotency-Key': idempotencyKey } : {}),
      },
      body: JSON.stringify(body),
    },
    3500,
  );
}
