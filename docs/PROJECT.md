# Pocket Grove

## Current state

Pocket Grove is an original, Android-first block-placement puzzle paired with one small creature sanctuary. The first Android-playable puzzle slice is technically verified. Player behavior, creature appeal, retention, fairness perception, ad tolerance, and revenue are not measured.

The current product decision is whether to polish the verified puzzle surface or build the creature-care vertical slice. Define one acceptance test before implementation and do not start both paths at once.

## Verified puzzle slice

- Deterministic 8×8 engine independent of Unity
- Three draggable tray pieces and legal-placement feedback
- Horizontal-row and vertical-column clearing, including simultaneous clears
- Scoring, combos, tray refresh, game over, and restart
- Distinct persistent colors for every piece type
- Original beveled blocks and a two-cell down-right diagonal
- Unity 6.3 LTS portrait interface
- Android ARM64 development build

## Evidence

- `./scripts/test-engine.sh` passes 11 deterministic scenarios.
- `./scripts/test-unity-adapter.sh` passes three coordinate-mapping scenarios and one palette-coverage scenario.
- Unity-editor verification completed a run with seed `2025121447` after 10 moves at score 25.
- The editor rendered a simultaneous row-and-column clear at score 21 and combo 1.
- Android 15 and Android 16 ARM64 emulators verified install, launch, placement, invalid-placement behavior, clearing, restart, persistent colors, and diagonal geometry.
- Linda confirmed that the first development APK installed and ran on a physical Android phone. The device model and Android version were not recorded.
- [GitHub issue #1](https://github.com/lyuan07/pocket-grove/issues/1) and [issue #2](https://github.com/lyuan07/pocket-grove/issues/2) are complete.

## Product direction

The selected product layer is one creature with three growth stages. Completed runs earn fixed food and bond progress; feeding produces a visible reaction and advances growth. This direction is decided but not implemented.

Pocket Grove will also include one chance-based anticipation mechanic. The requirement is decided; the Lucky Grove presentation, odds, pity rule, pacing, and monetization remain proposed. Core food, bond progress, and difficulty must remain independent of chance.

Adaptive Assist and live ads are proposals, not current scope. No system may alter difficulty, odds, or piece fairness using ad value, purchases, location, device value, or predicted spending.

## Not in the verified slice

Creature progression, saved games, analytics, ads, purchases, chance rewards, accounts, cloud services, finished art, audio, haptics, iOS distribution, store submission, and public release.

## Next milestone options

1. **Puzzle polish:** improve the board's presentation and feel without expanding the product loop.
2. **Creature care:** finish a run, earn fixed food, feed one creature, show a reaction, and persist visible progress.

## Systems of record

- [Pocket Grove Notion home](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab): current status, product decisions, design intent, research, and navigation
- GitHub: code, issues, tests, technical documentation, and build logs
- Google Drive: private APK distribution
- Story & Publishing Queue: editorial records and approvals

## Build history

- `docs/build-logs/2026-11-15-deterministic-puzzle-engine.md`
- `docs/build-logs/2026-11-18-unity-touch-board.md`
- `docs/build-logs/2026-11-19-unity-acceptance.md`
- `docs/build-logs/2026-11-19-notion-documentation-cleanup.md`
