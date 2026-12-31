/**
 * People contracts: employees, attendance, skills.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface Employee extends Audited {
  code: string;
  name: string;
  department: string;
  role: string;
  shift: string;
  plant: string;
  status: string;
  hireDate: ISODate;
  rate: number;
}

export interface Attendance extends Audited {
  employee: string;
  date: ISODate;
  shift: string;
  hours: number;
  overtime: number;
  status: string;
}

export interface Skill extends Audited {
  employee: string;
  skill: string;
  level: number;
  certified: boolean;
  expiry: ISODate;
}
