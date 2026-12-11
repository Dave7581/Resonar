using UnityEngine;

/// Starts a sonar ring where this object collides with something.
public class SimpleSonarShader_Object : MonoBehaviour
{
    [Tooltip("Collision impulse is divided by this to get the ring intensity.")]
    public float impulseDivider = 10f;

    public void StartSonarRing(Vector4 position, float intensity)
    {
        SimpleSonarShader_Rings.StartRing(position, intensity);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Start sonar ring from the contact point
        StartSonarRing(collision.GetContact(0).point, collision.impulse.magnitude / impulseDivider);
    }
}
