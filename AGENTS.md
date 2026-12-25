# Agent rules
- Preserve existing source and user changes; no destructive force push.
- Original gameplay and assets; do not recreate commercial game content or misrepresent upstream ownership.
- Prefer explicit testable systems; keep game-thread Unity object work on main thread.
- No embedded credentials. Verify dependency/license constraints before publishing.
- Treat source/static checks as distinct from C# compilation, real gameplay, CI and profiling.
- Record command, commit, Unity version, logs and acceptance evidence; no invented metrics.
- First priority: import with pinned Unity, resolve compile failures, generate scene, verify play loop, run tests, build.
