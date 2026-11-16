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

- Deterministic 8×8 puzzle engine with three-piece trays, placement, simultaneous row and column clearing, scoring, combos, and game-over detection.

**Not in scope**

- Unity UI, finished art, creature progression, real ads, accounts, cloud saves, backend services, gacha, energy limits, live events, or publishing.

## Success measures

- **Primary measure:** Relevant gameplay-rule tests pass deterministically.
- **Supporting measures:** Playable-build replay rate, session length, fairness feedback, and creature interaction are not measured in this milestone.
- **Measurement method:** Automated engine tests now; permissioned playtesting after a playable build exists.
- **Current result:** Eight deterministic engine scenarios pass locally. Player behavior remains not measured.

## Constraints and approval gates

- Keep the engine independent of Unity and external SDKs.
- Use no Block Blast source, assets, encrypted payloads, or copied identifiers.
- Require explicit approval before live ads, public distribution, purchases, or account changes.

## Current evidence

- [Pocket Grove Notion project](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab)
- Leverage Lab Block Blast static and runtime research dated 2026-10-31.

## Open questions and assumptions

- **Assumption:** Android is the first production platform.
- **Assumption:** Unity will host the UI, while the core engine remains plain C#.
- **Unknown:** Final visual identity, creature design, sound direction, and progression pacing.

## Next smallest milestone

- **Outcome:** A compiled deterministic engine with passing tests for seed replay, placement, clearing, scoring, tray refresh, and game-over detection.
- **Why now:** Every later system depends on stable, replayable puzzle rules.
- **Completion evidence:** Test output, source commit, and an updated build log.

## Execution tickets

- [GitHub issue #1 — deterministic 8×8 puzzle engine](https://github.com/lyuan07/pocket-grove/issues/1) — implemented and verified.

## Build and outcome history

- `docs/build-logs/2026-11-15-deterministic-puzzle-engine.md` — deterministic engine verified and pushed to the private repository.
