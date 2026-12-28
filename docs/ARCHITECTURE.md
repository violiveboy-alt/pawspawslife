# AnimaLife — Architecture

## Product boundary
AnimaLife is a single-player, 2D top-down life simulation about anthropomorphic animal characters. The first target platform is Windows. The project targets Unity 2022.3.62f1 with URP. The simulation must remain independent from rendering so it can be tested and advanced without scene presentation.

## Runtime layers
1. **Presentation** — scenes, views, UI, animation and camera. Presentation reads model state and sends player commands; it does not own simulation rules.
2. **Application** — bootstrap, use cases, orchestration, time progression, commands and save/load.
3. **Domain** — characters, needs, personality, physiology, relationships, jobs, economy, events and world rules. Domain code must not reference UnityEngine.
4. **Infrastructure** — JSON serialization, random source adapters, file storage, Addressables and Unity-specific integrations.

Dependencies point inward. Domain must not depend on Presentation or Infrastructure.

## Assembly plan
Introduce assembly definitions with the first code stage:
- AnimaLife.Domain
- AnimaLife.Application (references Domain)
- AnimaLife.Infrastructure (references Domain and Application)
- AnimaLife.Presentation (references Application and Domain)
- EditMode and PlayMode test assemblies

## Core contracts
- Simulation time advances through an explicit clock/tick API.
- Randomness is injected and supports deterministic seeds.
- Systems depend on interfaces, not scene object lookups.
- Events are immutable messages.
- Save data is versioned and uses stable IDs, not Unity object references.
- Content definitions are authored as ScriptableObjects and validated at load time.

## Character simulation
A character is composed from identity, species/body definition, personality, needs, activity, relationships, inventory and life history. Each subsystem owns its invariants; the character aggregate must not become a dumping ground for every rule.

## AI
The initial decision model is utility-based. Candidate actions expose eligibility and a score. The scheduler evaluates at controlled simulation intervals, applies deterministic tie-breaking, and records the selected action for debugging. Navigation and animation execute actions but do not decide their utility.

## Scale and performance
The design target is 50–200 active NPCs. This is a target, not a current performance claim. Stagger low-priority updates, avoid per-frame allocations in hot loops, and profile before optimizing.

## Service access
Prefer constructor injection. A small composition root assembles services. A service locator may be used only at Unity integration boundaries; domain classes must not query a global locator.

## Error handling
Validate external data at boundaries. Invalid content produces actionable diagnostics and a safe failure. Async operations support cancellation and report failures to callers.

## Mod support
Public content definitions use stable identifiers and schema versions. Do not serialize assembly-qualified CLR type names as the only identity. Initial MVP mod support is data-driven; arbitrary code execution by mods is out of scope.

## Testing
Domain logic uses deterministic EditMode tests with fake clock/random/storage. PlayMode tests cover Unity integration, bootstrap, input and presentation wiring.
