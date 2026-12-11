using UnityEngine;

/// Central sonar ring buffer. Ring data is sent to all SimpleSonarShader materials as
public static class SimpleSonarShader_Rings
{
    // Must match SONAR_MAX_RINGS in SimpleSonarRings.hlsl.
    public const int MaxRings = 20;

    static readonly int HitPtsID    = Shader.PropertyToID("_SonarHitPts");
    static readonly int IntensityID = Shader.PropertyToID("_SonarIntensity");
    static readonly int ColorID     = Shader.PropertyToID("_SonarRingColor");
    static readonly int ParamsID    = Shader.PropertyToID("_SonarRingParams");
    static readonly int TexID       = Shader.PropertyToID("_SonarRingTex");

    static readonly Vector4[] positions   = new Vector4[MaxRings];
    static readonly float[]   intensities = new float[MaxRings];
    static int nextIndex;

    // Runs on every play-mode start, also when domain reload is disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRings()
    {
        Clear();
        // Defaults so rings are visible even without a SimpleSonarShader_Settings in the scene.
        ApplyLook(new Color(0.672f, 1f, 1f, 1f), 1f, 1f, 0.5f, 3f, null);
    }

    /// Starts a sonar ring at a world position. Bigger intensity = the ring travels further
    public static void StartRing(Vector3 position, float intensity)
    {
        // Same clock as _Time.y in URP (ScriptableRenderer uses Time.time in Play Mode)
        positions[nextIndex]   = new Vector4(position.x, position.y, position.z, Time.time);
        intensities[nextIndex] = intensity;
        nextIndex = (nextIndex + 1) % MaxRings;
        Upload();
    }

    /// Removes all active rings.
    public static void Clear()
    {
        for (int i = 0; i < MaxRings; i++)
        {
            positions[i]   = Vector4.zero;
            intensities[i] = 0f; // <= 0 marks an unused slot in the shader
        }
        nextIndex = 0;
        Upload();
    }

    public static void ApplyLook(Color ringColor, float colorIntensity, float speed, float width, float rangeScale, Texture ringTexture)
    {
        Shader.SetGlobalColor(ColorID, ringColor);
        Shader.SetGlobalVector(ParamsID, new Vector4(speed, width, rangeScale, colorIntensity));
        Shader.SetGlobalTexture(TexID, ringTexture != null ? ringTexture : Texture2D.whiteTexture);
    }

    static void Upload()
    {
        Shader.SetGlobalVectorArray(HitPtsID, positions);
        Shader.SetGlobalFloatArray(IntensityID, intensities);
    }
}
