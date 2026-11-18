# Pocket Grove

Pocket Grove is an original block-placement puzzle in which completed runs earn food and bond progress for a small creature sanctuary. The project is Android-first and private.

## Current milestone

The first Android-playable puzzle slice is verified. It combines the deterministic engine with a portrait Unity board, three draggable pieces, legal placement, line clearing, scoring, combos, tray refresh, game over, and restart.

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

The engine passes eight deterministic scenarios, and the Unity coordinate adapter passes three. The development APK was installed and interaction-tested on an Android 15 ARM64 emulator. See [GitHub issue #2](https://github.com/lyuan07/pocket-grove/issues/2) for the touch-board acceptance criteria.

Creature progression, analytics, ads, chance mechanics, publishing, and finished art remain out of scope. The next milestone is the smallest creature-care loop that turns puzzle results into visible sanctuary progress.

Product decisions and evidence are tracked in the [Pocket Grove Notion project](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab).
