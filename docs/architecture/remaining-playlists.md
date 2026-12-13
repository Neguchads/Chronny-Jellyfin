# Remaining playlist snapshots

A signed-in user may create a new private playlist from the current route. The resolver expands movies and episode selections in route order, excludes manual watched-elsewhere nodes, deduplicates media IDs, and uses Jellyfin's own per-user Played flags. Items with resume points are retained unless Played is true. Missing and inaccessible items are omitted. If no available unplayed items remain, the endpoint reports nothingRemaining without creating a playlist. This does not imply every missing title has been watched.

POST /Doomsday/api/packs/{packId}/routes/{routeId}/remaining-playlist. Hidden packs are rejected, and identity is taken from the authenticated user, not a supplied ID. A snapshot never overwrites an existing playlist by name. Repeated requests deliberately create new playlists. No automated refresh or deletion is performed; users may remove snapshots using Jellyfin. No native playback queue intervention. A persistent managed-playlist registry and synchronization policy are separate future work.

Validation: pure selector unit cases added; compile against every supported Jellyfin ABI and test authenticated access, resume, watched elsewhere, custom routes, duplicate versions, empty results and playlist order on a real server. The snapshot is not a dynamic playlist.
