# AI-assisted timeline authoring (manual workflow)

Use Codex, Claude Code or another research-capable agent outside the server. No API key or autonomous runtime AI is required. Ask it to research a single universe and continuity, distinguish canonical order from release order, verify TMDB/IMDb/TVDB identifiers, and produce a candidate using packs/schema.json. Start from an existing pack or a new pack template. Treat every assertion as a proposal, not as evidence.

For each proposed node or ordering change, include a separate Markdown evidence record with provider IDs, source URLs, the specific claim, ambiguity and date checked. Prefer official timelines and episode guides; label fan orders and conflicts. Never upload private library paths, user history or credentials. Do not fabricate identifiers or in-universe dates.

Review the proposal against existing packs. For episode-level proposals, use optional episodeRange with an explicit season and inclusive first/last episode numbers; do not combine it with seasons. Verify provider numbering before approval. After human review, edit packs/<id>.json, run the upstream pack validation via dotnet test and review the diff. Keep evidence in docs/research/<id>.md. Test the result against an isolated Jellyfin library with missing and available titles. AI cannot trigger Seerr, write media, or publish updates.

Future implementation: a standalone candidate importer with explicit evidence schema and a deterministic resolver, then optional runtime AI adapters. Neither is implemented in this preview.
