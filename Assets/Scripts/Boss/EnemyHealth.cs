using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 300;
    public int currentHealth;

    [Header("Phase Settings")]
    public bool enablePhase2 = true;
    public int phase2Health = 200;
    public bool isPhase2 = false;
    public bool isTransforming = false;

    [Header("References")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;
    public Collider2D bodyCollider;

    [Header("Damage Effect")]
    public float flashDuration = 0.12f;

    [Header("Enemy Status")]
    public bool isDead = false;
    public bool isAttacking = false;

    private Color originalColor;
    private Color currentColor;

    private Coroutine flashRoutine;

    void Awake()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();

        originalColor = spriteRenderer.color;
        currentColor = originalColor;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isTransforming)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;

            if (enablePhase2 && !isPhase2)
            {
                StartCoroutine(TransformToPhase2());
            }
            else
            {
                Die();
            }
        }
        else
        {
            PlayDamageEffect();

            if (!isAttacking)
            {
                animator.SetTrigger("Hurt");
            }
        }

        Debug.Log(gameObject.name +
            " HP: " + currentHealth);
    }

    IEnumerator TransformToPhase2()
    {
        isTransforming = true;
        isAttacking = false;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Hurt");

        animator.SetBool("IsWalking", false);
        animator.SetTrigger("Hurt");

        Debug.Log("BOSS TRANSFORMING!");

        for (int i = 0; i < 10; i++)
        {
            spriteRenderer.color = Color.red;

            yield return new WaitForSeconds(0.1f);

            spriteRenderer.color = originalColor;

            yield return new WaitForSeconds(0.1f);
        }

        isPhase2 = true;

        maxHealth = phase2Health;
        currentHealth = phase2Health;

        currentColor = new Color(
            1f, 0.45f, 0.45f, 1f
        );

        spriteRenderer.color = currentColor;

        isTransforming = false;

        Debug.Log("PHASE 2 STARTED!");
    }

    void PlayDamageEffect()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(DamageFlash());
    }

    IEnumerator DamageFlash()
    {
        spriteRenderer.color =
            new Color(1f, 0.2f, 0.2f);

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = currentColor;

        flashRoutine = null;
    }

    void Die()
    {
        isDead = true;
        isAttacking = false;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        spriteRenderer.color = currentColor;

        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Hurt");

        animator.SetBool("IsWalking", false);
        animator.SetTrigger("Death");

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

        Debug.Log(gameObject.name +
            " has been defeated!");
    }
}