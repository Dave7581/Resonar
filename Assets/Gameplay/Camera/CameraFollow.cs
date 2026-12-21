using UnityEngine;

public class CameraFollow : MonoBehaviour


{
    public Transform target;
    public float smoothTime = 0.2f;

    private Vector3 offset;
    private Vector3 velocity = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - target.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset; 

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime

        );
    }
}
