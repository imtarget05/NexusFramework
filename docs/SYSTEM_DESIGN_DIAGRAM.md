# NexusFramework — System Design Diagram

```mermaid
stateDiagram-v2
    [*] --> Registered: Register(IGameService)
    Registered --> Starting: Start()
    Starting --> Running: All Start() succeed
    Starting --> RollingBack: Exception thrown
    RollingBack --> Stopped: Reverse Stop() completed
    Running --> Stopping: Stop() / Dispose()
    Stopping --> Stopped: Reverse Stop() completed
```
