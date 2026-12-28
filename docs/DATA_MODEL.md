# AnimaLife — Data model and persistence

## Identity
Persistent entities use stable string IDs (UUIDs or namespaced content IDs). IDs must remain stable across sessions and must not depend on display names, list positions or Unity instance IDs.

## Character aggregate
The initial logical model is composed of:
- Identity: ID, display name, birth date and life state.
- Species/body: species definition ID, body scale category, coat/skin/feather/fur descriptors, color palette and optional mutation IDs.
- Personality: normalized Big Five dimensions and trait IDs.
- Motivation: goal, fear and habit IDs with runtime progress/state.
- Physiology: health state, needs and species-specific parameters.
- Activity: current action ID, target ID and action state.
- Social: relationship records keyed by other character IDs.
- Work/economy: job, skills, inventory and balance.
- History: ordered life-event records.

Runtime models may be richer than serialized DTOs. Never serialize UnityEngine objects or runtime references directly.

## Content definitions
Species, traits, jobs, events, biomes and action definitions are authored as ScriptableObjects. Each definition includes a stable ID, schema/content version, display name/localization key, validation rules and the data required by its owning system.

At load time, definitions are validated and converted to runtime-safe data. Missing required definitions produce diagnostics with the affected ID.

## Save envelope
Every save has a top-level envelope containing:
- schemaVersion — integer for migrations
- gameVersion — application version string
- savedAtUtc — UTC timestamp
- worldSeed — deterministic world seed
- payload — world and simulation state
- optional integrity/checksum metadata

Save files use JSON. The serialization layer owns encoding, file IO, atomic replacement and backup policy. Domain types do not perform file IO.

## Migration
- Keep migrations explicit and sequential (N to N+1).
- Never silently reinterpret an unknown future schema.
- Preserve unknown optional fields where feasible.
- Back up before replacing a save with a migrated representation.
- Test migrations with representative fixtures.

## Determinism
Persist the initial world seed and any random-stream state required to resume generation consistently. Avoid global UnityEngine.Random in domain code. A fixed seed should make generation and test scenarios reproducible.

## Validation
Validate IDs, numeric ranges, references, collection sizes and required fields at load boundaries. Return structured diagnostics; do not partially load invalid critical state.
