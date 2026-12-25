# NexusFramework — Architecture

## Overview
`NexusFramework` is an independently authored, reusable Unity 6 embedded package (`Packages/com.nexus.framework`) and demo workbench. It is architecturally inspired by modular game frameworks such as [GameFramework](https://github.com/EllanJiang/GameFramework) with zero copied upstream code or assets.

## Modules
| Module | Responsibility |
|---|---|
| `StateMachine<T>` | Explicit legal transition graph with `Changed` event; illegal edges leave state unchanged. |
| `ObjectPool<T>` | Bounded, identity-tracked single-threaded pool (`ReferenceComparer<T>`); rejects foreign/double returns. |
| `EventBus` | Typed pub/sub with `IDisposable` tokens and snapshot dispatch allowing safe mid-dispatch unsubscribe. |
| `Lifecycle` | Ordered service startup, reverse-order shutdown, rollback on partial startup failure, reentrancy & duplicate-registration guards. |
| `ResourceLeaseCache` | Reference-counted `Resources` leases; releases cache entry when last lease disposes. |
| `RetryReadClient` | Cancellable HTTP GET client with bounded retry on transient 5xx/429 classifications; never retries unsafe writes. |

## System Design Diagram
```mermaid
flowchart TB
    WB["Demo Systems Workbench (Assets/Demo)"]
    ED["DemoBuilder (Assets/Editor)"]
    subgraph PKG["Packages/com.nexus.framework"]
        FSM["StateMachine<T>"]
        POOL["ObjectPool<T>"]
        BUS["EventBus"]
        LC["Lifecycle (Rollback)"]
        RES["ResourceLeaseCache"]
        NET["RetryReadClient"]
    end
    WB --> FSM
    WB --> POOL
    WB --> BUS
    WB --> LC
    WB --> RES
    WB --> NET
    ED --> WB
```
