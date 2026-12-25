# NexusFramework — Requirements Traceability Matrix

| ID | Requirement | Implementation | Verification | Status |
|---|---|---|---|---|
| NF-01 | Finite State Machine with legal edge graph | `StateMachine<T>` | `CoreChecks` | Verified |
| NF-02 | Bounded Object Pool (no double/foreign return) | `ObjectPool<T>` | `CoreChecks` + bench (500k ops, 40B alloc) | Verified |
| NF-03 | Typed Event Bus with safe snapshot unsubscribe | `EventBus` | `CoreChecks` + bench (200k ops) | Verified |
| NF-04 | Guarded Lifecycle with rollback & reentrancy check | `Lifecycle` | `CoreChecks` | Verified |
| NF-05 | Cancellable GET Retry client | `RetryReadClient` | `CoreChecks` | Verified |
| NF-06 | Reference-counted resource lease cache | `ResourceLeaseCache` | Source complete; Unity test pending | Pending Unity |
| NF-07 | Demo workbench & Unity tests | `Assets/Demo`, `Assets/Tests` | Requires Unity `6000.3.10f1` | Pending Unity |
