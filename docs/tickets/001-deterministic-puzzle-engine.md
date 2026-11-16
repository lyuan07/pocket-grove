# Build the deterministic 8×8 puzzle engine

## Outcome

A plain-C# engine can reproduce a run from a seed, validate piece placement, clear completed rows and columns simultaneously, calculate score and combo state, refresh three-piece trays, and detect game over without Unity or network dependencies.

## Parent project

- **Notion project:** [Pocket Grove](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab)
- **Repository:** Private `pocket-grove` repository; GitHub URL pending restored authentication.

## Problem and evidence

- **Problem:** UI, difficulty evaluation, save-state replay, and fairness analysis require stable gameplay rules that can be tested without rendering.
- **Evidence:** The approved project requires recorded seeds and reproducible difficult runs. The Block Blast research also showed why runtime behavior must be distinguished from packaged feature names.

## Requirements

- Use an 8×8 board by default.
- Represent pieces as immutable relative cell coordinates.
- Reject out-of-bounds and overlapping placements.
- Clear every completed row and column from a placement in one operation.
- Generate three-piece trays with a repository-owned deterministic random generator.
- Refresh the tray only after all three pieces are placed.
- Track score and consecutive clearing moves as combo state.
- Report game over only when no remaining tray piece has a legal placement.
- Keep the engine independent of Unity APIs, storage, analytics, ads, and networking.

## Non-goals

- Drag interaction, animation, audio, art, creature progression, saved games, adaptive assistance, analytics, ads, remote configuration, or mobile packaging.

## Acceptance criteria

- [x] The same nonzero seed produces the same piece sequence.
- [x] Overlapping and out-of-bounds placements are rejected without changing the board.
- [x] Rows and columns clear correctly, including a simultaneous row-and-column clear.
- [x] Score and combo changes are deterministic and covered by tests.
- [x] A new tray appears only after all three current pieces are placed.
- [x] Game over is true exactly when no remaining piece fits.
- [x] The engine compiles without Unity references.
- [x] All repository test scenarios pass.
- [x] Important edge cases are covered.
- [x] Project documentation records the implemented rules and verification command.

## Constraints

- Do not use or translate Block Blast source code, protected assets, or encrypted payloads.
- Do not add external runtime or test-package dependencies for this milestone.
- Do not connect live services or publish a build.

## Open questions

- None. Initial scoring is provisional but deterministic: placed cells plus 10 points per cleared line, plus 5 points for each combo step after the first consecutive clearing move.

## Verification plan

- **Automated:** Run `./scripts/test-engine.sh`; expect eight named scenarios to pass and a zero exit code.
- **Manual:** Review that the engine project contains no Unity or network dependencies.

## Approval

- **Status:** Approved for build
- **Approved by:** Linda Yuan
- **Approval date:** 2026-11-15


