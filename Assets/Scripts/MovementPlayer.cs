using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    [Header("Mouvement")]
    public float moveSpeed = 5f;
    
    [Header("Saut")]
    public float jumpForce = 10f;
    public float fallGravityMultiplier = 2.5f;

    [Header("Attack")]
    public int attackDamage = 20;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.06f;
    public LayerMask enemyLayer; 
    
    [Header("Linear Damping")]
    public float normalDamping = 0f;
    public float fallingDamping = 0.5f;
    public BoxCollider2D playerCollider;
    
    [Header("Composants")]
    public Rigidbody2D rb;
    public Animator animator;
    private SpriteRenderer sr;
    
    private float horizontalInput;
    private bool jumpRequest;
    private bool attackrequest = false;
    private bool isGrounded;
    private float defaultGravityScale;
    private LevelManager levelManager;

    public static MovementPlayer instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance de MouvementPlayer dans la scène");
            return;
        }

        instance = this;
    }
    
    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        sr = GetComponent<SpriteRenderer>();
        defaultGravityScale = rb.gravityScale;
        attackrequest = false;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal") * moveSpeed;

        if (horizontalInput > 0) sr.flipX = false;
        if (horizontalInput < 0) sr.flipX = true;

        if (Input.GetButtonDown("Jump") && isGrounded)
            jumpRequest = true;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("La touche A a été pressée !");
            attackrequest = true;
        }
        if (attackrequest)
        {
          Invoke("StopAttack", attackCooldown); // durée de l'animation  
        }
        
            
    }

    public void Tp_respawn()
    {
        transform.position = new Vector2(0.54f, -1.83f);   
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput, rb.linearVelocity.y);

        float playerSpeed = Mathf.Abs(rb.linearVelocity.x);
        animator.SetFloat("Speed", playerSpeed);

        HandleJump();
        HandleGravity();
        HandleDamping(); 

        animator.SetFloat("Yvelocity", rb.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("isAttacking", attackrequest);
    }

    void CheckEnemyDistance()
{
    GameObject[] enemies = GameObject.FindGameObjectsWithTag("enemy");

    foreach (GameObject enemy in enemies)
    {
        float distance = Vector2.Distance(transform.position, enemy.transform.position);
        
        if (distance <= attackRange)
        {
            //ZombieHealth zombieHealth = enemy.GetComponent<ZombieHealth>();
            //if (zombieHealth != null)
            //{
             //   zombieHealth.TakeDamage(attackDamage);
            //}
            Destroy(enemy);
            levelManager.RemoveZombie();
        }
    }
}   



    void StopAttack()
    {
        attackrequest = false;
    }

    private void HandleJump()
    {
        if (jumpRequest)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpRequest = false;
        }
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
            rb.linearDamping = fallingDamping; 
        }
        else
        {
            rb.linearDamping = normalDamping; 
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}