using UnityEngine;

public class ZombieMovement : MonoBehaviour
{
    [Header("Mouvement")]
    public float moveSpeed;
    public float jumpForce = 11f;
    public float fallGravityMultiplier = 2.5f;
    
    [Header("Détection")]
    public float detectionRange = 10f;      // Distance pour commencer à suivre
    public float attackRange = 1.5f;        // Distance pour attaquer
    public float groundCheckDistance = 0.1f; // Distance pour vérifier le sol
    
    [Header("Obstacles")]
    public float obstacleCheckDistance = 1f; // Distance pour détecter un obstacle
    public LayerMask obstacleLayer;          // Layer des obstacles/murs
    
    [Header("Composants")]
    public Rigidbody2D rb;
    public Animator animator;
    private SpriteRenderer sr;
    public Transform playerTransform;
    
    private bool isGrounded;
    private float defaultGravityScale;
    private bool canJump = true;
    private float jumpCooldown = 0.5f;
    private float jumpTimer = 0f;
    private bool isAttacking = false;
    private float attackCooldown = 1.5f;
    private float attackTimer = 0f;

    public int damageOnCollision = 8;
    public int damageAttack = 20;
    private LevelManager levelManager;
    
    enum EnemyState { Idle, Walk, Jump, Attack }
    private EnemyState currentState = EnemyState.Idle;

    void Awake()
    {
    moveSpeed = Random.Range(2f, 3f);
    playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    
    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        levelManager.AddZombie(); // On augmente le compteur quand il spawn

        sr = GetComponent<SpriteRenderer>();
        defaultGravityScale = rb.gravityScale;
        
        // Chercher le joueur automatiquement si pas assigné
        if (playerTransform == null)
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Détecter si le joueur est à proximité
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        
        // Mettre à jour les timers
        if (!canJump)
        {
            jumpTimer -= Time.deltaTime;
            if (jumpTimer <= 0)
                canJump = true;
        }
        
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
                isAttacking = false;
        }

        // Déterminer l'état de l'ennemi
        if (distanceToPlayer <= attackRange && isGrounded)
        {
            currentState = EnemyState.Attack;
        }
        else if (distanceToPlayer <= detectionRange)
        {
            // Vérifier s'il y a un obstacle devant
            if (IsObstacleAhead() && isGrounded && canJump)
            {
                currentState = EnemyState.Jump;
            }
            else
            {
                currentState = EnemyState.Walk;
            }
        }
        else
        {
            currentState = EnemyState.Idle;
        }

        // Exécuter l'action selon l'état
        ExecuteState(distanceToPlayer);
    }

    void FixedUpdate()
    {
        HandleGravity();
        HandleDamping();
        
        animator.SetFloat("Yvelocity", rb.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }

    private void ExecuteState(float distanceToPlayer)
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdle();
                break;
            case EnemyState.Walk:
                HandleWalk(distanceToPlayer);
                break;
            case EnemyState.Jump:
                HandleJump(distanceToPlayer);
                break;
            case EnemyState.Attack:
                HandleAttack();
                break;
        }
    }

    private void HandleIdle()
    {
        // Arrêter le mouvement
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsAttacking", false);
    }

    private void HandleWalk(float distanceToPlayer)
    {
        // Déterminer la direction vers le joueur
        float direction = playerTransform.position.x > transform.position.x ? 1 : -1;
        
        // Orientation du sprite
        sr.flipX = direction > 0;
        
        // Mouvement vers le joueur
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsAttacking", false);
    }

    private void HandleJump(float distanceToPlayer)
    {
        // Déterminer la direction vers le joueur
        float direction = playerTransform.position.x > transform.position.x ? 1 : -1;
        
        // Orientation du sprite
        sr.flipX = direction < 0;
        
        // Sauter par-dessus l'obstacle
        if (isGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(direction * moveSpeed, jumpForce);
            canJump = false;
            jumpTimer = jumpCooldown;
        }
        else
        {
            // En l'air, continuer à avancer
            rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        }
        
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsAttacking", false);
    }

    private void HandleAttack()
    {
        // Arrêter le mouvement
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        //animator.SetFloat("Speed", 0f);
        animator.SetBool("IsWalking", false);
        
        // Orienter vers le joueur
        float direction = playerTransform.position.x > transform.position.x ? 1 : -1;
        sr.flipX = direction > 0;

        animator.SetBool("IsAttacking", true);
        
    }

    private bool IsObstacleAhead()
    {
        // Vérifier s'il y a un obstacle devant
        float direction = playerTransform.position.x > transform.position.x ? 1 : -1;
        
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.right * direction,
            obstacleCheckDistance,
            obstacleLayer
        );
        
        return hit.collider != null;
    }

    private void HandleGravity()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = defaultGravityScale * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = defaultGravityScale;
        }
    }

    private void HandleDamping()
    {
        if (rb.linearVelocity.y < 0 && !isGrounded)
        {
            rb.linearDamping = 0.5f;
        }
        else
        {
            rb.linearDamping = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("death"))
        {
            levelManager.RemoveZombie();
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.transform.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.transform.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damageOnCollision);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    
    }

    // Fonction optionnelle pour infliger des dégâts au joueur
   private void AttackPlayer()
{
    PlayerHealth playerHealth = playerTransform.transform.GetComponent<PlayerHealth>();

    // Vérifier la distance entre l'ennemi et le joueur
    float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

    // Si le joueur est à proximité, lui infliger des dégâts
    if (distanceToPlayer <= attackRange)
    {

            playerHealth.TakeDamage(damageAttack);

    }
}
}