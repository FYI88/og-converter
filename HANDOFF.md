# OG Converter handoff

Read this file and the latest [agent log](docs/agent-log/) before starting work. Update this file when project state or a decision changes. Follow [AGENTS.md](AGENTS.md) for verification, logging, and pushing to the fork.

## Current state (2027-01-01)

- `origin` is [FYI88/og-converter](https://github.com/FYI88/og-converter). `upstream` is [Dr-At0mic/og-converter](https://github.com/Dr-At0mic/og-converter).
- Fork `main` includes the upstream v1.12.0 shake sensitivity slider and all nine fork PRs. PRs #1–#5 cover EXIF removal, extraction output paths, image transparency, the 720p preset, and fast MP4 remux. PRs #6–#9 cover stacked notifications, close to tray, saved history, and Favorites and Repeat. See the [integration log](docs/agent-log/2026-12-31_1943_opencode_merge-v1-13-dev.md).
- Upstream merged PRs #14–#18 and published its own v1.13.0 with follow-up fixes for TIFF metadata removal, transparent WebP backgrounds, and conversions of trimmed, rotated, and subtitled videos. The Windows build of the fork's merge `d1a7e16` passed the full self-test. See the [merge log](docs/agent-log/2027-01-01_1602_duo_merge-upstream-v1-13-0.md).
- The fork's [v1.13.1 release](https://github.com/FYI88/og-converter/releases/tag/v1.13.1) includes those fixes. The tag points to `abfc92b` on `main` and the [release workflow](https://github.com/FYI88/og-converter/actions/runs/53164791669) published Windows x64 and Linux x64 assets. The Linux tarball passed SHA-256 and contains a single executable.
- The fork's published Windows v1.13.1 exe passed SHA-256 and the full Windows self-test. It is installed and running in the tray, and Windows Apps & features reports v1.13.1. Settings and saved history are byte-identical, and the shortcuts and startup entry were preserved. See the [v1.13.1 release log](docs/agent-log/2027-01-01_1635_codex_release-v1-13-1.md).
- The four Windows polish and feature PRs remain fork-only while the user tries them.

## Decisions to carry forward

- Land work on the fork first. Keep fixes in separate commits and PRs, then submit them upstream. Give the user time to try features on the fork before sending them upstream.
- Ship Windows UI changes first. Track Linux counterparts and follow [Linux testing](docs/LINUX_TESTING.md) for VMware verification.
- Users can pin from Settings and by right-clicking in **Try it here**. Pinned choices come first on their own wheel. **Repeat** appears as a slice when a compatible previous choice exists and never stores passwords.
- Before installing a release, run the full self-test on the published exe; the release workflow doesn't run it. Keep the PC unlocked and a few GB of memory free: v1.13.0 runs failed on clipboard access and on low memory, then passed unchanged.
- Closing the dashboard defaults to hiding it in the tray. Recent activity is local and holds up to 100 jobs. Both behaviors have settings switches.

## Open work

1. **Verify Linux on a VMware VM.** The documented `ogvm` VM is unavailable from the user's machine. Upstream's VM run passed for the five shared fixes. The fork's Linux build still needs its own runtime check, and Windows PRs #6–#9 still need Linux counterparts. See [Linux testing](docs/LINUX_TESTING.md).
2. **Finish Windows manual checks.** Right-click pinning, Favorites reorder buttons, and quitting while a job runs still need live checks. A simulated shake opened the wheel in 10 of 16 attempts before the upstream sensitivity changes were integrated. Recheck shake reliability on the merged build before making reliability claims.
3. **Investigate package size and performance.** The user asked for about a 50% size reduction and faster operation while preserving features, output quality, and fidelity. The v1.13.1 Windows asset is 199,436,271 bytes. Measure packaging and performance before deciding what changes meet those constraints.
