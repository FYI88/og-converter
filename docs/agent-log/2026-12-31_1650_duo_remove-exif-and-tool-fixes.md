---
date: "2026-12-31 16:50:00"
agent: "other (GitLab Duo)"
model: "claude_opus_5_6"
session_type: "bugfix"
status: "in_progress"
sprint: "After v1.12.0"
related_files:
  - "src/OgConverter.Core/Services/ImageMetadata.cs"
  - "src/OgConverter.Core/Services/ConversionEngine.cs"
  - "src/OgConverter.Core/Services/MediaEditService.cs"
  - "src/OgConverter.Core/Tests/MetadataVerification.cs"
---

# Agent Session Log: Remove EXIF and four tool fixes, one branch and PR each

## 1. Context & Objectives
- **User Goal**: fix Remove EXIF, then the rest of the review, each as its own commit and PR, on the fork first and then on the original repo; then a grilling session and a Matt Pocock style skill workflow for the rest.
- **Starting State**: `release/v1.12.0` at `bc1fd32`; see `2026-12-31_1511_duo_codebase-review-proposals.md`.

## 2. Actions Completed
Every branch starts at `52c043e`, the common ancestor of both mains, so it merges into both without the fork's logo or updater URLs.

| Branch | Commit | Fork PR | Original PR |
|---|---|---|---|
| `duo/fix/remove-exif` | `8c5649a` | FYI88#1 | Dr-At0mic#14 |
| `duo/fix/extract-output-folder` | `073cacf` | FYI88#2 | Dr-At0mic#15 |
| `duo/fix/transparent-to-jpg-avif` | `b46b01e` | FYI88#3 | Dr-At0mic#16 |
| `duo/fix/720p-tool` | `8bddfef` | FYI88#4 | Dr-At0mic#17 |
| `duo/feature/fast-remux` | `984d1d0` | FYI88#5 | Dr-At0mic#18 |

All ten PRs are drafts. Nothing was merged.

## 3. Files Created / Modified / Deleted
See each PR. New files: `src/OgConverter.Core/Services/ImageMetadata.cs`, `src/OgConverter.Core/Tests/MetadataVerification.cs` (`--test metadata`).

## 4. Key Decisions & Rationales
- **Remove EXIF at byte level**: WebP and TIFF leaked as well as JPEG, so all known formats are handled without re-encoding. AVIF, BMP and ICO still use FFmpeg and are not covered by the test.
- **Transparency goes onto white**, for AVIF too: `CompressionService` already does this.
- **Fast remux** only for 8-bit H.264 with one AAC track or none. It no longer shrinks high-bitrate recordings as a side effect.
- **CHANGELOG not edited**: five PRs adding to the same section would conflict. Add the entries when releasing.

## 5. Verification & Testing
- Each test was seen failing before its fix and passing after.
- Full Windows `--test`: exit 0 with all five merged onto `origin/main` and onto `upstream/main` (temporary branches, deleted). Image, PDF and Office sizes match an unmodified build.
- An unmodified `origin/main` failed once with "7Z folder: wrong password accepted", then passed 12 `--test protection` runs and one full run: a rare intermittent that predates this work, cause not found.
- Clipboard checks fail while the PC is locked; run the self-test unlocked.
- Linux: compiled only. The self-test was not run on the VM.

## 6. Blockers & Open Questions
- The UI work and new features wait for the user's answers to the grilling.

## 7. Next Agent Handoff (Action Items)
1. Continue the grilling, then spec, tickets and one PR per ticket.
2. Run the Linux self-test on the VM (`docs/LINUX_TESTING.md`) before releasing.
3. Look into the intermittent 7z wrong-password check (`ProtectionService.CheckSevenZipOrRarPassword`).
