/**
 * Item master seed: raw materials, WIP and finished goods.
 */
import type { Row } from '../lib/types';

const itemDefs: [string, string, string, string, number, number][] = [
  // sku,name,type,uom,unitCost,price
  ['RM-1001', 'Cold-rolled steel sheet 11ga', 'Raw', 'LB', 1.85, 0],
  ['RM-1002', 'Aluminum plate 6061 1/4in', 'Raw', 'LB', 3.4, 0],
  ['RM-1003', 'Stainless bar 304 1in', 'Raw', 'FT', 9.2, 0],
  ['RM-1004', 'Copper bus bar', 'Raw', 'FT', 14.5, 0],
  ['RM-1005', 'Hydraulic hose assembly', 'Raw', 'EA', 38, 0],
  ['RM-1006', 'Bearing 6205 sealed', 'Raw', 'EA', 12.4, 0],
  ['RM-1007', 'Hex bolt M10 box', 'Raw', 'BOX', 24, 0],
  ['RM-1008', 'Nylon lock nut M10 box', 'Raw', 'BOX', 16, 0],
  ['RM-1009', 'Welding wire ER70S spool', 'Raw', 'LB', 2.1, 0],
  ['RM-1010', 'Powder coat matte black', 'Raw', 'LB', 6.8, 0],
  ['RM-1011', 'Motor 2HP TEFC', 'Raw', 'EA', 420, 0],
  ['RM-1012', 'Gearbox 10:1 inline', 'Raw', 'EA', 610, 0],
  ['RM-1013', 'PLC controller module', 'Raw', 'EA', 890, 0],
  ['RM-1014', 'Proximity sensor', 'Raw', 'EA', 64, 0],
  ['RM-1015', 'Cutting fluid concentrate', 'Raw', 'GAL', 28, 0],
  ['RM-1016', 'Rubber gasket sheet', 'Raw', 'FT', 7.5, 0],
  ['WIP-2001', 'Laser-cut bracket blank', 'WIP', 'EA', 18, 0],
  ['WIP-2002', 'Welded housing shell', 'WIP', 'EA', 145, 0],
  ['WIP-2003', 'Machined shaft 40mm', 'WIP', 'EA', 96, 0],
  ['WIP-2004', 'Bent enclosure panel', 'WIP', 'EA', 72, 0],
  ['WIP-2005', 'Powder-coated frame', 'WIP', 'EA', 210, 0],
  ['WIP-2006', 'Motor mount subassembly', 'WIP', 'EA', 168, 0],
  ['WIP-2007', 'Control panel wired', 'WIP', 'EA', 1240, 0],
  ['WIP-2008', 'Gear train subassembly', 'WIP', 'EA', 780, 0],
  ['FG-3001', 'Conveyor drive unit CD-200', 'Finished', 'EA', 2850, 4200],
  ['FG-3002', 'Hydraulic power pack HP-50', 'Finished', 'EA', 3900, 5600],
  ['FG-3003', 'Industrial enclosure IE-72', 'Finished', 'EA', 1180, 1750],
  ['FG-3004', 'Bracket kit BK-12', 'Finished', 'EA', 86, 139],
  ['FG-3005', 'Shaft assembly SA-40', 'Finished', 'EA', 340, 520],
  ['FG-3006', 'Motorized roller MR-18', 'Finished', 'EA', 960, 1425],
  ['FG-3007', 'Control cabinet CC-900', 'Finished', 'EA', 2400, 3550],
  ['FG-3008', 'Frame weldment FW-6', 'Finished', 'EA', 720, 1080],
  ['RM-1017', 'Chain #60 roller 10ft', 'Raw', 'EA', 88, 0],
  ['RM-1018', 'Sprocket 60B15', 'Raw', 'EA', 34, 0],
  ['RM-1019', 'Air cylinder 2in bore', 'Raw', 'EA', 126, 0],
  ['RM-1020', 'Solenoid valve 24V', 'Raw', 'EA', 92, 0],
  ['RM-1021', 'Terminal block kit', 'Raw', 'BOX', 42, 0],
  ['RM-1022', 'Cast iron blank', 'Raw', 'LB', 1.2, 0],
  ['WIP-2009', 'Painted bracket set', 'WIP', 'EA', 54, 0],
  ['FG-3009', 'Pallet jack frame PJ-2', 'Finished', 'EA', 540, 815],
];
export const items: Row[] = itemDefs.map((x, i) => {
  const onHand = [
    4200, 1800, 640, 320, 145, 890, 210, 260, 1500, 780, 38, 24, 19, 240, 96, 410, 320, 64, 180,
    520, 42, 58, 9, 410, 14, 7, 26, 840, 120, 31, 11, 18, 75, 190, 54, 68, 130, 95, 2600, 22,
  ][i];
  const safety = Math.round(onHand * 0.18) + 5;
  return {
    id: `item-${i + 1}`,
    sku: x[0],
    name: x[1],
    type: x[2],
    uom: x[3],
    unitCost: x[4],
    price: x[5],
    onHand,
    allocated: Math.round(onHand * [0.08, 0.22, 0.05, 0.31, 0.12][i % 5]),
    safetyStock: safety,
    reorderPoint: Math.round(safety * 1.4),
    leadTimeDays: [
      7, 14, 10, 12, 21, 9, 5, 5, 6, 8, 28, 35, 42, 14, 7, 9, 4, 18, 11, 6, 16, 12, 7, 10, 3, 24, 5,
      21, 14, 9, 18, 8, 12, 9, 16, 11, 6, 15, 10, 13,
    ][i],
    location: `${'ABCD'[i % 4]}-${String((i % 9) + 1).padStart(2, '0')}`,
    plant: i % 3 === 2 ? 'Nashua Plant' : 'Derry Plant',
    status: onHand <= safety ? 'Low Stock' : 'Active',
    annualUsage: Math.round(onHand * [2.4, 1.8, 3.1, 1.2][i % 4]),
  };
});

/** Finished goods subset, used to seed BOMs and sales orders. */
export const finishedGoods: Row[] = items.filter((i) => i.type === 'Finished');
