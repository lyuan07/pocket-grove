# Pocket Grove

## Project summary

Pocket Grove is an original, Android-first block-placement puzzle paired with one creature sanctuary. The approved first vertical slice is one deterministic 8×8 endless run that later earns food for one creature with three growth stages; live ads remain out of scope until repeat play is measured.

## Problem and user

- **User:** Mobile puzzle players who want a quick, calming game with visible long-term progress.
- **Problem:** A score-only endless puzzle may lack an emotional reason to return, while content-heavy puzzle games are expensive for one person to operate.
- **Evidence:** Block Blast research shows a low-content endless loop and extensive monetization infrastructure. Pokémon Café ReMix, Best Fiends, and Puzzle & Dragons demonstrate puzzle-plus-character progression as a durable product pattern.
- **Baseline:** Not measured.

## Hypothesis

If an accessible block-placement run produces visible progress for a creature, players will be more likely to start another run because puzzle mastery and emotional collection reinforce each other.

## Why this belongs in Leverage Lab

The project tests whether one person using AI can build and operate a measurable mobile game without copying protected work or starting with a large content pipeline.

## Scope

**Current scope**

- A Unity 6.3 LTS portrait prototype that exposes the deterministic 8×8 engine through three draggable tray pieces, legal and illegal placement feedback, scoring, combos, line-clear feedback, tray refresh, game over, and restart.
- Android development builds for ARM64 using IL2CPP.

**Not in scope**

- Finished art, creature progression, saved games, analytics, real or simulated ads, accounts, cloud services, chance rewards, energy limits, live events, or publishing.

## Success measures

- **Primary measure:** A player can launch the Android build and place a tray piece on the board through touch input without runtime errors.
- **Supporting measures:** Gameplay rules and screen-to-grid mapping remain deterministic under automated tests.
- **Measurement method:** Automated engine and adapter tests plus an Android emulator install, launch, render, and drag-placement smoke test.
- **Current result:** Eight engine scenarios and three adapter scenarios pass. On Android, one deterministic run reached game over after 26 moves at score 121; invalid placement left score, move count, and board state unchanged; line-clear and combo feedback matched the engine; and restart produced score 0, move 0, and a new nonzero seed. A Unity-editor full run and a simultaneous row-and-column clear render remain unverified. Player behavior remains not measured.

## Constraints and approval gates

- Keep the engine independent of Unity and external SDKs.
- Use no Block Blast source, assets, encrypted payloads, or copied identifiers.
- Require explicit approval before live ads, public distribution, purchases, or account changes.

## Current evidence

- [Pocket Grove Notion project](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab)
- Leverage Lab Block Blast static and runtime research dated 2026-10-31.

## Open questions and assumptions

- **Assumption:** Android is the first production platform.
- **Verified:** Unity hosts the prototype UI while the core engine remains plain C#.
- **Unknown:** Final visual identity, creature design, sound direction, and progression pacing.

## Next smallest milestone

- **Outcome:** The touch board passes its two remaining checks: a full run in the Unity editor and a rendered simultaneous row-and-column clear.
- **Why now:** Android lifecycle behavior is verified; these two checks are the remaining evidence required by GitHub issue #2.
- **Completion evidence:** Direct editor and rendered-clear evidence, followed by a reviewed merge.

## Execution tickets

- [GitHub issue #1 — deterministic 8×8 puzzle engine](https://github.com/lyuan07/pocket-grove/issues/1) — implemented and verified.
- [GitHub issue #2 — Unity touch-interaction board](https://github.com/lyuan07/pocket-grove/issues/2) — in progress; the Android lifecycle is verified and two checks remain.

## Build and outcome history

- `docs/build-logs/2026-11-15-deterministic-puzzle-engine.md` — deterministic engine verified and pushed to the private repository.
- `docs/build-logs/2026-11-18-unity-touch-board.md` — Unity board compiled, packaged, installed, and run to game over on Android; two acceptance checks remain open.
