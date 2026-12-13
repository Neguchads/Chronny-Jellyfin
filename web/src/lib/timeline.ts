import type { NodeState, EpisodeRange } from './types';

export type TimelineFilter = 'all' | 'available' | 'missing' | 'unwatched';

export function timelineCounts(nodes: readonly NodeState[]) {
  const available = nodes.filter((node) => Boolean(node.ItemId)).length;
  const partial = nodes.filter((node) => Boolean(node.ItemId) && (node.Episodes?.Missing ?? 0) > 0).length;
  return { total: nodes.length, available, missing: nodes.length - available, partial,
    watched: nodes.filter((node) => node.Status === 'watched').length };
}

/** Keep canonical positions even when the visible rows are filtered. */
export function timelineRows(nodes: readonly NodeState[], filter: TimelineFilter, query = '') {
  const needle = query.trim().toLowerCase();
  return nodes.map((node, index) => ({ node, position: index + 1 })).filter(({ node }) => {
    if (filter === 'available' && !node.ItemId) return false;
    if (filter === 'missing' && node.ItemId && (node.Episodes?.Missing ?? 0) === 0) return false;
    if (filter === 'unwatched' && node.Status === 'watched') return false;
    return !needle || [node.Title, node.Group ?? '', String(node.Year)].some((text) => text.toLowerCase().includes(needle));
  });
}

export function rangeLabel(range?: EpisodeRange): string | undefined {
  return range ? `S${range.Season}E${range.First}${range.First === range.Last ? '' : '–E' + range.Last}` : undefined;
}
