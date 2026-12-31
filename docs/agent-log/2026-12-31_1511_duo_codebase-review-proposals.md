---
date: "2026-12-31"
agent: "other (GitLab Duo)"
model: "claude_opus_5_6"
session_type: "planning"
status: "completed"
sprint: "After v1.12.0"
related_files:
  - "src/OgConverter.Core/Services/ConversionEngine.cs"
  - "src/OgConverter.Core/Services/FormatRegistry.cs"
  - "src/OgConverter.Windows/MainWindow.xaml.cs"
  - "src/OgConverter.Windows/Views/ToastNotificationWindow.xaml.cs"
---

# Agent Session Log: Codebase review, bugs found and feature proposals

## 1. Context & Objectives
- **User Goal**: review the codebase and propose features and improvements to the app or its UI.
- **Starting State**: `release/v1.12.0` at `bc1fd32`, two older untracked logs. Proposal only; no app code changed.

## 2. Actions Completed
- [x] Read the Core engine, format registry, queue, archive and media services, and the Windows dashboard, wheel, hooks and toasts. The Linux app, compression, PDF and Office internals were not reviewed in depth.
- [x] Reproduced suspected bugs with the existing Release build (built 2026-12-27) through `--convert`, on generated files in `%TEMP%` (deleted afterwards).

## 3. Files Created / Modified / Deleted
| Action | File Path | Description |
|---|---|---|
| `CREATED` | `docs/agent-log/2026-12-31_1511_duo_codebase-review-proposals.md` | This log |

## 4. Key Decisions & Rationales
Reproduced bugs:
- **Remove EXIF leaves the metadata in JPEGs**: `tool_strip_meta` uses FFmpeg `-c copy`, which copies the JPEG bytes unchanged. Camera and GPS tags were all still there and the job reported success. PNG/WebP not tested.
- **Transparent PNG to JPG turns the background black**, and **to AVIF loses the transparency** (`yuv420p`, no alpha stream).
- **720p fails on WebM** (H.264 can't go in WebM) and **enlarges smaller videos** (640x360 became 1280x720).
- **Extract ignores the chosen output folder** and **overwrites files** in an existing `name_extracted` folder even with overwrite off.
- **MKV to MP4 always re-encodes**: 35.3 s for a 60 s 1080p H.264/AAC file; a stream copy took 0.47 s.

From reading the code, not run:
- Toasts all use the same position, so simultaneous ones cover each other.
- Closing the window exits the app without checking for running jobs. The tray icon has no menu.
- Recent activity is in memory only. `ImageQuality` and `VideoCrf` have no UI; `PlaySoundOnComplete` is unused.
- No automation names or peers anywhere, and the wheel has no keyboard selection.
- `release.yml` is the only workflow and does not run the self-test.

Checked and not a bug: Half Size JPEG quality; odd-sized video to MP4.

## 5. Verification & Testing
- **Build / self-test**: not run (no code changed).

## 6. Blockers & Open Questions
- User to choose what to build.

## 7. Next Agent Handoff (Action Items)
1. Fix Remove EXIF first and add a self-test that checks the tags are gone; the lossless JPEG cleanup used by Compress is the likely route.
2. Then the other reproduced bugs, each with a self-test check.
