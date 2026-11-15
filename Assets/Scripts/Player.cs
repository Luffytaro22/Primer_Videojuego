using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private static readonly int HitStateHash = Animator.StringToHash("hit");
    private static readonly int[] AttackStateHashes =
    {
        Animator.StringToHash("scythe_attack_side"),
        Animator.StringToHash("scythe_attack_side-overlay"),
        Animator.StringToHash("weapon_scythe_side")
    };

    public InputAction moveHorizontalAction;
    public InputAction jumpAction;
    public InputAction attackAction;

    [Header("Vida")]
    public int health = 100;
    public int projectileDamage = 10;

    [Header("Movimiento")]
    public float speed = 12f;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer[] childSpriteRenderers;
    private Collider2D[] scytheColliders;
    private Vector2[] scytheColliderOffsets;
    private bool facingRight;

    [Header("Salto")]
    public float jumpForce = 12f;
    public float checkRadius = 0.1f;

    [Header("Caida")]

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool hasJumped;
    private bool hasBeenHit;
    private bool isAttacking;
    private bool hasStartedAttackAnimation;
    private readonly HashSet<Collider2D> groundColliders = new HashSet<Collider2D>();
    private GameManager gameManager;

    private void OnEnable()
    {

        if (jumpAction == null)
        {
            jumpAction = new InputAction("Jump", InputActionType.Button);
        }

        if (jumpAction.bindings.Count == 0)
        {
            jumpAction.AddBinding("<Keyboard>/space");
        }

        if (attackAction == null)
        {
            attackAction = new InputAction("Attack", InputActionType.Button);
        }

        if (attackAction.bindings.Count == 0)
        {
            attackAction.AddBinding("<Keyboard>/e");
        }

        moveHorizontalAction.Enable();
        jumpAction.Enable();
        attackAction.Enable();
    }

    private void OnDisable()
    {
        moveHorizontalAction?.Disable();
        jumpAction?.Disable();
        attackAction?.Disable();
        groundColliders.Clear();
        isGrounded = false;
        isAttacking = false;
        hasStartedAttackAnimation = false;
        ConfigurarCollidersScythe(false);
    }

    private void OnDestroy()
    {
        moveHorizontalAction?.Dispose();
        jumpAction?.Dispose();
        attackAction?.Dispose();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        childSpriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        Transform scytheTransform = transform.Find("Layer_Scythe");
        if (scytheTransform == null)
        {
            Debug.LogError("Player no encuentra el objeto Layer_Scythe para orientar sus colliders.", this);
        }
        else
        {
            scytheColliders = scytheTransform.GetComponents<Collider2D>();
            scytheColliderOffsets = new Vector2[scytheColliders.Length];
            for (int i = 0; i < scytheColliders.Length; i++)
            {
                scytheColliderOffsets[i] = scytheColliders[i].offset;
            }

            if (scytheColliders.Length == 0)
            {
                Debug.LogError("El objeto Layer_Scythe no tiene colliders para orientar.", scytheTransform);
            }
        }

        facingRight = spriteRenderer != null && spriteRenderer.flipX;
        ActualizarOffsetsScythe();
        ConfigurarCollidersScythe(false);
        gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("Player no encuentra un GameManager para actualizar la vida.", this);
        }
    }

    void Update()
    {
        moveInput = moveHorizontalAction.ReadValue<Vector2>();

        if (isAttacking)
        {
            ActualizarEstadoDeAtaque();
        }

        if (!isAttacking && moveInput.x != 0f)
        {
            facingRight = moveInput.x > 0f;
        }

        ActualizarOffsetsScythe();

        if (jumpAction.WasPressedThisFrame() && isGrounded && !hasJumped && !isAttacking)
        {
            EjecutarSalto();
        }

        if (attackAction.WasPressedThisFrame() && isGrounded && !isAttacking && animator != null)
        {
            isAttacking = true;
            hasStartedAttackAnimation = false;
            animator.SetTrigger("attack");
            ConfigurarCollidersScythe(true);
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }

        bool isRunning = !isAttacking && Mathf.Abs(moveInput.x) > 0.01f;
        if (animator != null)
        {
            animator.SetBool("isRunning", isRunning);

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (hasBeenHit && stateInfo.shortNameHash == HitStateHash && stateInfo.normalizedTime >= 1f)
            {
                hasBeenHit = false;
                animator.SetBool("hasHit", false);
            }
        }

    }

    private void ActualizarEstadoDeAtaque()
    {
        bool attackAnimationActive = false;
        for (int layerIndex = 0; layerIndex < animator.layerCount; layerIndex++)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
            if (EsEstadoDeAtaque(stateInfo.shortNameHash))
            {
                attackAnimationActive = true;
            }

            if (animator.IsInTransition(layerIndex) &&
                EsEstadoDeAtaque(animator.GetNextAnimatorStateInfo(layerIndex).shortNameHash))
            {
                attackAnimationActive = true;
            }
        }

        if (attackAnimationActive)
        {
            hasStartedAttackAnimation = true;
        }
        else if (hasStartedAttackAnimation)
        {
            isAttacking = false;
            hasStartedAttackAnimation = false;
            ConfigurarCollidersScythe(false);
        }
    }

    private static bool EsEstadoDeAtaque(int stateHash)
    {
        foreach (int attackStateHash in AttackStateHashes)
        {
            if (stateHash == attackStateHash)
            {
                return true;
            }
        }

        return false;
    }

    private void ActualizarOffsetsScythe()
    {
        if (scytheColliders == null)
        {
            return;
        }

        float direction = facingRight ? 1f : -1f;
        for (int i = 0; i < scytheColliders.Length; i++)
        {
            if (scytheColliders[i] != null)
            {
                Vector2 offset = scytheColliderOffsets[i];
                offset.x = Mathf.Abs(offset.x) * direction;
                scytheColliders[i].offset = offset;
            }
        }
    }

    private void ConfigurarCollidersScythe(bool activos)
    {
        if (scytheColliders == null)
        {
            return;
        }

        foreach (Collider2D scytheCollider in scytheColliders)
        {
            if (scytheCollider != null)
            {
                scytheCollider.enabled = activos;
            }
        }
    }

    void LateUpdate()
    {
        foreach (SpriteRenderer childSpriteRenderer in childSpriteRenderers)
        {
            if (childSpriteRenderer != null)
            {
                childSpriteRenderer.flipX = facingRight;
            }
        }
    }

    void EjecutarSalto()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        hasJumped = true;
        isGrounded = false;
        groundColliders.Clear();
        animator.SetBool("hasJumped", hasJumped);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            isAttacking ? 0f : moveInput.x * speed,
            rb.linearVelocity.y
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ActualizarContactoConSuelo(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ActualizarContactoConSuelo(collision);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy 1 projectile"))
        {
            hasBeenHit = true;
            if (animator != null)
            {
                animator.SetBool("hasHit", hasBeenHit);
            }

            health = Mathf.Max(0, health - Mathf.Max(0, projectileDamage));
            if (gameManager != null)
            {
                gameManager.ActualizarIndicadorVida(health);
            }

            Destroy(other.gameObject);
            if (health == 0)
            {
                SceneManager.LoadScene("Level1");
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        groundColliders.Remove(collision.collider);
        isGrounded = groundColliders.Count > 0;
    }

    private void ActualizarContactoConSuelo(Collision2D collision)
    {
        bool tocaSuelo = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                tocaSuelo = true;
                break;
            }
        }

        if (tocaSuelo)
        {
            groundColliders.Add(collision.collider);
            if (rb.linearVelocity.y <= 0.1f)
            {
                hasJumped = false;
                animator.SetBool("hasJumped", hasJumped);
            }
        }
        else
        {
            groundColliders.Remove(collision.collider);
        }

        isGrounded = groundColliders.Count > 0;
    }

}
