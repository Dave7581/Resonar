#ifndef SIMPLE_SONAR_RINGS_INCLUDED
#define SIMPLE_SONAR_RINGS_INCLUDED

// Must match SimpleSonarShader_Rings.MaxRings in C#.
#define SONAR_MAX_RINGS 20

float4 _SonarHitPts[SONAR_MAX_RINGS];
// Ring strength; multiplied by range scale to get the max distance a ring travels. <= 0 = unused slot.
float  _SonarIntensity[SONAR_MAX_RINGS];

half4  _SonarRingColor;   // HDR color of the ring
float4 _SonarRingParams;  // x: speed, y: width, z: range scale, w: color intensity
TEXTURE2D(_SonarRingTex);
SAMPLER(sampler_SonarRingTex);

half3 SonarRingGlow(float3 positionWS)
{
    float speed      = _SonarRingParams.x;
    float width      = max(_SonarRingParams.y, 1e-4);
    float rangeScale = _SonarRingParams.z;

    half strongest = 0;

    UNITY_LOOP
    for (int i = 0; i < SONAR_MAX_RINGS; i++)
    {
        float4 hit   = _SonarHitPts[i];
        float  range = _SonarIntensity[i] * rangeScale;
        if (range <= 0)
            continue;

        float d      = distance(hit.xyz, positionWS);
        float radius = (_Time.y - hit.w) * speed;
        float inner  = radius - width;

        if (d < radius && d > inner)
        {
            float fade = 1.0 - d / range;
            if (fade > 0)
            {
                float posInRing = (d - inner) / width;

                // Sample the ring texture radially (same mapping as the original shader).
                float3 dir   = (positionWS - hit.xyz) / max(d, 1e-4);
                float  angle = acos(clamp(dir.x, -1.0, 1.0));
                half   tex   = SAMPLE_TEXTURE2D_LOD(_SonarRingTex, sampler_SonarRingTex, float2(1.0 - posInRing, angle), 0).r;

                strongest = max(strongest, (half)(fade * tex));
            }
        }
    }

    return _SonarRingColor.rgb * (strongest * _SonarRingParams.w);
}

#endif // SIMPLE_SONAR_RINGS_INCLUDED
