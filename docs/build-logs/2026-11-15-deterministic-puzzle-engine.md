# Build log — 2026-11-15 — Pocket Grove — deterministic puzzle engine

- **Status:** Verified
- **Customer/problem and hypothesis:** Pocket Grove needs reproducible puzzle rules before UI, creature progression, or monetization can be evaluated. Hypothesis: a Unity-independent C# engine can make every run replayable from its seed and keep later systems testable.
- **What changed:** Added an original 8×8 board engine, immutable piece definitions, a deterministic random generator, three-piece trays, legal-placement checks, simultaneous row and column clearing, provisional scoring and combos, tray refresh, and game-over detection. Added a dependency-free console test runner and project documentation.
- **What was requested but not shipped:** No Unity UI, Android build, creature progression, save system, analytics, simulated or live ads, remote configuration, art, sound, backend, or publishing. The private GitHub repository and issue remain pending because the local GitHub authentication is invalid and shared browser access is unavailable.
- **Decision/tradeoffs (and why):** Kept the game engine free of Unity and external package dependencies so rules can be compiled and verified before installing the larger Unity editor. Used a repository-owned xorshift32 generator so seed replay does not depend on framework-specific random behavior. Initial scoring is provisional but explicit and deterministic.
- **Human work/time:** Not measured
- **Agent work/time:** Not measured
- **Model/API costs, infra costs, other:** Not measured. Homebrew installed .NET 8.0.134 and reported 510.7 MB installed size.
- **Tests actually run/results:** `./scripts/test-engine.sh` passed eight scenarios: seed replay, rejected-placement immutability, row clear and score, simultaneous row-and-column clear, consecutive-clear combo and reset, tray refresh, exact game-over detection, and zero-seed rejection.
- **What failed/rework/risks:** The first test run could not write to the sandboxed user profile. The second attempted a NuGet service lookup even though the project has no package dependencies. Test state and package paths were redirected into the repository, and package sources were explicitly cleared. Unity compatibility has not been verified in the Unity editor because Unity is not installed.
- **Business/user effect and baseline:** Player behavior is not measured. This milestone reduces implementation risk but does not establish that the puzzle is fun, understandable, or commercially viable.
- **Evidence (commits/PR/issues/screenshots/user feedback):** Local source and passing test output; [Pocket Grove Notion project](https://app.notion.com/p/40a1a8cbee9381f583e2d1659e92d3ab).
- **Confidentiality/publishing limits:** Private by default. No public release or live service connection was made.
- **Next smallest experiment:** Restore GitHub authentication, create the private repository and approved issue, push this verified milestone, then install Unity and build the touch-interaction board using placeholder original art.
- **Notion scorecard updated?** Project record updated to `Decided`; milestone result not yet reconciled after the blocked GitHub creation.
