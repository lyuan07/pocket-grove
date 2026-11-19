# Build the Unity touch-interaction board

## Outcome

The deterministic engine is playable through a portrait Unity interface on Android. A player can drag any available tray piece onto the 8×8 board, see legal placement feedback, complete moves, clear lines, build score and combos, reach game over, and restart.

## Parent project

- **Notion project:** [Pocket Grove](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab)
- **Repository:** [lyuan07/pocket-grove](https://github.com/lyuan07/pocket-grove)
- **GitHub issue:** [#2 — Build the Unity touch-interaction board](https://github.com/lyuan07/pocket-grove/issues/2)

## Requirements

- Use Unity 6.3 LTS and preserve the Unity-independent engine boundary.
- Present the 8×8 board and three-piece tray in a portrait layout.
- Translate screen input into engine grid coordinates without adding Unity dependencies to the engine.
- Show legal and illegal placement feedback during a drag.
- Give every piece type a distinct, Tetris-inspired color. The right-facing L is blue and the left-facing L is green.
- Give occupied blocks an original beveled treatment that reads as dimensional without copying Block Blast assets or UI.
- Include a two-cell down-right diagonal piece with occupied cells at its upper-left and lower-right corners.
- Preserve a piece's color after placement until its cells are cleared. Keep illegal placement feedback red.
- Submit legal placements to the engine and expose score, combo, seed, move count, horizontal-row clears, vertical-column clears, tray refresh, game over, and restart.
- Use original placeholder colors and shapes only.
- Produce a local ARM64 Android development APK.

## Non-goals

- Finished art, audio, haptics, creature progression, saved games, analytics, ads, chance rewards, accounts, cloud services, store submission, or public distribution.

## Acceptance criteria

- [x] A fresh run is playable from start to game over in the Unity editor.
- [x] A fresh run is playable on an Android emulator or test device.
- [x] Legal and illegal touch placements match the engine.
- [x] Every piece type has a distinct color; placed pieces retain that color and illegal previews remain red.
- [x] Occupied board, tray, preview, and drag cells use the original beveled treatment.
- [x] The two-cell down-right diagonal renders and can be placed as two diagonally adjacent cells.
- [x] Completed horizontal rows and vertical columns both clear and score through the engine.
- [x] Simultaneous row and column clearing renders correctly.
- [x] Displayed score and combo match the engine.
- [x] Restart begins a clean run with a recorded nonzero seed.
- [x] Unity UI delegates placement, scoring, clearing, and game-over rules to the engine.
- [x] `./scripts/test-engine.sh` passes all eleven scenarios.
- [x] The three screen-to-grid adapter tests and palette coverage test pass.
- [x] No Block Blast or Pokémon assets, names, UI, or copied code appear.
- [x] The implementation and build log are committed and pushed to the private repository branch.

## Verification

- `./scripts/test-engine.sh` passes eleven deterministic engine scenarios, including the recorded editor run, diagonal geometry, and completed-column clearing.
- `./scripts/test-unity-adapter.sh` passes three coordinate-mapping scenarios and one palette coverage scenario.
- `./scripts/build-android.sh` produces `unity/PocketGrove/Builds/Android/PocketGrove-dev.apk`.
- Android 15 ARM64 emulator test: install succeeded; the app rendered the 8×8 board and tray; one legal drag changed score from 0 to 2 and move count from 0 to 1; an invalid drag left those values and the board unchanged; a deterministic run reached game over after 26 moves at score 121; a three-column clear rendered, increased score from 51 to 85, and displayed combo 1; restart created a clean board at score 0 and move 0 with new nonzero seed 2612246663. Recent `Unity:E` output was empty after the initial interaction test.
- Android 16 ARM64 emulator color test: the tray rendered distinct yellow, cyan, and amber piece types; a yellow single-cell piece placed successfully, remained yellow on the board, and changed score and move count from 0 to 1. No `Unity:E` or `AndroidRuntime:E` output appeared. The test also exposed and fixed a release-position edge case by recalculating placement at the exact drop point.
- Android 15 ARM64 polish test: the tray and board rendered the original beveled treatment. The teal two-cell diagonal appeared in the tray, placed as two down-right diagonal cells, changed score from 0 to 2 and move count from 0 to 1, and produced no `Unity:E` or `AndroidRuntime:E` output.
- Unity 6.3 LTS full-run check: editor seed `2025121447` reached `GROVE FULL` after 10 legal moves at score 25. The rendered overlay showed the final score and move count, and the editor log recorded `game over True`.
- Unity 6.3 LTS simultaneous-clear check: placing the final cell at row 0, column 0 cleared and highlighted both lines together. The rendered state showed score 21 and combo 1, and the editor log recorded row 0 and column 0.
- A clean ARM64 Android development build from commit `056f477` succeeded after both checks. The APK was 21,459,834 bytes with SHA-256 `9588a59143e200c604de68827edd0e1f6abebf214c5c3e25de12489c7c17f492`.

GitHub issue #2 is complete. The next decision is whether to polish the verified puzzle surface or begin the creature-care vertical slice.

## Approval

- **Status:** Approved for build
- **Approved by:** Linda Yuan
- **Approval date:** 2026-11-18
