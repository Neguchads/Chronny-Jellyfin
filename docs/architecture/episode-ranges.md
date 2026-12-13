# Episode ranges

An optional `episodeRange` object on a TV node selects inclusive episode numbers in one season. Example: `{"season":1,"first":1,"last":3}`. A single episode uses equal first and last; season zero supports indexed specials. Do not also set `seasons`. Multiple nodes of the same show may use disjoint ranges with a movie between them. JSON schema validates shape; PackValidator checks bounds and overlaps. Existing packs do not require migration.

The resolver uses user-visible, nonvirtual episodes and exact indexed season/episode numbers. Duplicate versions are reduced to one item per number. Expected and missing counts are known only for explicit ranges. Manual watched marks include interval boundaries. A partial range is not automatically completed just because all available episodes were watched.

Native playlist expansion follows route order. Individual range links open a selected episode, not a custom player; Jellyfin native autoplay is unchanged. Collections may reorder. Combined episode files, alternate numbering and cross-provider mismatches require further tests. No existing production pack is changed in this increment. Validate frontend, all .NET targets, pack validation and real Jellyfin playback/permissions before release.
