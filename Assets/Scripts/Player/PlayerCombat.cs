using UnityEngine;
using System.Collections;
using System.Collections.Generic;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public PlayerMovement movement;
    public SpriteRenderer spriteRenderer;
    public Transform attackPoint;

    [Header("Attack Settings")]
    public float attackRadius = 1f;
    public int lightDamage = 20;
    public int heavyDamage = 35;
    public LayerMask enemyLayer;

    [Header("Block Settings")]
    [Range(0f, 1f)]
    public float blockReduction = 0.8f;

    [Header("Player Status")]
    public bool isAttacking;
    public bool isBlocking;
    public bool isDead;

    private int currentDamage;
    private bool hasHit;
    private float attackPointX;

    void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        attackPointX = Mathf.Abs(
            attackPoint.localPosition.x
        );
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }

        UpdateAttackPoint();

        if (isAttacking)
        {
            return;
        }

        bool attackPressed = false;
        bool heavyPressed = false;
        bool blockHeld = false;

#if ENABLE_INPUT_SYSTEM

        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;

        if (mouse != null)
        {
            attackPressed =
                mouse.leftButton.wasPressedThisFrame;

            blockHeld =
                mouse.rightButton.isPressed;
        }

        if (keyboard != null)
        {
            heavyPressed =
                keyboard.leftShiftKey.isPressed ||
                keyboard.rightShiftKey.isPressed;
        }

#else

        attackPressed = Input.GetMouseButtonDown(0);
        blockHeld = Input.GetMouseButton(1);

        heavyPressed =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

#endif

        if (blockHeld && movement.isGrounded)
        {
            StartBlock();
        }
        else
        {
            StopBlock();
        }

        if (attackPressed &&
            movement.isGrounded &&
            !isBlocking &&
            movement.canMove)
        {
            if (heavyPressed)
            {
                HeavyAttack();
            }
            else
            {
                LightAttack();
            }
        }
    }

    void UpdateAttackPoint()
    {
        Vector3 point = attackPoint.localPosition;

        if (spriteRenderer.flipX)
        {
            point.x = -attackPointX;
        }
        else
        {
            point.x = attackPointX;
        }

        attackPoint.localPosition = point;
    }

    public void LightAttack()
    {
        if (isAttacking || isBlocking || isDead)
        {
            return;
        }

        StartCoroutine(
            AttackRoutine("Attack", lightDamage, 0.9f)
        );
    }

    public void HeavyAttack()
    {
        if (isAttacking || isBlocking || isDead)
        {
            return;
        }

        StartCoroutine(
            AttackRoutine("HeavyAttack", heavyDamage, 1.3f)
        );
    }

    IEnumerator AttackRoutine(
        string triggerName,
        int damage,
        float duration)
    {
        isAttacking = true;
        hasHit = false;
        currentDamage = damage;

        movement.canMove = false;

        animator.SetTrigger(triggerName);

        yield return new WaitForSeconds(duration);

        isAttacking = false;

        if (!isDead)
        {
            movement.canMove = true;
        }
    }

    public void DealDamage()
    {
        if (isDead || !isAttacking || hasHit)
        {
            return;
        }

        hasHit = true;

        UpdateAttackPoint();

        Collider2D[] enemies =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRadius,
                enemyLayer
            );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D enemy in enemies)
        {
            EnemyHealth health =
                enemy.GetComponentInParent<EnemyHealth>();

            if (health != null &&
                damagedEnemies.Add(health))
            {
                health.TakeDamage(currentDamage);
            }
        }
    }

    public void StartBlock()
    {
        if (isAttacking || isDead || isBlocking)
        {
            return;
        }

        isBlocking = true;
        movement.canMove = false;

        animator.SetBool("IsBlocking", true);
    }

    public void StopBlock()
    {
        if (!isBlocking)
        {
            return;
        }

        isBlocking = false;

        animator.SetBool("IsBlocking", false);

        if (!isDead && !isAttacking)
        {
            movement.canMove = true;
        }
    }

    public int CalculateDamage(int incomingDamage)
    {
        if (isBlocking)
        {
            animator.SetTrigger("BlockHit");

            return Mathf.RoundToInt(
                incomingDamage * (1f - blockReduction)
            );
        }
        else
        {
            return incomingDamage;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                attackPoint.position,
                attackRadius
            );
        }
    }
}