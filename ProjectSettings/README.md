# ProjectSettings baseline

Unity generates and maintains most files in this directory. Open the project once
with Unity 2022.3.62f1 and apply the following settings in Project Settings:

- **Player / Other Settings:** company `AnimaLife`, product `AnimaLife`, package
  identifier `com.animalife.game`, version `0.1.0`.
- **Player / Resolution and Presentation:** windowed default, resizable window,
  landscape orientation, standalone Windows x86_64.
- **Player / Configuration:** IL2CPP for release builds; Mono may be used for
  faster local iteration. API Compatibility Level `.NET Standard 2.1`.
- **Editor:** Visible Meta Files; Asset Serialization = Force Text.
- **Graphics:** Universal Render Pipeline asset assigned as the default render
  pipeline asset; 2D Renderer configured for the URP asset.
- **Input:** Active Input Handling = Input System Package (New).
- **Quality:** create scalable desktop quality levels; avoid platform-specific
  gameplay assumptions.
- **Version Control:** Visible Meta Files and Force Text are required for stable
  Unity YAML metadata and reviewable scene/prefab changes.

The generated `ProjectSettings.asset` and URP renderer assets are intentionally
not fabricated in this bootstrap: Unity writes version-correct serialized data.
The next Unity-editor setup pass should commit the generated settings and assets.
