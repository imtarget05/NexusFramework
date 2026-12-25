# NexusFramework — Technical Specification

- **Target Engine:** Unity `6000.3.10f1` (embedded UPM package `com.nexus.framework`).
- **Core Runtime Compatibility:** Pure C# core (`GameServices.cs`, `NetworkClient.cs`) compiles directly under **.NET 8** with zero Unity dependencies.
- **Safety Guarantees:**
  - `StateMachine<T>` enforces explicit adjacency matrix (`Allow(from, to)`).
  - `ObjectPool<T>` enforces `capacity > 0`, non-null unique factory instances, and identity-based busy/owned tracking (`HashSet<T>` with `RuntimeHelpers.GetHashCode`).
  - `EventBus` iterates over `list.ToArray()` snapshots and uses `Interlocked.Exchange` in disposable tokens for idempotent unsubscribe.
  - `Lifecycle` throws on reentrant transitions, rejects duplicate service registrations, and wraps rollback errors in `AggregateException`.
  - `RetryReadClient` checks cancellation tokens before every attempt and only retries explicitly classified transient GET failures.
