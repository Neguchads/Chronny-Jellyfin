# Chronny agent instructions

- Use development for integration; never push directly to main. Keep work bounded and preserve upstream history and GPL-3.0 notices.
- Run from web: npm ci, npm run check, npm run build. From root: dotnet build -c Release and dotnet test -c Release --no-build. Generate covers with scripts/covers.sh when required.
- Use dev/up.sh for an isolated Jellyfin test instance. Test every supported ABI before release. No production server credentials or media files.
- Preserve user permissions, native playback, user watch history and existing upstream routes until a migration is approved.
- Never let AI-generated data write to the library, trigger requests, or bypass human review. Validate identifiers, continuity, sources and episode boundaries.
- Update ROADMAP.md and HANDOFF.md with actual evidence; no invented pass results. Keep code and documentation in English.
