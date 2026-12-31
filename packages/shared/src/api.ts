/**
 * API envelope, error, paging and search contracts.
 */
import type { ID, ISODate } from "./primitives.js";

export interface DashboardKpis {
  inventoryValue: number;
  openWorkOrders: number;
  openPurchaseOrders: number;
  openSalesOrders: number;
  onTimePct: number;
  oeePct: number;
  qualityPassPct: number;
  arOutstanding: number;
  apOutstanding: number;
  lowStockCount: number;
}

export interface ApiEnvelope<T> {
  data: T;
  demo: boolean;
  generatedAt: ISODate;
}

export interface ProblemDetails {
  type: string;
  title: string;
  status: number;
  detail: string;
  instance?: string;
}

export interface Paged<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface SearchHit {
  entity: string;
  id: ID;
  label: string;
  route: string;
}

export type FormatKind = "currency" | "number" | "percent" | "date" | "text";

export interface ColumnDef<T = Record<string, unknown>> {
  key: string;
  label: string;
  format?: FormatKind;
  align?: "left" | "right" | "center";
}
