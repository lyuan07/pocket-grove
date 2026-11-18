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
- Submit legal placements to the engine and expose score, combo, seed, move count, line clears, tray refresh, game over, and restart.
- Use original placeholder colors and shapes only.
- Produce a local ARM64 Android development APK.

## Non-goals

- Finished art, audio, haptics, creature progression, saved games, analytics, ads, chance rewards, accounts, cloud services, store submission, or public distribution.

## Acceptance criteria

- [ ] A fresh run is playable from start to game over in the Unity editor.
- [ ] A fresh run is playable on an Android emulator or test device.
- [ ] Legal and illegal touch placements match the engine. One legal placement is verified; illegal placement remains unverified in the UI.
- [ ] Simultaneous row and column clearing renders correctly.
- [ ] Displayed score and combo match the engine. Score changed correctly for one non-clearing move; combo remains unverified in the UI.
- [ ] Restart begins a clean run with a recorded nonzero seed.
- [x] Unity UI delegates placement, scoring, clearing, and game-over rules to the engine.
- [x] `./scripts/test-engine.sh` still passes all eight scenarios.
- [x] The three screen-to-grid adapter tests pass.
- [x] No Block Blast or Pokémon assets, names, UI, or copied code appear.
- [x] The implementation and build log are committed and pushed to the private repository branch.

## Verification

- `./scripts/test-engine.sh` passes eight deterministic engine scenarios.
- `./scripts/test-unity-adapter.sh` passes three coordinate-mapping scenarios.
- `./scripts/build-android.sh` produces `unity/PocketGrove/Builds/Android/PocketGrove-dev.apk`.
- Android 15 ARM64 emulator test: install succeeded; the app rendered the 8×8 board and tray; one drag changed score from 0 to 2 and move count from 0 to 1; recent `Unity:E` output was empty.

The smoke test does not complete the full-run acceptance criteria. GitHub issue #2 remains open.

## Approval

- **Status:** Approved for build
- **Approved by:** Linda Yuan
- **Approval date:** 2026-11-18
