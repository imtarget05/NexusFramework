# NexusFramework — Deployment & Integration Guide

## Embedding in Another Unity Project
Copy `Packages/com.nexus.framework` into the target project's `Packages/` folder or reference it via Git URL in `Packages/manifest.json`.

## CI/CD
- `.github/workflows/nexus-core-checks.yml` runs automatically on GitHub Actions using .NET 8 (no Unity license required).
- `.github/workflows/unity.yml` runs manually via `workflow_dispatch` with GameCI credentials configured by the owner.
