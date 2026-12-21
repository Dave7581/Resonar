# RESONAR folder migration

Baseline `143e275bf557b250506b5ef63fd437cba72efdff` on `main`. Branch `refactor/project-folder-structure`. Paths below are relative to Assets. Folder entries represent folder identities. Each existing .meta followed its entry byte for byte.

| Before | After | Original GUID |
|---|---|---|
| `Diamond_Grid.mat` | `Art/Materials/Diamond_Grid.mat` | `e1bd2f53e42d06a4093091204b73bc6f` |
| `echolocation` | `Gameplay/Abilities/Echolocation` | `75ec799d396d82f458f2b9ec6fe35c55` |
| `Environment` | `Art/Environments` | `8c3df44ac14ff3e428b572a26c0ee708` |
| `GroundMaterial.mat` | `Art/Materials/GroundMaterial.mat` | `d3373563a59877f41b9022d329fb2d52` |
| `Scenes` | Unchanged | `109e9bdd0fcc649c5bc59085c35bdc83` |
| `Scripts` | `Gameplay/Player/Movement` | `d3557be1b29db7645b3134dcdf5ae3b3` |
| `Settings` | Unchanged | `0220aab0833d04faeb927d84ca6cc40c` |
| `URPDefaultResources` | Unchanged | `015d056e836ebc643b0e1943fe9b9543` |
| `echolocation/asets` | `Art/VFX/Echolocation` | `5e8f7b2051aee6d498abcbccb8119e81` |
| `echolocation/testScene` | `Dev/TestScenes` | `14cf1b894c3626446be492e09dbd9c65` |
| `Environment/Textures` | `Art/Environments/Textures` | `b02633175419b77458874ab78575a664` |
| `Scenes/SampleScene.unity` | Unchanged | `8c9cfa26abfee488c85f1582747f6a02` |
| `Scripts/CameraFollow.cs` | `Gameplay/Camera/CameraFollow.cs` | `8cca39bca1cd2f240a9e9f22b650086c` |
| `Scripts/ControllerPlayerMovement.cs` | `Gameplay/Player/Movement/ControllerPlayerMovement.cs` | `00063fe188b0db44d92a691aad68d9dd` |
| `Scripts/PlayerMovement.cs` | `Gameplay/Player/Movement/PlayerMovement.cs` | `e0bd0b1999c663d46893566b9844eae7` |
| `Settings/DefaultVolumeProfile.asset` | Unchanged | `3f9215ea0144899419cfbc0957140d3f` |
| `Settings/InputSystem_Actions.inputactions` | Unchanged | `2bcd2660ca9b64942af0de543d8d7100` |
| `Settings/Lit2DSceneTemplate.scenetemplate` | Unchanged | `d03ed43fc9d8a4f2e9fa70c1c7916eb9` |
| `Settings/Renderer2D.asset` | Unchanged | `424799608f7334c24bf367e4bbfa7f9a` |
| `Settings/Renderer3D.asset` | Unchanged | `b3bdb532cc768c9409756e82844d023d` |
| `Settings/Scenes` | Unchanged | `d574b2fb4661c408f80aa76c0182931f` |
| `Settings/UniversalRenderPipelineGlobalSettings.asset` | Unchanged | `93b439a37f63240aca3dd4e01d978a9f` |
| `Settings/UniversalRP.asset` | Unchanged | `681886c5eb7344803b6206f758bf0b1c` |
| `URPDefaultResources/DefaultRenderPipeline.asset` | Unchanged | `2730c2bfd9588d74782b124c9b999599` |
| `URPDefaultResources/Default_Forward_Renderer.asset` | Unchanged | `91dbc819795a09f4891ad5ff2eda9e11` |
| `echolocation/asets/Bouncy.physicMaterial` | `Art/Materials/Physics/Bouncy.physicMaterial` | `7fb94709487ca854c953360d66ede2b5` |
| `echolocation/asets/Readme.txt` | `Gameplay/Abilities/Echolocation/Readme.txt` | `d2b5fbd1d50f5d64ca3f7d0898a272b2` |
| `echolocation/asets/SimpleSonarRings.hlsl` | `Art/VFX/Echolocation/Shaders/SimpleSonarRings.hlsl` | `34c1e6e7195be344ea267fd8a35af6c4` |
| `echolocation/asets/SimpleSonarShader.shader` | `Art/VFX/Echolocation/Shaders/SimpleSonarShader.shader` | `1f5440df4ae7fe146a562e196f89d6ad` |
| `echolocation/asets/SimpleSonarShader_ExampleMaterial.mat` | `Art/VFX/Echolocation/Materials/SimpleSonarShader_ExampleMaterial.mat` | `06e99cf773032064a9bc0ca1f3108252` |
| `echolocation/asets/SimpleSonarShader_Object.cs` | `Gameplay/Abilities/Echolocation/SimpleSonarShader_Object.cs` | `d69754a57dd27f0468e06f91b44ab9f6` |
| `echolocation/asets/SimpleSonarShader_Rings.cs` | `Gameplay/Abilities/Echolocation/SimpleSonarShader_Rings.cs` | `56b85dba4b5d0774a88a875e3d41d7fa` |
| `echolocation/asets/SimpleSonarShader_Settings.cs` | `Gameplay/Abilities/Echolocation/SimpleSonarShader_Settings.cs` | `8c08aca3be9437d42ba7de1baff828bb` |
| `echolocation/asets/SonarRingTex_wave_noise_strong.png` | `Art/VFX/Echolocation/Textures/SonarRingTex_wave_noise_strong.png` | `c16202f1fe7ac8b409165b349da6afc3` |
| `echolocation/testScene/SonarShader.unity` | `Dev/TestScenes/SonarShader.unity` | `a7c4af7d269dd1d47b004abc8ea553ca` |
| `Environment/Textures/Glowing Diamond Grid Texture.png` | `Art/Environments/Textures/Glowing Diamond Grid Texture.png` | `20ae95ed9ed4f5844afd11e337b43307` |
| `Environment/Textures/Resonar_Seamless_Diamond_Grid.png` | `Art/Environments/Textures/Resonar_Seamless_Diamond_Grid.png` | `dc59940d551d9804292f77d574fe7184` |
| `Settings/Scenes/URP2DSceneTemplate.unity` | Unchanged | `2cda990e2423bbf4892e6590ba056729` |

## Verification

- SHA-256 comparison passed for all 98 baseline files under Assets, Packages and ProjectSettings. All original tracked files in those trees retained their Git blob IDs at the mapped paths.
- Git detected 40 exact renames, covering 17 asset files, 17 asset sidecars and six folder sidecars. Added 69 folder metadata files and 50 empty .gitkeep files. See [directory inventory](ProjectFolderStructure.md).
- All 107 metadata GUIDs were unique. Every asset and directory had its sidecar. Every sidecar had a target. No tracked prefabs existed.
- The serialized scan found 39 project GUID occurrences across scenes, materials, settings and related assets. All resolve to preserved identities. References outside the project GUID set, including package and engine references, were unchanged and require Editor validation.
- No old literal asset paths found in Assets, Packages or ProjectSettings. SampleScene stays enabled at the same build path. PlayerMovement and CameraFollow remain enabled, ControllerPlayerMovement disabled. The follow target file ID exists. The local sonar include resolves.
- Git LFS shell startup failed in the sandbox. The three PNG files matched the SHA-256 IDs in the original LFS pointers. The index reused those exact pointer blobs. No LFS configuration changes.
- Unity 6000.7.0f1 bundled Roslyn compiled all six scripts using the existing Bee response file with updated paths and temporary output. Zero errors. Warnings UAL0010 and UAL0013 concern static state in unchanged SimpleSonarShader_Rings.cs. No behavior change attempted.
- An isolated batch import encountered Unity Licensing Client connection timeouts. Editor import, shader rendering, Play Mode, device testing and player build remain unverified. See [test checklist](MigrationTestingChecklist.md).
- No package, version, renderer, input, assembly definition or Wwise changes. No Wwise integration identified in tracked assets or package manifests.

Coordinate outstanding feature branches using this map. Resolve rename conflicts by keeping the destination and original GUID, then reapply the feature edits. Avoid reintroducing the old paths.
- The batch run also reported a Burst compiler server pipe binding failure. A clean Editor run is required before merge. The local commit uses the verified index tree directly because the sandbox could not launch the Git LFS shell during normal commit refresh. No remote changes were made.
