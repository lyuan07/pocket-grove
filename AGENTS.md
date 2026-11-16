# Pocket Grove instructions

## Purpose

Pocket Grove is an original, Android-first block-placement puzzle paired with a small creature sanctuary. Build the smallest measurable vertical slice before adding live ads, accounts, cloud services, or a content platform.

## Product boundaries

- Do not copy Block Blast code, assets, names, layouts, protected data, or hidden ad-linked difficulty behavior.
- Keep puzzle fairness independent of ad value, purchase history, device value, or predicted spending.
- Real ads, publishing, third-party account changes, and financial commitments require explicit human approval.
- Use original placeholder art until an original visual system is approved.
- Mark unmeasured outcomes `Not measured` and unknown facts `Unknown`.

## Engineering principles

- Keep the deterministic puzzle engine free of Unity APIs so it can be tested quickly.
- Treat ads, analytics, persistence, remote configuration, and UI as replaceable adapters.
- A failed or unavailable external service must not block the puzzle loop.
- Add tests for gameplay rules and important edge cases before connecting UI.
- Record each meaningful milestone in a dated build log.

