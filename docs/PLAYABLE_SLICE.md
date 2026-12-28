# Playable slice: first Unity scene

This milestone adds a small runtime slice, not the complete AnimaLife game.

## Create and run

1. Open the repository folder in Unity Hub with Unity **2022.3.62f1**.
2. Wait for package import and script compilation.
3. In the Unity menu choose **AnimaLife → Create Demo World**.
4. Save the scene if Unity asks, then press **Play**.
5. Click a resident to display its current needs in the HUD.

The scene creator writes `Assets/_Project/Scenes/AnimaLifeDemo.unity`. The world is generated at runtime, so the first scene intentionally contains only the bootstrap object.

## Included in this slice

- Seeded initial profile generation for a small population.
- Simple colored placeholder animal sprites and a meadow.
- Autonomous wandering and basic energy, hunger, social and happiness values.
- Basic needs-driven decisions and a click-to-inspect HUD.

## Known limitations

- Art is placeholder geometry, not final character models or animations.
- Needs and decisions are a first prototype; there is no full Utility AI, pathfinding, inventory, jobs, relationships, economy or life cycle yet.
- Runtime randomness after initial profile creation uses Unity's global random generator; full replay determinism is not implemented.
- This slice has not been compiled or run in a local Unity Editor in this environment. Validate it in the Editor before treating it as a tested build.
