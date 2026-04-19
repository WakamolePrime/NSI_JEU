using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public bool isInvincible = false;
    public SpriteRenderer graphics;
    public float invincibilityFlashDelay = 0.15f;
    public float invincibilityTimeAfterHit = 1.5f;

    public HealthBar healthBar;

    public static PlayerHealth instance;
    public bool isDead = false;

    public MovementPlayer player;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance de PlayerHealth dans la scène");
            return;
        }

        instance = this;
    }
    
    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }


    void Update()
    {
        if(currentHealth <=0 && !isDead)
            {
                Die();
            }
        CheckIfFallenOffMap();
    }

    public void TakeDamage(int damage)
    {
        if(currentHealth <=0) return;
        if(!isInvincible)
        {
            currentHealth -= damage;
            healthBar.SetHealth(currentHealth);
            isInvincible = true;
            StartCoroutine(InvincibilityFlash());
            StartCoroutine(HandleInvincibilityDelay());
        }
    }

    public GameObject GameOverMenu;

    public void Respawn()
{
    isDead = false;
    player.Tp_respawn();
    MovementPlayer.instance.animator.SetBool("IsDead", false);
    Time.timeScale = 1f;
    isInvincible = false;
    currentHealth = maxHealth;
    healthBar.SetHealth(maxHealth);
    MovementPlayer.instance.enabled = true;
    Rigidbody2D rb = MovementPlayer.instance.rb;  
    rb.bodyType = RigidbodyType2D.Dynamic;
    rb.simulated = true;
    rb.linearVelocity = new Vector2(1f, rb.linearVelocity.y);
    MovementPlayer.instance.playerCollider.enabled = true;
}   
    public void Die()
    {
        if(isDead) return;
        isDead = true;
        Debug.Log("Le joueur est éliminé");
        MovementPlayer.instance.animator.SetBool("IsDead", true);
        MovementPlayer.instance.animator.SetTrigger("Die");

        StopAllCoroutines();
        graphics.color = new Color(1f,1f,1f,1f);

        if (MovementPlayer.instance != null)
        {
            MovementPlayer.instance.enabled = false;

            Rigidbody2D rb = MovementPlayer.instance.rb;
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
            rb.bodyType = RigidbodyType2D.Kinematic;
            MovementPlayer.instance.playerCollider.enabled = false;
        }

        StartCoroutine(ShowGameOver());
    }

    public IEnumerator InvincibilityFlash()
    {
        while (isInvincible)
        {
            graphics.color = new Color(1f, 1f, 1f, 0f);
            yield return new WaitForSeconds(invincibilityFlashDelay);
            graphics.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(invincibilityFlashDelay);
        }
    
    }

    private void CheckIfFallenOffMap()
{
    float deathHeight = -10f;

    if (transform.position.y < deathHeight)
    {
        Debug.Log("Le joueur est tombé dans le vide !");
        Die();
        isDead = true;
    }
}

    public IEnumerator HandleInvincibilityDelay()
    {
        yield return new WaitForSeconds(invincibilityTimeAfterHit);
        isInvincible = false;
    }

    IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(1f);
        GameOverMenu.SetActive(true);
        Time.timeScale = 0f;
    }
    





}
