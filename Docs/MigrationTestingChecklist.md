# Migration acceptance checklist

Record tester, platform, branch SHA, device, result and Console output per test. Compare with 143e275 in a separate checkout using the same Unity 6000.7.0f1 installation and input devices. These checks are pending.

1. In a clean checkout of the migration commit, run git lfs pull and git lfs fsck. Confirm the three PNGs open as images. Open with the exact editor version. Decline upgrades. Wait for import. Check Console for missing scripts, GUID collisions, shader errors and new warnings.
2. Open Assets/Scenes/SampleScene.unity. Confirm CameraFollow has its target, PlayerMovement is enabled and ControllerPlayerMovement is disabled. Check the ground and grid materials and textures.
3. Enter Play Mode. Test W/A/S/D, diagonals, release to idle and left-stick movement. Compare camera-relative direction, speed and stick dead zone to baseline. Confirm the camera follows smoothly with the same offset during starts, turns and stops. Repeat after exiting and reentering Play Mode.
4. Open Assets/Dev/TestScenes/SonarShader.unity. Check the sonar settings, texture, shader, material and physics material assignments. Use the existing Forward or Forward+ renderer. Enter Play Mode and trigger collisions on an object with SimpleSonarShader_Object. Compare ring origin, expansion, color, texture, fade and overlapping rings. Check for pink surfaces and Console errors.
5. Verify Build Profiles lists only SampleScene enabled, with its original path. Make a development build outside the repository. Launch and repeat movement and camera checks. The sonar test scene stays outside the build.
6. Close Unity. Run git status --short and inspect any metadata, package or project settings changes. Report differences before merging. Verify Wwise separately if an integration exists in another checkout.
