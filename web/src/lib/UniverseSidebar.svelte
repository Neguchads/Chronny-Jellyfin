<script lang="ts">
  import PackEmblem from './PackEmblem.svelte';
  import type { PackSummary } from './types';

  let { packs, owned, current, onpick, onedit }: {
    packs: PackSummary[];
    owned: Record<string, number>;
    current: string;
    onpick: (id: string) => void;
    onedit: () => void;
  } = $props();

  let query = $state('');
  const visible = $derived(packs.filter((p) =>
    [p.Name, p.ShortName, p.Category].some((value) => value.toLowerCase().includes(query.trim().toLowerCase()))));
</script>

<nav class="universes" aria-label="Chronny universes">
  <div class="heading">Chronny <span>Universes</span></div>
  <label for="chronny-universe-search">Find a universe</label>
  <input id="chronny-universe-search" type="search" placeholder="Search universes" bind:value={query} />
  <div class="entries">
    {#each visible as p (p.Id)}
      <button type="button" class:active={p.Id === current} aria-current={p.Id === current ? 'page' : undefined}
        style:--accent={p.Theme.Accent} onclick={() => onpick(p.Id)}>
        <PackEmblem emblem={p.Theme.Emblem} color={p.Id === current ? 'var(--accent)' : 'currentColor'} size={22} />
        <span class="name">{p.Name}<small>{owned[p.Id] ?? 0} / {p.Titles} titles</small></span>
      </button>
    {:else}
      <p>No matching universes.</p>
    {/each}
  </div>
  <button class="manage" type="button" onclick={onedit}>Manage franchises</button>
</nav>

<style>
  .universes { position: sticky; top: 0; display: grid; gap: 12px; padding: 20px 14px;
    background: var(--ink-2); border-right: 1px solid var(--line); max-height: 100dvh; overflow: auto; }
  .heading { font-weight: 750; font-size: 20px; }
  .heading span, label, small, p { display: block; color: var(--muted); font-size: 12px; }
  input { width: 100%; min-width: 0; padding: 8px; color: var(--fg); background: var(--ink);
    border: 1px solid var(--line-strong); border-radius: 6px; font: inherit; }
  .entries { display: grid; gap: 4px; }
  .entries button { display: flex; align-items: center; gap: 10px; width: 100%; text-align: left;
    background: transparent; border: 1px solid transparent; border-radius: 6px; padding: 9px; cursor: pointer; }
  .entries button:hover, .entries button.active { background: var(--ink-3); border-color: var(--line-strong); }
  .entries button.active { border-left: 3px solid var(--accent); }
  .name { min-width: 0; overflow-wrap: anywhere; font-size: 13px; }
  .manage { background: none; border: 1px solid var(--line-strong); padding: 8px; border-radius: 6px; cursor: pointer; }
  @media (max-width: 760px) {
    .universes { position: static; max-height: none; border-right: 0; border-bottom: 1px solid var(--line); }
    .entries { grid-template-columns: repeat(auto-fit, minmax(145px, 1fr)); max-height: 220px; overflow: auto; }
  }
</style>
