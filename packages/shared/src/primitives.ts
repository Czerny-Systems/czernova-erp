/**
 * Primitive contract types shared by every entity DTO.
 */
export type ID = string;

export type ISODate = string;

export type Currency = "USD";

export interface Audited {
  id: ID;
  createdAt?: ISODate;
  updatedAt?: ISODate;
}
