# NexusFramework — Reusable Game Systems Package & Workbench

> **Recruiter Quick View:** Independently authored by **Mai Nguyen Binh Tan** (MIT License). Architecturally inspired by modular framework patterns in [EllanJiang/GameFramework](https://github.com/EllanJiang/GameFramework); **zero upstream code or assets copied.**

## Personal Contributions
- **Embedded UPM Package (`Packages/com.nexus.framework/Runtime/`)**:
  - `StateMachine<T>`: explicit legal transition graph; illegal transitions leave state unchanged.
  - `ObjectPool<T>`: bounded, identity-tracked (`ReferenceComparer<T>`) pool; rejects foreign/double returns.
  - `EventBus`: typed pub/sub with `IDisposable` tokens and safe snapshot unsubscribe during dispatch.
  - `Lifecycle`: ordered start, reverse shutdown, rollback on partial failure, duplicate-registration & reentrancy guards.
  - `ResourceLeaseCache`: reference-counted `Resources` leases.
  - `RetryReadClient`: cancellable GET client with bounded retries on transient 5xx/429 classifications.
- **Demo Workbench & Editor Tools (`Assets/Demo/`, `Assets/Editor/`)**: interactive Systems Workbench scene & generator.
- **Automated Tests & CI (`Tools/CoreChecks/`, `Assets/Tests/`, `.github/workflows/`)**: 8 license-free `.NET 8` core checks + 12 authored Unity tests (11 EditMode, 1 PlayMode).

## Verification Status (2026-12-25)
| Check | Status | Evidence |
|---|---|---|
| `.NET 8 CoreChecks` (8 checks) | **PASS (8/8)** | [GitHub Actions](https://github.com/imtarget05/NexusFramework/actions/runs/51786752846) |
| `.NET 8` Microbenchmarks (4 vCPUs, Release) | **MEASURED** | `ObjectPool`: 500,000 cycles in `51.34ms` (`created=1`, `40B` managed alloc); `EventBus`: 200,000 dispatches in `43.03ms` — *.NET 8 benchmark, not Unity Profiler* |
| Unity EditMode/PlayMode (12 tests), Workbench GUI, Profiler, Build | **PENDING** | Requires local Unity `6000.3.10f1` Editor + valid license |

## Documentation
[Architecture](ARCHITECTURE.md) · [Technical Specification](docs/TECHNICAL_SPECIFICATION.md) · [System Design Diagram](docs/SYSTEM_DESIGN_DIAGRAM.md) · [Setup Guide](docs/SETUP_GUIDE.md) · [Test Plan](docs/TEST_PLAN.md) · [Test Results](docs/TEST_RESULTS.md) · [Performance Report](docs/PERFORMANCE_REPORT.md) · [Deployment Guide](docs/DEPLOYMENT_GUIDE.md) · [RTM](docs/RTM.md) · [AGENTS.md](AGENTS.md) · [LICENSE](LICENSE) · [NOTICE](NOTICE.md)

## Quick Run
```bash
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release
```
