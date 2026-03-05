using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //Identificar el action map
    public InputActionAsset inputActions;

    //Elegimos nuestra acción
    private InputAction _jumpAction;
    
    private bool _isJumpPress;

    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        _jumpAction = inputActions.FindActionMap("Player").FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        if (_jumpAction.WasPressedThisFrame())
        {
            Debug.Log("Jump");
        }
        
    }
}
