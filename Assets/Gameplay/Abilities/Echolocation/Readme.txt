=====================
URP port (Unity 6, URP 17.7)
=====================
- SimpleSonarShader.shader is now URP Lit + an additive sonar ring glow.
  The material inspector is the normal URP Lit inspector (Base Map, Color, Smoothness...).
- Ring data is global: every material using SimpleSonarShader shows every ring.
  No per-renderer material copies are made (SRP Batcher compatible).
- Ring look (color, speed, width, range, texture) is set scene-wide with
  SimpleSonarShader_Settings, not on the material.
- Rings are drawn in the Forward / Forward+ rendering path.


=====================
How to Use
=====================
1. Use a material with the "SimpleSonarShader" shader on every
   object that should show the rings.
2. (Optional) Add SimpleSonarShader_Settings to any GameObject in the scene to change
   how the rings look. Pick a texture from "Ring Textures" for its Ring Texture field.
3. Start rings in one of these ways:
   - From code, anywhere:
       SimpleSonarShader_Rings.StartRing(worldPosition, intensity);
   - Add SimpleSonarShader_Object.cs to an object: it starts a ring OnCollisionEnter.
   - Parent-Child example: SimpleSonarShader_Parent + SimpleSonarShader_ExampleConfigureChildren
     on a parent object, see "SimpleSonarShader Example Parent" scene.

Intensity * Ring Range = how far a ring travels before fading out.
