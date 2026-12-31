/**
 * Status tone classification behind StatusPill.
 */

import { describe, expect, it } from 'vitest';
import { isStatusColumn, statusTone } from './status';

describe('statusTone', () => {
  it.each(['Pass', 'Completed', 'Shipped', 'Paid', 'Active', 'Covered'])('%s is good', (s) =>
    expect(statusTone(s)).toBe('good'),
  );
  it.each(['Fail', 'Overdue', 'Critical', 'Quarantine', 'Shortage'])('%s is bad', (s) =>
    expect(statusTone(s)).toBe('bad'),
  );
  it.each(['Pending', 'Open', 'Planned', 'Draft', 'Conditional'])('%s is warn', (s) =>
    expect(statusTone(s)).toBe('warn'),
  );
  it('unknown labels are info', () => {
    expect(statusTone('InProgress')).toBe('info');
    expect(statusTone(null)).toBe('info');
    expect(statusTone(undefined)).toBe('info');
  });
});

describe('isStatusColumn', () => {
  it('matches status-like keys', () => {
    for (const key of ['status', 'result', 'severity', 'priority', 'stage', 'aging']) {
      expect(isStatusColumn(key)).toBe(true);
    }
  });
  it('rejects plain keys', () => {
    expect(isStatusColumn('name')).toBe(false);
    expect(isStatusColumn('qty')).toBe(false);
  });
});
