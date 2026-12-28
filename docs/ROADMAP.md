# AnimaLife — Development roadmap

Status reflects committed implementation and verified results, not intended functionality.

## Stage 1 — Repository foundation
- [x] Repository structure and Unity package manifest
- [x] GitHub Actions workflow definitions
- [x] Git ignore/LFS attributes and contribution templates
- [ ] Verify workflows against a fully initialized Unity project

## Stage 2 — Technical documentation
- [x] Architecture boundaries and dependency direction
- [x] Decision log
- [x] Data model and persistence contract
- [x] Testing strategy
- [x] Milestones and acceptance criteria
- [x] CI licensing setup notes

## Stage 3 — Core runtime
- [x] Domain primitives and stable IDs
- [x] Simulation clock and tick scheduler
- [x] Seeded random abstraction
- [x] Typed event bus (event immutability remains a publisher contract)
- [x] Save repository interface and versioned envelope
- [x] Application runtime coordinator
- [x] JSON persistence adapter
- [x] EditMode tests authored for domain and persistence logic
- [ ] Execute tests in Unity Editor/CI and verify JSON adapter on target platform
- [ ] Add schema migration pipeline before changing the save schema
- Acceptance: deterministic unit tests; Domain has no UnityEngine dependency.

## Stage 4 — Character generation
- [ ] Species and body definitions
- [ ] Big Five personality values and traits
- [ ] Goals, fears, habits and backstory
- [ ] Seeded character generator
- Acceptance: equivalent input and seed produce equivalent profiles.

## Stage 5 — World foundation
- [ ] Grid/map representation and coordinates
- [ ] Buildings, zones and navigation graph
- [ ] Time/weather/environment data
- Acceptance: deterministic world creation and serializable world state.

## Stage 6 — Needs and autonomous behavior
- [ ] Needs model and decay
- [ ] Action definitions and utility scoring
- [ ] Decision scheduler and debug traces
- Acceptance: valid candidate selection and reproducibility under a fixed seed.

## Stage 7 — Society and economy
- [ ] Relationships and social memory
- [ ] Jobs, skills and schedules
- [ ] Inventory, currency and transactions
- Acceptance: invariant checks prevent invalid balances and relationship states.

## Stage 8 — Services and institutions
- [ ] Service definitions and availability
- [ ] Employment, education and care interactions
- Acceptance: services are data-driven and testable without scene objects.

## Stage 9 — Events and life history
- [ ] Event definitions and triggers
- [ ] Event resolution and history log
- Acceptance: random outcomes are reproducible and persisted.

## Stage 10 — Character editor
- [ ] Species/body selection
- [ ] Appearance and personality editing
- [ ] Validation and preview
- Acceptance: editor produces a valid character definition.

## Stage 11 — Presentation and UI
- [ ] World scene and camera
- [ ] Character selection and inspector
- [ ] Time controls, panels and notifications
- [ ] Debug overlays
- Acceptance: player can inspect and control the simulation through UI.

## Stage 12 — Quality and packaging
- [ ] EditMode and PlayMode coverage
- [ ] Windows build pipeline
- [ ] Save migration checks
- [ ] Performance profiling at 50–200 active NPCs
- [ ] Release checklist and artifact verification
- Acceptance: clean CI run and tested Windows artifact.

## Release gate
A stage is complete only when files are committed, acceptance criteria are met, and relevant tests have run. A repository scaffold is not a playable game.
