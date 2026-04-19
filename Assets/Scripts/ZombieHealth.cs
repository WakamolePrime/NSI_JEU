using UnityEngine;
using System.Collections;

public class ZombieHealth : MonoBehaviour
{
    public int maxHealth = 40;
    public int currentHealth;

    public bool isInvincible = false;
    public SpriteRenderer graphics;
    public float invincibilityFlashDelay = 0.15f;
    public float invincibilityTimeAfterHit = 0.5f;


    public bool isDead = false;

    public ZombieMovement zombie;
    private LevelManager levelManager;

    
    void Start()
    {
        levelManager.RemoveZombie();
        currentHealth = maxHealth;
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
            isInvincible = true;
            StartCoroutine(InvincibilityFlash());
            StartCoroutine(HandleInvincibilityDelay());
        }
    }

   
    public void Die()
    {
        Destroy(zombie.gameObject);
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
        Die();
        levelManager.RemoveZombie();
    }
}

    public IEnumerator HandleInvincibilityDelay()
    {
        yield return new WaitForSeconds(invincibilityTimeAfterHit);
        isInvincible = false;
    }


}
