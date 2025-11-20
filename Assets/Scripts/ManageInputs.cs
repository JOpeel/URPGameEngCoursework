using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevel;

public class ManageInputs : MonoBehaviour
{

    private PlayerInputs playerInput;
    private PlayerInputs.DefaultMovementActions defaultMovement;
    private PlayerMovement movement;
    private PlayerLook look;
    
    // Start is called before the first frame update
    void Awake()
    {
        playerInput = new PlayerInputs();
        defaultMovement = playerInput.DefaultMovement;
        movement = GetComponent<PlayerMovement>();
        look = GetComponent<PlayerLook>();
        defaultMovement.Jumping.performed += ctx => movement.Jump();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        movement.ProcessMovement(defaultMovement.Moving.ReadValue<Vector2>());
        
    }
    void LateUpdate()
    {
        look.ProcessLook(defaultMovement.Looking.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        defaultMovement.Enable();
    }

    private void OnDisable()
    {
        defaultMovement.Disable();
    }

}
