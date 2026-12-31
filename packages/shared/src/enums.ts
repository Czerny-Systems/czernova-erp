/**
 * Enumerations and status vocabularies mirroring the API.
 */
export const UOMS = ["EA", "LB", "FT", "GAL", "HR", "BOX"] as const;

export type Uom = (typeof UOMS)[number];

export const ITEM_TYPES = ["Raw", "WIP", "Finished", "Service"] as const;

export type ItemType = (typeof ITEM_TYPES)[number];

export const ORDER_STATUSES = [
  "Draft",
  "Planned",
  "Released",
  "InProgress",
  "OnHold",
  "Completed",
  "Cancelled",
  "Open",
  "Approved",
  "Received",
  "Shipped",
  "Invoiced",
  "Paid",
  "Overdue",
] as const;

export type OrderStatus = (typeof ORDER_STATUSES)[number];

export const QUALITY_STATUSES = [
  "Pending",
  "Pass",
  "Fail",
  "Conditional",
  "Open",
  "Closed",
  "InProgress",
] as const;

export type QualityStatus = (typeof QUALITY_STATUSES)[number];

export const PRIORITIES = ["Low", "Normal", "High", "Critical"] as const;

export type Priority = (typeof PRIORITIES)[number];
