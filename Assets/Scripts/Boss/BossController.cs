using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Particle Effects")]
    public ParticleSystem bossCastFX;
    [Header("References")]
    public Transform player;
    public PlayerHealth playerHealth;
    public EnemyHealth bossHealth;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Projectile Settings")]
    public Fireball fireballPrefab;
    public Transform firePoint;

    [Header("Phase 1 Settings")]
    public float attackDelay = 3f;
    public float attackDuration = 1.5f;
    public int normalDamage = 10;
    public float normalSpeed = 6f;

    [Header("Phase 2 Settings")]
    public float phase2AttackDelay = 1.8f;
    public int phase2Damage = 15;
    public float phase2Speed = 8f;
    public float spreadAngle = 15f;

    private float firePointX;
    private bool projectileFired;

    void Awake()
    {
        bossHealth = GetComponent<EnemyHealth>();
        animator = GetComponent<Animator>();

        spriteRenderer =
            GetComponent<SpriteRenderer>();

        firePointX = Mathf.Abs(
            firePoint.localPosition.x
        );
    }

    void Start()
    {
        StartCoroutine(AttackRoutine());
    }

    void Update()
    {
        if (bossHealth.isDead ||
            playerHealth.isDead ||
            bossHealth.isTransforming)
        {
            return;
        }

        if (!bossHealth.isAttacking)
        {
            FacePlayer();
        }
    }

    void FacePlayer()
    {
        Vector3 point = firePoint.localPosition;

        if (player.position.x < transform.position.x)
        {
            spriteRenderer.flipX = false;
            point.x = -firePointX;
        }
        else
        {
            spriteRenderer.flipX = true;
            point.x = firePointX;
        }

        firePoint.localPosition = point;
    }

    IEnumerator AttackRoutine()
    {
        while (!bossHealth.isDead &&
               !playerHealth.isDead)
        {
            while (bossHealth.isTransforming)
            {
                yield return null;
            }

            float delay;

            if (bossHealth.isPhase2)
            {
                delay = phase2AttackDelay;
            }
            else
            {
                delay = attackDelay;
            }

            float timer = 0f;

            while (timer < delay)
            {
                if (bossHealth.isDead ||
                    playerHealth.isDead)
                {
                    yield break;
                }

                if (bossHealth.isTransforming)
                {
                    break;
                }

                timer += Time.deltaTime;

                yield return null;
            }

            if (bossHealth.isDead ||
                playerHealth.isDead)
            {
                yield break;
            }

            if (bossHealth.isTransforming)
            {
                continue;
            }

            FacePlayer();

            bossHealth.isAttacking = true;
            projectileFired = false;

            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Attack");

            yield return new WaitForSeconds(
                attackDuration
            );

            bossHealth.isAttacking = false;
        }
    }

    public void ShootFireball()
    {
        if (bossHealth.isDead ||
            playerHealth.isDead ||
            bossHealth.isTransforming ||
            projectileFired ||
            !bossHealth.isAttacking)
        {
            return;
        }

        projectileFired = true;
        if (bossCastFX != null)
        {
            bossCastFX.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            bossCastFX.Play();
        }

        Vector2 targetPosition =
            (Vector2)player.position +
            new Vector2(0f, 0.65f);

        Vector2 direction =
            (targetPosition -
            (Vector2)firePoint.position).normalized;

        if (bossHealth.isPhase2)
        {
            FireProjectile(direction, 0f);
            FireProjectile(direction, spreadAngle);
            FireProjectile(direction, -spreadAngle);
        }
        else
        {
            FireProjectile(direction, 0f);
        }
    }

    void FireProjectile(
        Vector2 direction,
        float angle)
    {
        Vector2 rotatedDirection =
            Quaternion.Euler(0f, 0f, angle)
            * direction;

        Fireball newFireball = Instantiate(
            fireballPrefab,
            firePoint.position,
            Quaternion.identity
        );

        if (bossHealth.isPhase2)
        {
            newFireball.damage = phase2Damage;
            newFireball.speed = phase2Speed;

            SpriteRenderer fireballSprite =
                newFireball.GetComponent<SpriteRenderer>();

            if (fireballSprite != null)
            {
                fireballSprite.color =
                    new Color(1f, 0.15f, 0.05f);
            }
        }
        else
        {
            newFireball.damage = normalDamage;
            newFireball.speed = normalSpeed;
        }

        newFireball.Initialize(
            rotatedDirection,
            bossHealth
        );
    }
}