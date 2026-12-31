/**
 * Quality contracts: inspections, NCRs, CAPAs, SPC points.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface Inspection extends Audited {
  code: string;
  itemSku: string;
  type: string;
  sample: number;
  defects: number;
  result: string;
  inspector: string;
  date: ISODate;
}

export interface Ncr extends Audited {
  code: string;
  itemSku: string;
  severity: string;
  description: string;
  status: string;
  owner: string;
  due: ISODate;
}

export interface Capa extends Audited {
  code: string;
  ncrCode: string;
  action: string;
  status: string;
  owner: string;
  due: ISODate;
  effectiveness: string;
}

export interface SpcPoint {
  index: number;
  value: number;
  mean: number;
  ucl: number;
  lcl: number;
  outOfControl: boolean;
}
