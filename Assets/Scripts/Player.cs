using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 8f;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Salto")]
    public float jumpForce = 12f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float checkRadius = 0.1f;

    [Header("Caída")]
    public float maxFallSpeed = 15f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isTouchingWall;
    private float moveHorizontal;
    private bool canJump = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                checkRadius,
                groundLayer
            );
        }

        if (Keyboard.current != null)
        {
            moveHorizontal = 0f;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                moveHorizontal -= 1f;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                moveHorizontal += 1f;
            }

            if (spriteRenderer != null && moveHorizontal != 0f)
            {
                spriteRenderer.flipX = moveHorizontal > 0f;
            }

            bool noEstaSubiendo = rb.linearVelocity.y <= 0.1f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame
                && isGrounded
                && canJump
                && noEstaSubiendo)
            {
                EjecutarSalto();
            }
        }

        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }

        bool isRunning = Mathf.Abs(moveHorizontal) > 0.01f;
        if (animator != null)
        {
            animator.SetBool("isRunning", isRunning);
        }
    }

    void EjecutarSalto()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        canJump = false;
        isGrounded = false;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveHorizontal * speed,
            rb.linearVelocity.y
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!PerteneceAlSuelo(collision.gameObject))
        {
            return;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                canJump = true;
                return;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!PerteneceAlSuelo(collision.gameObject))
        {
            return;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) > Mathf.Abs(contact.normal.y))
            {
                isTouchingWall = true;
                return;
            }
        }

        isTouchingWall = false;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (PerteneceAlSuelo(collision.gameObject))
        {
            isTouchingWall = false;
            canJump = false;
        }
    }

    private bool PerteneceAlSuelo(GameObject objeto)
    {
        int layerBit = 1 << objeto.layer;
        return (groundLayer.value & layerBit) != 0;
    }
}