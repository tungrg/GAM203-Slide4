using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // private CharacterController characterController;
    
    private PlayerInput playerInput;
    private Transform playerTransform;

    void Start()
    {
        // characterController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        playerTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        // Example movement logic - replace with actual input handling
        Vector2 movementInput = playerInput.actions["Move"].ReadValue<Vector2>();
        playerTransform.Translate(new Vector3(movementInput.x, movementInput.y, 0) * Time.deltaTime * 5f);
    }
    
}
