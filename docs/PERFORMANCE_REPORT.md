# NexusFramework — Performance Report

**Execution Date:** 2026-12-25  
**Environment:** Ubuntu 24.04 Linux (`Unix 6.18.65.0`), 4 vCPUs, .NET 8.0.34 (Release build).

| Workload | Operations | Elapsed (ms) | Notes |
|---|---:|---:|---|
| `ObjectPool<object>` rent/return | 500,000 | 51.34 | `created=1`, only `40 bytes` allocated on managed thread |
| `EventBus` snapshot publish | 200,000 | 43.03 | `200,000` events delivered safely |

## Notes
- `ObjectPool` reused a single allocated instance across all 500,000 rent/return cycles with negligible GC pressure (40 bytes total).
- Unity PlayMode Profiler metrics (frame time, GC.Alloc per frame, Addressables load timings) require Unity `6000.3.10f1`.
