# NexusFramework — Verified Test Results

**Execution Date:** 2026-12-25  
**Environment:** Ubuntu 24.04 Linux, .NET 8.0.34.

## .NET 8 CoreChecks (8/8 PASSED)
Command: `dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release`
```text
PASS: FSM legal transitions
PASS: bounded object reuse
PASS: event unsubscribe
PASS: lifecycle order
PASS: rollback on failure
PASS: duplicate service rejected
PASS: transient GET retry
PASS: cancellation before network
All core checks passed.
```

## Pending
- Unity Test Runner (12 authored tests: 11 EditMode, 1 PlayMode) and build require Unity `6000.3.10f1` with a valid license.
