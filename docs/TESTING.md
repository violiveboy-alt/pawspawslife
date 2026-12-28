# AnimaLife — Testing strategy

## EditMode
EditMode tests validate pure domain/application behavior without entering Play Mode:
- Stable ID validation and value-object invariants
- Simulation clock progression and pause/speed behavior
- Seeded random reproducibility
- Event bus subscribe, dispatch and unsubscribe behavior
- Character generation constraints
- Utility scoring and deterministic tie-breaking
- Save envelope serialization, validation and migrations

Use fake clocks, deterministic random sources and in-memory repositories. Tests must not depend on wall-clock time or network access.

## PlayMode
PlayMode tests validate Unity integration:
- Project bootstrap and service composition
- Scene loading and initial world setup
- Input System wiring
- Camera and selection integration
- UI state reflecting simulation state
- Save/load integration using temporary test locations

Clean up created objects and temporary files even when assertions fail.

## Test conventions
- Name tests Method_Condition_ExpectedResult.
- Keep tests independent and deterministic.
- Assert behavior, not private implementation details.
- Use small fixtures and explicit seeds.
- Avoid long sleeps; use controlled clocks or frame yields.
- A failing test reports its input/seed and expected/actual values.

## CI
The repository defines separate EditMode and PlayMode workflow jobs. GitHub Actions needs a valid Unity license configuration and a Unity project that can be opened by the selected editor version. A queued workflow is not a passing workflow. Inspect failed job steps before diagnosing a failure.

## Performance
Do not claim NPC performance before profiling. Benchmark scenes should record hardware, build configuration, NPC count, simulation tick rate, frame time and allocations.
