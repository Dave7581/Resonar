using UnityEngine;

/// Scene-wide look of the sonar rings. Put one in the scene (any GameObject);
/// changes in the Inspector apply immediately, also in Play Mode.
[ExecuteAlways]
public class SimpleSonarShader_Settings : MonoBehaviour
{
    [ColorUsage(false, true)] public Color ringColor = new Color(0.672f, 1f, 1f, 1f);
    [Min(0f)] public float ringColorIntensity = 1f;
    [Tooltip("Units per second the ring expands.")]
    [Min(0f)] public float ringSpeed = 1f;
    [Tooltip("Thickness of the ring in world units.")]
    [Min(0.001f)] public float ringWidth = 0.5f;
    [Tooltip("Max ring distance = ring intensity * this value.")]
    [Min(0f)] public float ringRange = 3f;
    [Tooltip("Optional. One of the textures in 'Ring Textures'. White if empty.")]
    public Texture ringTexture;

    void OnEnable() => Apply();
    void OnValidate() => Apply();

    public void Apply()
    {
        SimpleSonarShader_Rings.ApplyLook(ringColor, ringColorIntensity, ringSpeed, ringWidth, ringRange, ringTexture);
    }
}
