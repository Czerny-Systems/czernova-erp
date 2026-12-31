/**
 * Barrel for the ERP computation library. Prefer importing the specific module (lib/inventory, lib/mrp, ...); this entry point re-exports all of them for convenience and backward compatibility.
 */
export * from './types';
export * from './math';
export * from './ids';
export * from './format';
export * from './csv';
export * from './table';
export * from './inventory';
export * from './mrp';
export * from './bom';
export * from './production';
export * from './quality';
export * from './finance';
export * from './sales';
export * from './purchasing';
export * from './crm';
export * from './dashboard';
export * from './status';
