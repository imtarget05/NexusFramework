# NexusFramework — Reusable Game Systems

**Status: Core library (8/8 .NET 8 checks) and microbenchmarks VERIFIED. Unity Editor workbench, Unity Test Runner (12 authored tests), and build pending Unity `6000.3.10f1` license.**

A standalone Unity 6 workbench and embedded reusable UPM package (`Packages/com.nexus.framework`). Architecturally inspired by modular framework patterns in [EllanJiang/GameFramework](https://github.com/EllanJiang/GameFramework); zero upstream code or assets copied.

## Modules
| Module | Behavior | Verified |
|---|---|---|
| `StateMachine<T>` | Explicit legal transition graph with `Changed` event; illegal edge leaves state unchanged | `.NET 8 CoreChecks` PASS |
| `ObjectPool<T>` | Bounded, identity-tracked pool (`ReferenceComparer<T>`); rejects foreign/double returns | `.NET 8 CoreChecks` PASS + 500k ops (`40B` alloc) |
| `EventBus` | Typed pub/sub with `IDisposable` tokens & safe snapshot unsubscribe during dispatch | `.NET 8 CoreChecks` PASS + 200k ops (`43.03ms`) |
| `Lifecycle` | Ordered start, reverse shutdown, rollback on failure, reentrancy & duplicate guards | `.NET 8 CoreChecks` PASS |
| `ResourceLeaseCache` | Reference-counted `Resources` leases; removes cache entry on last dispose | Source complete; Unity test pending |
| `RetryReadClient` | Cancellable GET with bounded retry on transient 5xx/429 classifications | `.NET 8 CoreChecks` PASS |
| Systems Workbench | In-editor/PlayMode interactive GUI for all modules | Requires Unity `6000.3.10f1` |

## Verified Results (2026-12-25)
- **`.NET 8 CoreChecks`**: **8/8 PASSED** (`dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release`).
- **Benchmarks** (Ubuntu 24.04, 4 vCPUs, .NET 8.0.34 Release):
  - `ObjectPool` 500,000 rent/return cycles: `51.34 ms`, `created=1`, `40 bytes` allocated on managed thread.
  - `EventBus` 200,000 snapshot dispatches: `43.03 ms`, `200,000` delivered.
- **Pending**: Unity EditMode (11 authored) & PlayMode (1 authored) tests and build require Unity `6000.3.10f1` with a valid license.

## Documentation
- [Architecture](ARCHITECTURE.md)
- [Technical Specification](docs/TECHNICAL_SPECIFICATION.md)
- [System Design Diagram](docs/SYSTEM_DESIGN_DIAGRAM.md)
- [Setup Guide](docs/SETUP_GUIDE.md)
- [Test Plan](docs/TEST_PLAN.md)
- [Test Results](docs/TEST_RESULTS.md)
- [Performance Report](docs/PERFORMANCE_REPORT.md)
- [Deployment Guide](docs/DEPLOYMENT_GUIDE.md)
- [Requirements Traceability Matrix](docs/RTM.md)
- [AGENTS.md](AGENTS.md)
- [LICENSE](LICENSE) · [NOTICE](NOTICE.md)

## Quick Verification
```bash
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release
```
