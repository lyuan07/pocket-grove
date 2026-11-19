# Pocket Grove

Pocket Grove is an original block-placement puzzle in which completed runs earn food and bond progress for a small creature sanctuary. The project is Android-first and private.

## Current milestone

The first Android-playable puzzle slice is verified. It combines the deterministic engine with a portrait Unity board, three draggable pieces, legal placement, horizontal-row and vertical-column clearing, scoring, combos, tray refresh, game over, and restart. Every piece type uses a distinct, Tetris-inspired color that remains visible after placement. The blocks use an original beveled treatment for depth, and the piece set includes a two-cell down-right diagonal.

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

The engine passes eleven deterministic scenarios, including the recorded Unity-editor run, diagonal geometry, and completed-column clearing. The Unity adapter passes three coordinate-mapping scenarios plus one palette coverage scenario. Android emulator tests verify the full run lifecycle, distinct persistent piece colors, beveled rendering, and successful placement of the diagonal piece. Unity-editor checks verify a complete run to game over and a simultaneous row-and-column clear. Linda also confirmed that the first development APK runs on a physical Android phone; the device model and Android version were not recorded. [GitHub issue #2](https://github.com/lyuan07/pocket-grove/issues/2) is complete.

Creature progression, analytics, ads, chance mechanics, publishing, and finished art remain out of scope. The next product decision is whether to polish the verified puzzle surface or begin the creature-care vertical slice.

Product decisions and evidence are tracked in the [Pocket Grove Notion project](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab).
