# AnimaLife

**AnimaLife** — single-player 2D top-down life simulator about an evolving society of
anthropomorphic animals. The project targets Windows and uses Unity 2022.3 LTS with URP.

> **Development status:** repository foundation, technical documentation and the first
> engine-independent Core systems are committed. This is not yet a playable game and no
> Windows executable has been produced.

## Requirements

- Unity **2022.3.62f1** through Unity Hub
- Git and Git LFS
- Windows 10/11 for the target player build

## Open the project

1. Install Unity 2022.3.62f1 with Windows Build Support.
2. Install Git LFS and run `git lfs install`.
3. Clone this repository and open its root folder in Unity Hub.
4. Let Unity resolve packages and generate its local `Library/` directory.
5. The initial scene and player settings are still to be created. Do not expect a
   playable scene until the world/presentation milestones are implemented.

## Git workflow

- `main` — stable milestones and release tags.
- `develop` — integration branch.
- `feature/<short-name>` — individual features.
- Commit messages follow Conventional Commits.

Create feature branches from `develop`, then open a pull request back to `develop`.
Promote tested milestones from `develop` to `main`.

## GitHub Actions and Unity licensing

The workflows in `.github/workflows/` run EditMode/PlayMode tests and build a Windows
player. GameCI requires a valid Unity license configuration. For a Unity Personal
license, the `UNITY_LICENSE` Actions secret must contain the complete contents of the
activated `.ulf` license file; `UNITY_EMAIL` and `UNITY_PASSWORD` must match that
Unity account. See [docs/CI_SETUP.md](docs/CI_SETUP.md) before changing these secrets.

Never commit license files or credentials. GitHub does not reveal saved secret values,
so a successful secret creation alone does not prove that the contents are valid.

## Project layout

- `Assets/_Project/Scripts/Core/Domain/` — engine-independent domain primitives.
- `Assets/_Project/Scripts/Core/Application/` — simulation and persistence orchestration.
- `Assets/_Project/Scripts/Core/Infrastructure/` — JSON persistence adapter.
- `Assets/_Project/ScriptableObjects/` — future designer-authored data.
- `Assets/_Project/Tests/` — EditMode and PlayMode test assemblies.
- `docs/` — architecture, data model, decisions, roadmap and CI setup.

## Current milestone

See [docs/ROADMAP.md](docs/ROADMAP.md). A milestone is complete only after its
acceptance criteria and relevant verification are satisfied. Authored tests are not
reported as passing until a Unity test run finishes successfully.


## First Unity gameplay slice

The repository now includes a first runtime prototype. Follow [docs/PLAYABLE_SLICE.md](docs/PLAYABLE_SLICE.md) to create the demo scene from the Unity menu and run it. This is an early prototype with placeholder visuals, not the finished game.
