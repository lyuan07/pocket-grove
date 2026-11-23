# Build log — 2026-11-22 — Pocket Grove — Unity settings portability

- **Status:** Verified for source portability
- **Customer/problem and hypothesis:** Pocket Grove had one untracked Unity package-manager settings file, so a fresh clone could differ from the working project. Tracking the durable project setting should make the repository reconstructable without adding generated Unity state.
- **What changed:** Added `unity/PocketGrove/ProjectSettings/PackageManagerSettings.asset` to Git, committed it at `7fdf795`, and pushed the active `codex/issue-2-unity-touch-board` branch to the private GitHub remote.
- **What was requested but not shipped:** No puzzle behavior, Unity scene, Android package, visual design, product status, or public release changed.
- **Decision/tradeoffs (and why):** Tracked the package-manager setting because it is durable project configuration. Continued excluding Unity caches, local user settings, .NET caches, APKs, build outputs, and logs.
- **Human work/time:** Not measured
- **Agent work/time:** Not measured
- **Model/API costs, infra costs, other:** No new paid infrastructure was added. Other costs: Not measured.
- **Tests actually run/results:** `git fsck --full` reported no repository corruption. A filename and history audit found no tracked APK, signing key, environment file, credential file, log, recording, or screenshot path. The largest historical blob was 25,942 bytes. A fresh clone of the pushed branch contained the tracked setting; `./scripts/test-engine.sh` passed 11/11 scenarios and `./scripts/test-unity-adapter.sh` passed 4/4 scenarios with zero build warnings or errors.
- **What failed/rework/risks:** The test commands emitted a macOS `CSSM_ModuleLoad()` warning but exited successfully. Unity editor validation and Android packaging were not rerun because no gameplay or scene files changed. The portable work remains on a feature branch rather than default `main`.
- **Business/user effect and baseline:** The active implementation branch is reproducible from GitHub without the previous untracked project setting. Product retention, creature appeal, and revenue remain Not measured.
- **Evidence:** [Private Pocket Grove repository](https://github.com/lyuan07/pocket-grove), commit `7fdf795`, fresh-clone test output, and this build log.
- **Confidentiality/publishing limits:** Private by default. Do not commit APKs, Unity caches, device logs, private screenshots, or licensed game assets.
- **Next smallest experiment:** Clone the active branch on the Mac Studio, install Unity `6000.3.28f1`, and run the .NET, Unity editor, and Android build checks.
- **Notion scorecard updated?** Yes. The versions page now records the tracked Unity setting, current remote head, and fresh-clone results, and it was fetched after the write.
