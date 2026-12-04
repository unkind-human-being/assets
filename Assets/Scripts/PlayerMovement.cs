using UnityEngine;
using PinePie.SimpleJoystick;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Joystick")]
    public JoystickController joystick;

    private Vector2 moveInput;

    void Update()
    {
        // ==========================================
        // DIALOGUE / PAUSE
        // Player cannot move while talking.
        // InteractionDetector still works separately.
        // ==========================================
        if (PauseController.IsGamePaused)
        {
            moveInput = Vector2.zero;

            // Stop movement animation
            animator.SetFloat("Xinput", 0f);
            animator.SetFloat("Yinput", 0f);
            animator.SetFloat("Speed", 0f);

            return;
        }

        // ==========================================
        // NORMAL MOVEMENT
        // ==========================================

        Vector2 keyboardInput = new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        );

        Vector2 joystickInput =
            joystick != null
                ? joystick.InputDirection
                : Vector2.zero;

        // Use joystick if it is active,
        // otherwise use keyboard.
        moveInput =
            joystickInput.magnitude > 0.1f
                ? joystickInput
                : keyboardInput;

        // Prevent faster diagonal movement.
        if (moveInput.magnitude > 1f)
        {
            moveInput.Normalize();
        }

        // ==========================================
        // SPRITE FLIP
        // ==========================================

        if (moveInput.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }

        // ==========================================
        // ANIMATION
        // ==========================================

        animator.SetFloat("Xinput", moveInput.x);
        animator.SetFloat("Yinput", moveInput.y);
        animator.SetFloat("Speed", moveInput.sqrMagnitude);
    }

    void FixedUpdate()
    {
        // ==========================================
        // IMPORTANT:
        // Completely stop Rigidbody during dialogue.
        // ==========================================
        if (PauseController.IsGamePaused)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * speed;
    }
}