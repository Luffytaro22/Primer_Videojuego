using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private const float GroundGracePeriod = 0.12f;
    private const float JumpBufferPeriod = 0.12f;

    private static readonly string[] ScytheLayerObjectNames =
    {
        "Layer_Attack_1",
        "Layer_Attack_2",
        "Layer_Scythe_Left",
        "Layer_Scythe_Right"
    };

    private static readonly int HitStateHash = Animator.StringToHash("hit");
    private static readonly int[] AttackStateHashes =
    {
        Animator.StringToHash("scythe_attack_side"),
        Animator.StringToHash("scythe_attack_side-overlay"),
        Animator.StringToHash("weapon_scythe_side_Left"),
        Animator.StringToHash("weapon_scythe_side_Right")
    };

    public InputAction moveHorizontalAction;
    public InputAction jumpAction;
    public InputAction attackAction;

    public int projectileDamage = 10;
    public int spikeDamage = 10;

    [Header("Movimiento")]
    public float speed = 12f;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer[] childSpriteRenderers;
    private int scytheLeftLayerIndex = -1;
    private int scytheRightLayerIndex = -1;
    private bool facingRight;
    private GameObject[] scytheLayerObjects;

    [Header("Salto")]
    public float jumpForce = 12f;
    public float checkRadius = 0.1f;

    [Header("Caida")]

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool hasJumped;
    private float lastGroundedTime = float.NegativeInfinity;
    private float lastJumpPressedTime = float.NegativeInfinity;
    private bool hasBeenHit;
    private bool isAttacking;
    private bool hasStartedAttackAnimation;
    private readonly HashSet<Collider2D> groundColliders = new HashSet<Collider2D>();
    private PlayerHealth playerHealth;
    private GameManager gameManager;
    private AudioController audioController;
    private readonly List<AudioSource> registeredScytheSources = new List<AudioSource>();
    

    private void Awake()
    {
        audioController = GetComponent<AudioController>();
        scytheLayerObjects = new GameObject[ScytheLayerObjectNames.Length];
        for (int i = 0; i < ScytheLayerObjectNames.Length; i++)
        {
            Transform layer = transform.Find(ScytheLayerObjectNames[i]);
            if (layer == null)
            {
                Debug.LogError($"Player requiere el objeto hijo {ScytheLayerObjectNames[i]}.", this);
                continue;
            }

            scytheLayerObjects[i] = layer.gameObject;
            layer.gameObject.SetActive(false);

            foreach (AudioSource audioSource in layer.GetComponentsInChildren<AudioSource>(true))
            {
                AudioVolumeSettings.RegisterSource(audioSource, AudioVolumeChannel.SoundEffects);
                registeredScytheSources.Add(audioSource);
            }
        }
    }

    public void EnableScytheLayers()
    {
        foreach (GameObject layer in scytheLayerObjects)
        {
            if (layer != null)
            {
                layer.SetActive(true);
            }
        }
    }

    public void Respawn(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        moveInput = Vector2.zero;
        hasJumped = false;
        hasBeenHit = false;
        isAttacking = false;
        hasStartedAttackAnimation = false;
        groundColliders.Clear();
        isGrounded = false;
        lastGroundedTime = float.NegativeInfinity;
        lastJumpPressedTime = float.NegativeInfinity;

        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            animator.SetBool("hasJumped", false);
            animator.SetBool("hasHit", false);
            animator.ResetTrigger("attack");
            animator.ResetTrigger("attack_right");
            animator.ResetTrigger("attack_left");
        }
    }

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
        lastGroundedTime = float.NegativeInfinity;
        lastJumpPressedTime = float.NegativeInfinity;
        isAttacking = false;
        hasStartedAttackAnimation = false;
    }

    private void OnDestroy()
    {
        foreach (AudioSource audioSource in registeredScytheSources)
        {
            AudioVolumeSettings.UnregisterSource(audioSource);
        }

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

        facingRight = spriteRenderer != null && spriteRenderer.flipX;
        if (animator != null)
        {
            scytheLeftLayerIndex = animator.GetLayerIndex("Layer_Scythe_Left");
            scytheRightLayerIndex = animator.GetLayerIndex("Layer_Scythe_Right");
            if (scytheLeftLayerIndex < 0 || scytheRightLayerIndex < 0)
            {
                Debug.LogError("Player no encuentra las layers Layer_Scythe_Left y Layer_Scythe_Right.", this);
            }
            else
            {
                ActualizarCapaScythe();
            }
        }

        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("Player requiere un componente PlayerHealth.", this);
        }

        gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        if (GameManager.IsPaused)
        {
            return;
        }

        moveInput = moveHorizontalAction.ReadValue<Vector2>();

        if (isAttacking)
        {
            ActualizarEstadoDeAtaque();
        }

        if (!isAttacking && moveInput.x != 0f)
        {
            facingRight = moveInput.x > 0f;
        }

        if (jumpAction.WasPressedThisFrame())
        {
            lastJumpPressedTime = Time.time;
        }

        if (!hasJumped &&
            !isAttacking &&
            Time.time - lastGroundedTime <= GroundGracePeriod &&
            Time.time - lastJumpPressedTime <= JumpBufferPeriod)
        {
            EjecutarSalto();
        }

        if (attackAction.WasPressedThisFrame() && TieneCapasScytheActivas() &&
            isGrounded && !isAttacking && animator != null)
        {
            isAttacking = true;
            hasStartedAttackAnimation = false;
            ActualizarCapaScythe();
            animator.SetTrigger("attack");
            animator.SetTrigger(facingRight ? "attack_right" : "attack_left");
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

    private bool TieneCapasScytheActivas()
    {
        if (scytheLayerObjects == null)
        {
            return false;
        }

        foreach (GameObject layer in scytheLayerObjects)
        {
            if (layer == null || !layer.activeSelf)
            {
                return false;
            }
        }

        return true;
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

    private void ActualizarCapaScythe()
    {
        if (animator == null || scytheLeftLayerIndex < 0 || scytheRightLayerIndex < 0)
        {
            return;
        }

        animator.SetLayerWeight(scytheLeftLayerIndex, facingRight ? 0f : 1f);
        animator.SetLayerWeight(scytheRightLayerIndex, facingRight ? 1f : 0f);
    }

    public void PlayScytheLeftSound()
    {
        PlayScytheSound("Layer_Scythe_Left");
    }

    public void PlayScytheRightSound()
    {
        PlayScytheSound("Layer_Scythe_Right");
    }

    private void PlayScytheSound(string layerName)
    {
        Transform layer = transform.Find(layerName);
        AudioSource audioSource = layer != null ? layer.GetComponent<AudioSource>() : null;
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogError($"Player requiere un AudioSource con clip en {layerName}.", this);
            return;
        }

        audioSource.Play();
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
        if(audioController != null)
        {
            audioController.PlayJump();
        }

        lastGroundedTime = float.NegativeInfinity;
        lastJumpPressedTime = float.NegativeInfinity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        hasJumped = true;
        isGrounded = false;
        groundColliders.Clear();
        animator.SetBool("hasJumped", hasJumped);
    }

    void FixedUpdate()
    {
        if (!hasJumped &&
            Time.time - lastGroundedTime <= GroundGracePeriod &&
            rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        }

        rb.linearVelocity = new Vector2(
            isAttacking ? 0f : moveInput.x * speed,
            rb.linearVelocity.y
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Checkpoint"))
        {
            if (gameManager == null)
            {
                gameManager = FindAnyObjectByType<GameManager>();
            }

            if (gameManager != null)
            {
                gameManager.SetCheckpoint(transform);
            }
            else
            {
                Debug.LogError("Player no encuentra un GameManager para guardar el checkpoint.", this);
            }
        }

        ActualizarContactoConSuelo(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ActualizarContactoConSuelo(collision);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy 1 projectile") || other.CompareTag("Spike"))
        {
            hasBeenHit = true;
            if (animator != null)
            {
                animator.SetBool("hasHit", hasBeenHit);
            }

            if (playerHealth != null)
            {
                if (other.CompareTag("Enemy 1 projectile"))
                {
                    playerHealth.TakeDamage(projectileDamage);
                    Destroy(other.gameObject);
                }
                else if (other.CompareTag("Spike"))
                {
                    playerHealth.TakeDamage(spikeDamage);
                }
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
            lastGroundedTime = Time.time;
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
