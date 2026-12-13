# Handoff — Chronny development preview

Baseline: tjklint/jellyfin-doomsday fork at 8867831190e8cdac8b30e597229bbe44ca25036f. The development branch adds the list-first UI and a Chronny display label in the optional Jellyfin menu and header. Upstream names, GUID, API, storage, package and release workflows remain deliberately unchanged pending identity migration. Do not install concurrently with upstream.

Changed: sidebar, list/map toggle, search and availability counts; chronological default for newly opened universes; stale route responses guarded; timeline unit test cases wired into npm run check. Availability uses the server's ItemId and is independent of watched-elsewhere state. A season entry may be partially available; the current API cannot enumerate expected missing episodes. Release year labels are not in-universe dates.

Validation: source review only at commit creation. Run npm ci, npm run check, npm run build, dotnet build -c Release and dotnet test -c Release --no-build. Check the Jellyfin Web menu with optional Plugin Pages and File Transformation, rapid switching, mobile layout, missing/externally watched titles, native playlists and existing custom routes. No live Jellyfin instance was tested here.

Next: verify build and real Jellyfin smoke tests; isolate plugin identity; design episode-level schema and compatibility; implement evidence-backed AI candidate generation as a separate reviewable increment. Do not publish or merge until gates pass.
