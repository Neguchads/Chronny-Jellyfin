# Handoff — Chronny development preview

Baseline: tjklint/jellyfin-doomsday fork at 8867831190e8cdac8b30e597229bbe44ca25036f. Owner direction: preserve Doomsday's native visual design, franchise picker, horizontal franchise bar, cinematic road map and optional Jellyfin menu/header integration. Do not add a replacement vertical sidebar. This supersedes the first preview's sidebar design.

Implemented: optional compact timeline list, search, availability filters, original route positions, chronology default for newly opened universes, guarded asynchronous route loads, Chronny display labels and frontend unit-test cases. The road map remains the default visual mode. Upstream packs and playback are retained. Availability is independent of watched-elsewhere status, and currently operates at the title/season level; partially owned seasons may be incomplete. Release-year labels are not story dates.

Upstream internal GUID, API, storage, package and release workflows remain unchanged pending identity migration; do not install alongside Doomsday or publish the inherited manifest. No production media or user data accessed.

Validation: source review only; run npm ci, npm run check, npm run build, dotnet build -c Release, dotnet test -c Release --no-build, and isolated Jellyfin smoke tests. Check map/list, picker, native playlists, menu/header, mobile layout, rapid switching, watched elsewhere, and custom routes.

Next: independently review and validate preview; implement episode selectors and expected missing episode counts with backward-compatible JSON, then remaining playlists, optional content, rewatch state, and research-backed AI proposals. Audit external licenses and adapt functionality without copying Franchise Explorer code. Maintain original UI rather than combining multiple plugins. No merge or release until gates pass.

## Episode engine increment
Added optional `episodeRange: { season, first, last }` for TV nodes; existing season-only packs are unchanged. Disjoint ranges may share a series ID; overlapping nodes are rejected. The resolver expands matching episodes into native playlists and collections and reports expected/missing counts. Scoped manual watched IDs keep ranges separate. Map/list and detail views retain upstream layout. Links open a selected episode; native autoplay is not changed. No real franchise pack has been rewritten without research. Duplicate versions use a deterministic ID choice; combined multi-episode files and alternative provider numbering remain unsupported for exact range counts. No live test or build verified; unit cases added. Next: run build/CI, smoke-test with an isolated server and interleaved fixture; research episode-level packs and remaining-playlist behavior.

### Validation blocker
GitHub Actions returned no push or pull-request runs for the episode engine commit. The local execution environment cannot resolve github.com and has no .NET SDK. Enable Actions in the fork if disabled, then run the build matrix. Do not mark this increment validated until CI and live smoke tests pass. A partial range is shown separately from fully missing entries in the list.

Local pure frontend test evidence: Node v22.16.0 executed the copied repository timeline.ts and timeline.test.mjs using `node --experimental-strip-types --test tests/timeline.test.mjs`; 4 passed, 0 failed. This is not a full repository checkout, Svelte build, .NET build, or Jellyfin test. Backend test cases remain unexecuted.

## Remaining playlist snapshot increment
Added authenticated remaining-playlist endpoint and Save remaining action. Expands native route order, removes watched-elsewhere nodes and played media, keeps resume items and deduplicates. Hidden pack checks now also apply before regular playlist export. Each request creates a private new snapshot, never replaces a name-matched playlist; no automatic refresh or autoplay. Pure selection test cases added, execution pending. Validate all .NET ABIs, Svelte build and actual Jellyfin before promotion. Prior handoff test claims are not evidence for this new commit.
