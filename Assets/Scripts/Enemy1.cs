using System;
using System.Collections;
using UnityEngine;

public class Enemy1 : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2f;
    public float patrolDistance = 3f;

    [Header("Ataque")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 8f;
    public float projectileDelay = 0.25f;
    public float attackCooldown = 2f;
    public float projectileSpawnOffset = 1.2f;
    public float projectileLifetime = 8f;

    [Header("Vida")]
    public float maxHealth;
    [SerializeField] private bool firstEncounterDialogueEnabled;
    private float firstEncounterDialogueDistance = 8f;
    private float currentHealth;
    public event Action<Enemy1> Defeated;
    public bool IsDefeated { get; private set; }

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Transform player;
    private float startX;
    private int direction = -1;
    private int lastAttackLoop = -1;
    private float nextAttackTime;
    private Coroutine pendingAttackCoroutine;
    private RigidbodyConstraints2D initialConstraints;
    private PlayerDialogueController playerDialogueController;
    private bool firstEncounterDialogueShown;
    private bool isTakingDamage;
    private bool hitAnimationStarted;
    private AudioController audioController;

    private static readonly int AttackStateHash = Animator.StringToHash("attack");
    private static readonly int HitStateHash = Animator.StringToHash("hit");

    private void Awake()
    {
        audioController = GetComponent<AudioController>();
        if (audioController == null)
        {
            Debug.LogError("Enemy1 requiere un Enemy1AudioController en el mismo objeto.", this);
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject != null ? playerObject.transform : null;
        startX = transform.position.x;
        currentHealth = maxHealth;
        nextAttackTime = Time.time + Mathf.Max(2f, attackCooldown);

        if (firstEncounterDialogueEnabled)
        {
            playerDialogueController = FindAnyObjectByType<PlayerDialogueController>();
            if (playerDialogueController == null)
            {
                Debug.LogError("Enemy1 no encuentra un PlayerDialogueController para el diálogo del primer encuentro.", this);
                firstEncounterDialogueEnabled = false;
            }
        }

        if (rb == null)
        {
            Debug.LogError("Enemy1 requiere un Rigidbody2D en el mismo objeto.", this);
            enabled = false;
            return;
        }

        initialConstraints = rb.constraints;

        if (spriteRenderer == null)
        {
            Debug.LogError("Enemy1 requiere un SpriteRenderer en el mismo objeto.", this);
            enabled = false;
            return;
        }

        spriteRenderer.flipX = false;

        if (animator == null)
        {
            Debug.LogError("Enemy1 requiere un Animator en el mismo objeto.", this);
        }

        if (projectilePrefab == null)
        {
            Debug.LogError("Enemy1 requiere un prefab de proyectil asignado.", this);
        }

        if (player == null)
        {
            Debug.LogError("Enemy1 no encuentra un objeto con el tag Player.", this);
        }
    }

    private void Update()
    {
        if (GameManager.IsPaused)
        {
            return;
        }

        if (firstEncounterDialogueEnabled && !firstEncounterDialogueShown && player != null &&
            Vector2.Distance(transform.position, player.position) <= firstEncounterDialogueDistance)
        {
            firstEncounterDialogueShown = true;
            playerDialogueController.QueueDialogue("Rio", "WHAT THE HELL IS THAT!?");
            playerDialogueController.QueueDialogue("Rio", "It throws some kind of projectile, I'd better avoid it.");
        }

        if (animator != null && player != null)
        {
            animator.SetFloat("playerRange", Vector2.Distance(transform.position, player.position));

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash == AttackStateHash)
            {
                int attackLoop = Mathf.FloorToInt(stateInfo.normalizedTime);
                if (attackLoop != lastAttackLoop)
                {
                    lastAttackLoop = attackLoop;
                    if (!isTakingDamage && pendingAttackCoroutine == null && Time.time >= nextAttackTime)
                    {
                        nextAttackTime = Time.time + projectileDelay + Mathf.Max(2f, attackCooldown);
                        pendingAttackCoroutine = StartCoroutine(LanzarProyectilConRetraso());
                    }
                }
            }
            else
            {
                lastAttackLoop = -1;
            }
        }
    }

    private IEnumerator LanzarProyectilConRetraso()
    {
        yield return new WaitForSeconds(projectileDelay);
        pendingAttackCoroutine = null;
        if (!isTakingDamage)
        {
            LanzarProyectil();
        }
    }

    private void LanzarProyectil()
    {
        if (projectilePrefab == null || player == null)
        {
            return;
        }

        float spawnDirection = player.position.x >= transform.position.x ? 1f : -1f;
        Vector3 spawnPosition = transform.position + Vector3.right * (spawnDirection * projectileSpawnOffset);
        GameObject projectileObject = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        Rigidbody2D projectileRb = projectileObject.GetComponent<Rigidbody2D>();

        if (projectileRb == null)
        {
            Debug.LogError("El prefab del proyectil requiere un Rigidbody2D.", projectileObject);
            Destroy(projectileObject);
            return;
        }

        Vector2 targetDirection = (Vector2)player.position - (Vector2)spawnPosition;
        projectileRb.gravityScale = 0f;
        projectileRb.linearVelocity = targetDirection.normalized * projectileSpeed;
        Destroy(projectileObject, projectileLifetime);
    }

    private void FixedUpdate()
    {
        if (isTakingDamage)
        {
            rb.linearVelocity = Vector2.zero;

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash == HitStateHash)
            {
                hitAnimationStarted = true;
            }
            else if (hitAnimationStarted && !animator.IsInTransition(0))
            {
                isTakingDamage = false;
                hitAnimationStarted = false;
                rb.constraints = initialConstraints;
            }

            return;
        }

        if (animator != null && animator.GetCurrentAnimatorStateInfo(0).shortNameHash == AttackStateHash)
        {
            if (player != null)
            {
                spriteRenderer.flipX = player.position.x > transform.position.x;
            }

            Vector2 attackVelocity = rb.linearVelocity;
            attackVelocity.x = 0f;
            rb.linearVelocity = attackVelocity;
            return;
        }

        float leftBoundary = startX - patrolDistance;
        float rightBoundary = startX + patrolDistance;
        float nextX = rb.position.x + direction * speed * Time.fixedDeltaTime;

        if (nextX <= leftBoundary)
        {
            rb.position = new Vector2(leftBoundary, rb.position.y);
            direction = 1;
        }
        else if (nextX >= rightBoundary)
        {
            rb.position = new Vector2(rightBoundary, rb.position.y);
            direction = -1;
        }

        Vector2 velocity = rb.linearVelocity;
        velocity.x = direction * speed;
        rb.linearVelocity = velocity;
        spriteRenderer.flipX = direction > 0;
    }

    public void ReduceHealth(float damage)
    {
        if (IsDefeated)
        {
            return;
        }

        currentHealth -= damage;
        if (pendingAttackCoroutine != null)
        {
            StopCoroutine(pendingAttackCoroutine);
            pendingAttackCoroutine = null;
        }

        if(currentHealth <= 0)
        {
            IsDefeated = true;
            if (audioController != null)
            {
                audioController.PlayDefeat();
            }

            Defeated?.Invoke(this);
            Destroy(gameObject);
            return;
        }

        if (audioController != null)
        {
            audioController.PlayHit();
        }

        if (animator != null)
        {
            isTakingDamage = true;
            hitAnimationStarted = false;
            rb.constraints = initialConstraints | RigidbodyConstraints2D.FreezePosition;
            rb.linearVelocity = Vector2.zero;
            animator.SetTrigger("isHit");
        }
    }

    public Animator GetAnimator()
    {
        return animator;
    }
}
