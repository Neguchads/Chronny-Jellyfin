import test from 'node:test';
import assert from 'node:assert/strict';
import { timelineCounts, timelineRows, rangeLabel } from '../src/lib/timeline.ts';

const nodes = [
  { Key: 'a', Title: 'First', Year: 2012, Status: 'watched', ItemId: 'a' },
  { Key: 'b', Title: 'Second', Year: 2010, Status: 'watched', MarkedWatched: true },
  { Key: 'c', Title: 'Third', Year: 2020, Status: 'owned', ItemId: 'c', Group: 'Era Two' },
  { Key: 'd', Title: 'Fourth', Year: 2011, Status: 'missing' }
];
test('availability is independent of watch history', () => {
  assert.deepEqual(timelineCounts(nodes), { total: 4, available: 2, missing: 2, partial: 0, watched: 2 });
  assert.deepEqual(timelineCounts([]), { total: 0, available: 0, missing: 0, partial: 0, watched: 0 });
});
test('filters retain chronological positions rather than sorting by release year', () => {
  assert.deepEqual(timelineRows(nodes, 'all').map(r => r.position), [1,2,3,4]);
  assert.deepEqual(timelineRows(nodes, 'missing').map(r => r.position), [2,4]);
  assert.deepEqual(timelineRows(nodes, 'available').map(r => r.position), [1,3]);
  assert.deepEqual(timelineRows(nodes, 'unwatched').map(r => r.position), [3,4]);
});
test('query combines with availability filter', () => {
  assert.deepEqual(timelineRows(nodes, 'available', ' ERA TWO ').map(r => r.position), [3]);
  assert.deepEqual(timelineRows(nodes, 'missing', '2010').map(r => r.position), [2]);
  assert.deepEqual(timelineRows(nodes, 'all', 'unknown'), []);
});

test('partially available episode ranges appear in the missing filter', () => {
  const partial = { Key: 'e', Title: 'Range', Year: 2012, Status: 'inProgress', ItemId: 'series', Episodes: { Watched: 2, Owned: 2, Expected: 4, Missing: 2 } };
  assert.deepEqual(timelineCounts([partial]), { total: 1, available: 1, missing: 0, partial: 1, watched: 0 });
  assert.equal(timelineRows([partial], 'missing').length, 1);
  assert.equal(timelineRows([partial], 'available').length, 1);
  assert.equal(rangeLabel({ Season: 1, First: 3, Last: 5 }), 'S1E3–E5');
  assert.equal(rangeLabel({ Season: 0, First: 1, Last: 1 }), 'S0E1');
});
