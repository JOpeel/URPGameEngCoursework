using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity;
    public float speed = 5f;
    private bool grounded;
    public float gravity = -9.8f;
    public float jumpHeight = 3f;

    public Vector3 movementDirection = Vector3.zero;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        
        grounded = controller.isGrounded;
    }
    
    public void ProcessMovement(Vector2 input)
    {
        
        movementDirection.x = input.x;
        movementDirection.z = input.y;
        
        controller.Move(transform.TransformDirection(movementDirection) * speed * Time.deltaTime);
        

        playerVelocity.y += gravity * Time.deltaTime;

        if (grounded && playerVelocity.y < 0)
            playerVelocity.y = -2f;

        controller.Move(playerVelocity * Time.deltaTime);

        
    }

    public void Jump()
    {
        if (grounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }

    public bool getIsGrounded()
    {
        if (grounded)
        {
            return true;
        }
        return false;
    }
}
