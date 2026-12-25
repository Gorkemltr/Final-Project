using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("References")]
    public Animator animator;
    public PlayerMovement movement;
    public PlayerCombat combat;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

    [Header("Damage Settings")]
    public float invincibilityTime = 0.8f;
    public bool isDead = false;
    public bool isInvincible = false;

    private Color originalColor;

    void Awake()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        originalColor = spriteRenderer.color;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible)
        {
            return;
        }

        bool wasBlocking = combat.isBlocking;

        int finalDamage = combat.CalculateDamage(damage);

        currentHealth -= finalDamage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            if (!wasBlocking && !combat.isAttacking)
            {
                animator.SetTrigger("Hurt");
            }

            StartCoroutine(DamageEffect());
        }

        Debug.Log("Player HP: " + currentHealth);
    }

    IEnumerator DamageEffect()
    {
        isInvincible = true;

        spriteRenderer.color =
            new Color(1f, 0.35f, 0.35f);

        yield return new WaitForSeconds(0.12f);

        spriteRenderer.color = originalColor;

        yield return new WaitForSeconds(
            Mathf.Max(0f, invincibilityTime - 0.12f)
        );

        isInvincible = false;
    }

    void Die()
    {
        isDead = true;

        StopAllCoroutines();

        spriteRenderer.color = originalColor;

        combat.isDead = true;
        combat.isBlocking = false;
        combat.isAttacking = false;

        movement.canMove = false;

        rb.linearVelocity = new Vector2(
            0,
            rb.linearVelocity.y
        );

        animator.ResetTrigger("Attack");
        animator.ResetTrigger("HeavyAttack");
        animator.ResetTrigger("Hurt");
        animator.ResetTrigger("BlockHit");

        animator.SetBool("IsBlocking", false);
        animator.SetTrigger("Death");

        Debug.Log("PLAYER DEAD!");
    }
}