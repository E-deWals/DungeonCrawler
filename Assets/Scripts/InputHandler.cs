using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XInput;

public class InputHandler : MonoBehaviour
{
    public PlayerController characterController;
    [SerializeField] private CinemachineInputAxisController inputController;

    private InputAction moveAction;
    private InputAction rightMouseButton;
    private InputAction escape;
    private InputAction attack;

    public event Action onEscape;
    public event Action<Vector2> onMove;
    public event Action onAttack;

    private void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rightMouseButton = InputSystem.actions.FindAction("RMB");
        escape = InputSystem.actions.FindAction("ESC");
        attack = InputSystem.actions.FindAction("Attack");

        escape.performed += EscapePressed;
        attack.performed += AttackPressed;

    }

    private void Update()
    {
        Vector2 movementVector = moveAction.ReadValue<Vector2>();
        
        characterController.Move(movementVector);

        bool isclicked = rightMouseButton.IsPressed();
        if (isclicked)
        {
            inputController.enabled = true;
            Cursor.visible = false;
        }
        else
        {
            inputController.enabled = false;
            Cursor.visible = true;
        }
    }

    private void EscapePressed(InputAction.CallbackContext context)
    {
        onEscape?.Invoke();
    }

    private void AttackPressed(InputAction.CallbackContext context)
    {
        onAttack?.Invoke();
    }

    


}
