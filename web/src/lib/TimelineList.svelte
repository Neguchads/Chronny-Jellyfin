<script lang="ts">
  import { timelineCounts, timelineRows, rangeLabel, type TimelineFilter } from './timeline';
  import type { NodeState } from './types';

  let { nodes, nextUpKey, onselect }: { nodes: NodeState[]; nextUpKey?: string; onselect: (node: NodeState) => void } = $props();
  let filter = $state<TimelineFilter>('all');
  let query = $state('');
  const counts = $derived(timelineCounts(nodes));
  const rows = $derived(timelineRows(nodes, filter, query));
  const filters: { id: TimelineFilter; label: string }[] = [
    { id: 'all', label: 'All' }, { id: 'available', label: 'Available' },
    { id: 'missing', label: 'Missing' }, { id: 'unwatched', label: 'Unwatched' }
  ];
</script>

<section class="timeline" aria-label="Timeline list">
  <div class="stats">
    <div><strong>{counts.total}</strong><span>Timeline entries</span></div>
    <div><strong>{counts.available}</strong><span>At least partly available</span></div>
    <div><strong>{counts.missing}</strong><span>Fully missing</span></div>
    <div><strong>{counts.partial}</strong><span>Partial ranges</span></div>
    <div><strong>{counts.watched}</strong><span>Watched</span></div>
  </div>
  <p class="note">Availability counts are per entry. Explicit ranges show expected missing episodes; the Missing filter includes partial ranges. Other seasons have unknown expected counts.</p>
  <div class="filters" role="group" aria-label="Filter timeline">
    {#each filters as option (option.id)}
      <button type="button" class="btn" class:primary={filter === option.id} aria-pressed={filter === option.id}
        onclick={() => (filter = option.id)}>{option.label}</button>
    {/each}
    <input type="search" aria-label="Search timeline" placeholder="Search title, era or release year" bind:value={query} />
  </div>
  <p aria-live="polite" class="note">{rows.length} of {counts.total} entries shown</p>
  <ol>
    {#each rows as { node, position } (node.Key)}
      <li>
        <button type="button" class:next={node.Key === nextUpKey} onclick={() => onselect(node)}>
          <span class="position">{position}</span>
          <span class="details"><strong>{node.Title}</strong>
            <small>{node.Type === 'movie' ? 'Movie' : 'Series'} · Release {node.Year}{node.EpisodeRange ? ' · ' + rangeLabel(node.EpisodeRange) : node.Seasons?.length ? ' · Season ' + node.Seasons.join(', ') : ''}</small>
            {#if node.Group}<small>{node.Group}</small>{/if}
            {#if node.Episodes}<small>{node.Episodes.Watched} / {node.Episodes.Expected ?? node.Episodes.Owned} episodes watched</small>{#if (node.Episodes.Missing ?? 0) > 0}<small class="missing">{node.Episodes.Missing} expected episodes missing</small>{/if}{/if}
          </span>
          <span class="status">
            <span class:missing={!node.ItemId || (node.Episodes?.Missing ?? 0) > 0}>{!node.ItemId ? 'Missing' : (node.Episodes?.Missing ?? 0) > 0 ? 'Partial' : 'Available'}</span>
            {#if node.Status === 'watched'}<small>Watched</small>
            {:else if node.Key === nextUpKey}<small>Up next</small>
            {:else if node.Status === 'inProgress'}<small>In progress</small>{/if}
          </span>
        </button>
      </li>
    {:else}
      <li class="empty">No entries match these filters.</li>
    {/each}
  </ol>
</section>

<style>
  .timeline { display: grid; gap: 12px; }
  .stats { display: grid; grid-template-columns: repeat(auto-fit,minmax(110px,1fr)); gap: 8px; }
  .stats div { border: 1px solid var(--line); background: var(--ink-2); border-radius: 8px; padding: 12px; }
  .stats strong { display: block; font-size: 24px; font-variant-numeric: tabular-nums; }
  .stats span, .note, small { color: var(--muted); font-size: 12px; }
  .note { margin: 0; }
  .filters { display: flex; gap: 6px; flex-wrap: wrap; }
  .filters input { flex: 1 1 180px; min-width: 0; border: 1px solid var(--line-strong); padding: 8px; border-radius: 6px; background: var(--ink-2); color: var(--fg); font: inherit; }
  ol { display: grid; gap: 6px; list-style: none; margin: 0; padding: 0; }
  li button { display: grid; grid-template-columns: 32px minmax(0,1fr) auto; align-items: center; gap: 12px;
    width: 100%; text-align: left; padding: 12px; border: 1px solid var(--line); border-radius: 6px; background: var(--ink-2); cursor: pointer; }
  li button:hover, li button.next { border-color: var(--red); }
  .position { color: var(--muted); font-variant-numeric: tabular-nums; }
  .details { min-width: 0; overflow-wrap: anywhere; }
  .details small, .status small { display: block; }
  .status { text-align: right; color: var(--green); font-size: 12px; }
  .missing { color: var(--danger); }
  .empty { padding: 12px; color: var(--muted); }
  @media (max-width: 480px) { .stats { grid-template-columns: repeat(2,minmax(0,1fr)); } li button { gap: 6px; grid-template-columns: 24px minmax(0,1fr) auto; } }
</style>
