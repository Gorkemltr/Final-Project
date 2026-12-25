using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Settings")]
    public Transform groundCheck;
    public float groundRadius = 0.12f;
    public LayerMask groundLayer;

    [Header("References")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    [Header("Player Status")]
    public bool isGrounded;
    public bool canMove = true;

    private float horizontal;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (canMove)
        {
            ReadInput();
        }
        else
        {
            horizontal = 0;
            jumpRequested = false;
        }

        if (horizontal > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontal < 0)
        {
            spriteRenderer.flipX = true;
        }

        UpdateAnimations();
    }

    void ReadInput()
    {
#if ENABLE_INPUT_SYSTEM

        Keyboard keyboard = Keyboard.current;

        horizontal = 0;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.aKey.isPressed ||
            keyboard.leftArrowKey.isPressed)
        {
            horizontal -= 1;
        }

        if (keyboard.dKey.isPressed ||
            keyboard.rightArrowKey.isPressed)
        {
            horizontal += 1;
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }

#else

        horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

#endif
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        ) != null;

        if (!canMove)
        {
            rb.linearVelocity = new Vector2(
                0,
                rb.linearVelocity.y
            );

            jumpRequested = false;
            return;
        }

        rb.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rb.linearVelocity.y
        );

        if (jumpRequested && isGrounded &&
            rb.linearVelocity.y <= 0.1f)
        {
            Jump();
        }

        jumpRequested = false;
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        isGrounded = false;
    }

    void UpdateAnimations()
    {
        animator.SetFloat(
            "Speed",
            Mathf.Abs(horizontal)
        );

        animator.SetBool(
            "IsGrounded",
            isGrounded
        );

        animator.SetFloat(
            "VerticalSpeed",
            rb.linearVelocity.y
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundRadius
            );
        }
    }
}