# RESONAR project folders

Based on the organization guide, pages 12–15. Keep filenames and class names stable during moves. Move through the Unity Project window or move each asset and its .meta together with Unity closed. Keep folder metadata under source control. Remove an empty folder’s .gitkeep once it has tracked contents.

| Area | Responsibility |
|---|---|
| Core | Shared startup, services and events |
| Gameplay | Player, camera, enemies and feature-specific logic including echolocation |
| Systems | Reusable combat, interaction and persistence logic |
| UI | HUD, menus and presentation logic |
| Art | Visual content, environment textures, materials and VFX. Physics materials live under Materials/Physics. |
| Audio | Team-authored music, SFX and ambience. Preserve Wwise-managed locations. |
| Scenes | Playable scenes and maintained integration environments |
| ScriptableObjects | Authored configuration assets |
| External | Third-party code where vendor paths permit |
| Tools | Development utilities. Keep UnityEditor-only code under Editor. |
| Dev | Prototypes and standalone test scenes, including SonarShader |
| Settings and URPDefaultResources | Existing Unity configuration and templates. Leave in place. |

Keep SimpleSonarShader.shader and SimpleSonarRings.hlsl adjacent. The shader includes the file by name. Keep the example material and texture in the sibling VFX folders. Runtime sonar scripts and their readme live under Gameplay/Abilities/Echolocation.

## Directory inventory

```text
Assets/Art
Assets/Art/Animations
Assets/Art/Characters
Assets/Art/Environments
Assets/Art/Environments/Textures
Assets/Art/Materials
Assets/Art/Materials/Physics
Assets/Art/Props
Assets/Art/Textures
Assets/Art/VFX
Assets/Art/VFX/Echolocation
Assets/Art/VFX/Echolocation/Materials
Assets/Art/VFX/Echolocation/Shaders
Assets/Art/VFX/Echolocation/Textures
Assets/Audio
Assets/Audio/Ambient
Assets/Audio/Mixers
Assets/Audio/Music
Assets/Audio/SFX
Assets/Core
Assets/Core/Bootstrap
Assets/Core/DependencyInjection
Assets/Core/Events
Assets/Core/Managers
Assets/Core/Services
Assets/Dev
Assets/Dev/Experiments
Assets/Dev/Prototypes
Assets/Dev/TempAssets
Assets/Dev/TestScenes
Assets/Dev/TestScripts
Assets/External
Assets/External/Frameworks
Assets/External/Plugins
Assets/External/SDKs
Assets/Gameplay
Assets/Gameplay/AI
Assets/Gameplay/Abilities
Assets/Gameplay/Abilities/Echolocation
Assets/Gameplay/Camera
Assets/Gameplay/Enemies
Assets/Gameplay/GameRules
Assets/Gameplay/Player
Assets/Gameplay/Player/Movement
Assets/Gameplay/Weapons
Assets/Scenes
Assets/Scenes/Bootstrap
Assets/Scenes/Levels
Assets/Scenes/Menus
Assets/Scenes/Sandbox
Assets/Scenes/Test
Assets/ScriptableObjects
Assets/ScriptableObjects/Abilities
Assets/ScriptableObjects/Characters
Assets/ScriptableObjects/Items
Assets/ScriptableObjects/Settings
Assets/ScriptableObjects/Weapons
Assets/Settings
Assets/Settings/Scenes
Assets/Systems
Assets/Systems/Combat
Assets/Systems/Dialogue
Assets/Systems/Interaction
Assets/Systems/Inventory
Assets/Systems/Quests
Assets/Systems/SaveLoad
Assets/Systems/Skills
Assets/Tools
Assets/Tools/Build
Assets/Tools/Debug
Assets/Tools/Editor
Assets/Tools/Utilities
Assets/UI
Assets/UI/Animations
Assets/UI/Controllers
Assets/UI/HUD
Assets/UI/Menus
Assets/UI/Widgets
Assets/URPDefaultResources
```
