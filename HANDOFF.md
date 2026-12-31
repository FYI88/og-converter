# OG Converter handoff

Read this file and the latest [agent log](docs/agent-log/) before starting work. Update this file when project state or a decision changes. Follow [AGENTS.md](AGENTS.md) for verification, logging, and pushing to the fork.

## Current state (2026-12-31)

- `origin` is [FYI88/og-converter](https://github.com/FYI88/og-converter). `upstream` is [Dr-At0mic/og-converter](https://github.com/Dr-At0mic/og-converter).
- Fork `main` includes the upstream v1.12.0 shake sensitivity slider and all nine fork PRs. `1bb6b34` is the last app change as of this handoff. PRs #1–#5 cover EXIF removal, extraction output paths, image transparency, the 720p preset, and fast MP4 remux. PRs #6–#9 cover stacked notifications, close to tray, saved history, and Favorites and Repeat. See the [integration log](docs/agent-log/2026-12-31_1943_opencode_merge-v1-13-dev.md).
- Latest published fork and upstream releases are both v1.12.0. The installed Windows copy reports v1.11.0. A separate Windows `1.13.0-dev` build from `1bb6b34` passed the full self-test and is available locally at `dist/og-converter-v1.13.0-dev-win-x64.exe`.
- The five corresponding fixes are ready for upstream review in [PRs #14–#18](https://github.com/Dr-At0mic/og-converter/pulls). The four Windows polish and feature PRs remain fork-only while the user tries them.

## Decisions to carry forward

- Land work on the fork first. Keep fixes in separate commits and PRs, then submit them upstream. Give the user time to try features on the fork before sending them upstream.
- Ship Windows UI changes first. Track Linux counterparts and follow [Linux testing](docs/LINUX_TESTING.md) for VMware verification.
- Users can pin from Settings and by right-clicking in **Try it here**. Pinned choices come first on their own wheel. **Repeat** appears as a slice when a compatible previous choice exists and never stores passwords.
- Closing the dashboard defaults to hiding it in the tray. Recent activity is local and holds up to 100 jobs. Both behaviors have settings switches.

## Open work

1. **Publish v1.13.0 on the fork and update the installed Windows copy.** The user requested both. Move `[Unreleased]` to `[1.13.0]` in [CHANGELOG.md](CHANGELOG.md), verify the release candidate, and use the fork's [tag-triggered release workflow](.github/workflows/release.yml). Verify the published Windows asset and checksum before installing it, preserve settings, and confirm the installed version. The current v1.11.0 install points its updater at upstream.
2. **Verify Linux on the VMware VM.** The shared fixes still need the VM self-test. Windows PRs #6–#9 still need Linux counterparts.
3. **Finish Windows manual checks.** Right-click pinning, Favorites reorder buttons, and quitting while a job runs still need live checks. A simulated shake opened the wheel in 10 of 16 attempts before the upstream sensitivity changes were integrated. Recheck shake reliability on the merged build before making reliability claims.
