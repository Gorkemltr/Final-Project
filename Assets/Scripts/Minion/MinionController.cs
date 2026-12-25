using UnityEngine;
using System.Collections;

public class MinionController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public PlayerHealth playerHealth;
    public EnemyHealth health;
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Movement Settings")]
    public float moveSpeed = 2.5f;
    public float attackRange = 1.2f;

    [Header("Attack Settings")]
    public int attackDamage = 5;
    public float attackCooldown = 2f;
    public float attackDuration = 1.5f;

    private bool isAttacking;
    private bool hasDealtDamage;
    private float nextAttackTime;

    void Awake()
    {
        health = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        spriteRenderer =
            GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (health.isDead)
        {
            return;
        }

        if (playerHealth.isDead)
        {
            StopMoving();
            return;
        }

        if (isAttacking)
        {
            StopMoving();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        FacePlayer();

        if (distance > attackRange)
        {
            FollowPlayer();
        }
        else
        {
            StopMoving();

            if (Time.time >= nextAttackTime)
            {
                StartCoroutine(AttackRoutine());
            }
        }
    }

    void FacePlayer()
    {
        if (player.position.x < transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }
    }

    void FollowPlayer()
    {
        float direction = Mathf.Sign(
            player.position.x - transform.position.x
        );

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );

        animator.SetBool("IsWalking", true);
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(
            0,
            rb.linearVelocity.y
        );

        animator.SetBool("IsWalking", false);
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        health.isAttacking = true;
        hasDealtDamage = false;

        StopMoving();

        animator.ResetTrigger("Hurt");
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(
            attackDuration
        );

        isAttacking = false;
        health.isAttacking = false;

        nextAttackTime =
            Time.time + attackCooldown;
    }

    public void ShootFireball()
    {
        if (health.isDead ||
            playerHealth.isDead ||
            !isAttacking ||
            hasDealtDamage)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        bool facingPlayer = spriteRenderer.flipX
            ? player.position.x >= transform.position.x
            : player.position.x <= transform.position.x;

        if (distance <= attackRange + 0.15f &&
            facingPlayer)
        {
            hasDealtDamage = true;

            playerHealth.TakeDamage(attackDamage);

            Debug.Log("Minion attacked Player!");
        }
    }
}