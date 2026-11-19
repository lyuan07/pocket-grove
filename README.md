# Pocket Grove

Pocket Grove is an original block-placement puzzle in which completed runs earn food and bond progress for a small creature sanctuary. The project is Android-first and private.

## Current milestone

The first Android-playable puzzle slice is in progress. It combines the deterministic engine with a portrait Unity board, three draggable pieces, legal placement, line clearing, scoring, combos, tray refresh, game over, and restart. Every piece type uses a distinct, Tetris-inspired color that remains visible after placement.

## Verify the code

```sh
./scripts/test-engine.sh
./scripts/test-unity-adapter.sh
```

Build the local Android development APK with Unity 6.3 LTS:

```sh
./scripts/build-android.sh
```

## Status

The engine passes eight deterministic scenarios, and the Unity adapter passes three coordinate-mapping scenarios plus one palette coverage scenario. Android emulator tests verify the full run lifecycle and the new color behavior: distinct piece types render in different colors, and a placed piece keeps its color on the board. Linda also confirmed that the first development APK runs on a physical Android phone; the device model and Android version were not recorded. A full Unity-editor run and a specifically simultaneous row-and-column clear render remain open in [GitHub issue #2](https://github.com/lyuan07/pocket-grove/issues/2).

Creature progression, analytics, ads, chance mechanics, publishing, and finished art remain out of scope. The next action is to complete the two remaining issue #2 checks; the creature-care loop follows only after that milestone is verified.

Product decisions and evidence are tracked in the [Pocket Grove Notion project](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab).
