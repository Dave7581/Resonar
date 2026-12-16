using UnityEngine;
using UnityEngine.InputSystem; 

public class ControllerPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Gamepad.current ==null)
        {
            return;
        }

        Vector2 moveInput = Gamepad.current.leftStick.ReadValue();
        
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);

        transform.position +=movement * moveSpeed * Time.deltaTime;
    }
    
}
