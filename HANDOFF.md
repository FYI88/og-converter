# OG Converter handoff

Read this file and the latest [agent log](docs/agent-log/) before starting work. Update this file when project state or a decision changes. Follow [AGENTS.md](AGENTS.md) for verification, logging, and pushing to the fork.

## Current state (2027-01-01)

- `origin` is [FYI88/og-converter](https://github.com/FYI88/og-converter). `upstream` is [Dr-At0mic/og-converter](https://github.com/Dr-At0mic/og-converter).
- Fork `main` includes the upstream v1.12.0 shake sensitivity slider and all nine fork PRs. `1bb6b34` is the last app change as of this handoff. PRs #1–#5 cover EXIF removal, extraction output paths, image transparency, the 720p preset, and fast MP4 remux. PRs #6–#9 cover stacked notifications, close to tray, saved history, and Favorites and Repeat. See the [integration log](docs/agent-log/2026-12-31_1943_opencode_merge-v1-13-dev.md).
- [v1.13.0](https://github.com/FYI88/og-converter/releases/tag/v1.13.0) is published on the fork from `6fb8fbb`. Its Windows exe passed the full self-test. Its Linux build has not been run.
- The installed Windows copy is the published v1.13.0, with the user's settings unchanged. Its updater now checks the fork. See the [release log](docs/agent-log/2026-12-31_2143_duo_release-v1-13-0.md).
- Upstream merged PRs #14–#18 on 2027-01-01 and published its own, different v1.13.0 with fixes for problems in #14, #16 and #18. **The fork's published and installed v1.13.0 lacks those fixes**: trimmed-off footage can come back in MP4/MOV/MKV conversions, MKV loses subtitles, rotated videos stay sideways, some transparent WebP pictures turn black, and a crafted TIFF can crash or hang Remove EXIF.
- Branch `duo/update/merge-upstream-v1-13-0` merges upstream's v1.13.0 (`71a6a65`) into the fork. Its Windows build passed the full self-test. See the [merge log](docs/agent-log/2027-01-01_1602_duo_merge-upstream-v1-13-0.md).
- The four Windows polish and feature PRs remain fork-only while the user tries them.

## Decisions to carry forward

- Land work on the fork first. Keep fixes in separate commits and PRs, then submit them upstream. Give the user time to try features on the fork before sending them upstream.
- Ship Windows UI changes first. Track Linux counterparts and follow [Linux testing](docs/LINUX_TESTING.md) for VMware verification.
- Users can pin from Settings and by right-clicking in **Try it here**. Pinned choices come first on their own wheel. **Repeat** appears as a slice when a compatible previous choice exists and never stores passwords.
- Before installing a release, run the full self-test on the published exe; the release workflow doesn't run it. Keep the PC unlocked and a few GB of memory free: v1.13.0 runs failed on clipboard access and on low memory, then passed unchanged.
- Closing the dashboard defaults to hiding it in the tray. Recent activity is local and holds up to 100 jobs. Both behaviors have settings switches.

## Open work

1. **Publish the upstream fixes as v1.13.1.** Needs the user's go-ahead. Merge the branch above, rename `[Unreleased]` to `[1.13.1]` in [CHANGELOG.md](CHANGELOG.md), release, then update the installed copy.
2. **Verify Linux on a VMware VM.** Blocked: the VM in [Linux testing](docs/LINUX_TESTING.md) is on the upstream maintainer's machine, not the user's. Upstream's VM run passed for the five shared fixes, but the fork's own Linux build is untested. Windows PRs #6–#9 still need Linux counterparts.
3. **Finish Windows manual checks.** Right-click pinning, Favorites reorder buttons, and quitting while a job runs still need live checks. A simulated shake opened the wheel in 10 of 16 attempts before the upstream sensitivity changes were integrated. Recheck shake reliability on the merged build before making reliability claims.
