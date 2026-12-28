# AnimaLife — Decision log

Record decisions that affect architecture or scope here. Append new decisions with date, status and rationale. Reversals should update the original entry and add a follow-up note.

## 2026-12-28 — Initial project baseline

| ID | Decision | Status | Rationale |
|---|---|---|---|
| D-001 | Unity 2022.3.62f1 LTS | Accepted | Explicit baseline matching the project manifest. |
| D-002 | Universal Render Pipeline | Accepted | Supports the intended 2D rendering pipeline. |
| D-003 | 2D top-down simulation | Accepted | Clear MVP scope for a systemic world view. |
| D-004 | Windows first | Accepted | Keeps initial build and input scope focused. |
| D-005 | Single-player first | Accepted | Avoids networking complexity in the MVP. |
| D-006 | Simulation/domain independent from visuals | Accepted | Enables deterministic tests and future presentation changes. |
| D-007 | 50–200 active NPCs as a design target | Accepted, unverified | Must be validated by profiling; not a current performance claim. |
| D-008 | ScriptableObjects for authored definitions; versioned JSON for saves | Accepted | Separates authoring content from persistent runtime state. |
| D-009 | Seeded, injectable randomness | Accepted | Reproducible generation, debugging and tests. |
| D-010 | Interfaces and composition-root dependency wiring | Accepted | Reduces coupling and improves testability. |
| D-011 | Utility AI for initial autonomous decisions | Accepted | Explainable scoring and manageable MVP complexity. |
| D-012 | Stable IDs and schemas for mod-friendly content | Accepted | Enables extensible data without promising arbitrary code mods. |
| D-013 | GitHub Actions for Windows builds and EditMode/PlayMode tests | Accepted, pending validation | Automates checks; Unity licensing and project initialization must be configured. |
| D-014 | Application coordinates simulation and persistence through interfaces | Accepted | Domain stays independent of Unity and storage implementation. |
| D-015 | JSON save files use a restricted slot identifier and temporary-file replacement | Accepted | Prevents path traversal through slot names and reduces partial-write risk. |
| D-016 | JSON polymorphic type metadata is disabled for saves | Accepted | Avoids unsafe type activation from save-file content. |

## Constraints
- Do not claim a playable build until a Unity Editor build has completed and the artifact has been inspected.
- Do not mark CI as passing based on queue status; use the completed run result.
- Do not commit Unity-generated machine-specific files or credentials.
- Keep C# source files focused and generally below 400 lines.
- Prefer small, reviewable Conventional Commits.
