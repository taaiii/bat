using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovement movement;
    private PlayerAttack attack;

    private Vector2 moveInput;
    private bool jumpInput;
    private bool attackInput;
    private bool attackHeld;

    public PlayerInputActions inputActions;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Gameplay.Enable();

        inputActions.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;

        inputActions.Gameplay.Jump.performed += ctx => jumpInput = true;
        inputActions.Gameplay.Jump.started += ctx => movement.jumpHeld = true;
        inputActions.Gameplay.Jump.canceled += ctx => movement.jumpHeld = false;

        /*inputActions.Gameplay.Attack.performed += ctx => attackInput = true;
        inputActions.Gameplay.Attack.started += ctx => attackHeld = true;
        inputActions.Gameplay.Attack.canceled += ctx => attackHeld = false;*/
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Disable();
    }

    private void Update()
    {
        // à⁄ìÆÅEÉWÉÉÉìÉvã÷é~íÜÇÕé~ÇﬂÇÈ
        if (attackHeld)
        {
            movement.StopHorizontal();
            jumpInput = false;
        }
        else
        {
            movement.Move(moveInput.x);
            movement.Jump(jumpInput);
        }

        jumpInput = false;

        /*if (attackHeld)
        {
            attack.UpdateChargeDirection(moveInput);
            attack.HoldAttack(Time.deltaTime);
        }
        else if (attackInput)
        {
            attack.StartAttack();
            attackInput = false;
        }

        if (!attackHeld && attack.IsCharging)
            attack.ReleaseChargedAttack();*/
    }
}
