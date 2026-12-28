# AnimaLife

**AnimaLife** — single-player 2D top-down life simulator about an evolving society of
anthropomorphic animals. The project is built with Unity 2022.3 LTS and URP.

> Current milestone: repository foundation (Stage 1). Gameplay systems are introduced
> incrementally; this repository skeleton is not yet a playable MVP.

## Requirements

- Unity **2022.3.62f1** (Unity Hub)
- Git
- Git LFS (`git lfs install`)
- Windows 10/11 for the target build; the codebase is kept platform-independent

## Open the project

1. Install Unity 2022.3.62f1 with the Windows Build Support module.
2. Clone this repository and initialize LFS:
   ```bash
   git lfs install
   git clone <repository-url>
   cd AnimaLife
   ```
3. Open the `AnimaLife` folder in Unity Hub.
4. Let Unity resolve packages and generate its local `Library/` directory.
5. Open `Assets/_Project/Scenes/Bootstrap.unity` after the scene is added in a later stage.

## Git workflow

- `main` — stable milestones and release tags.
- `develop` — integration branch.
- `feature/<short-name>` — individual features.
- Commit messages follow Conventional Commits, e.g. `feat(core): add seeded rng service`.

Create feature branches from `develop`, then open a pull request back to `develop`.
Promote tested milestones from `develop` to `main`.

## GitHub Actions

The workflows in `.github/workflows/` run Unity tests and build a Windows player.
For a private Unity license activation, configure these repository Actions secrets:

- `UNITY_LICENSE` — Unity Personal/Pro license XML
- `UNITY_EMAIL` — Unity account email
- `UNITY_PASSWORD` — Unity account password (use a dedicated CI account if possible)

Do not put license data or credentials in the repository. The Windows build workflow
uploads an artifact; pushing a `v*` tag additionally creates a GitHub Release.

## Project layout

- `Assets/_Project/Scripts/` — runtime code, separated by domain.
- `Assets/_Project/ScriptableObjects/` — designer-authored data.
- `Assets/_Project/Scenes/` — game scenes.
- `Assets/_Project/Tests/` — EditMode and PlayMode tests.
- `docs/` — design, architecture, decisions and contribution rules.

## Status

See [docs/Roadmap.md](docs/Roadmap.md) once Stage 2 is added. Until then, the
implementation plan is tracked in the project brief and subsequent commits.
