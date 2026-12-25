using UnityEngine;

public class Fireball : MonoBehaviour
{
    [Header("Fireball Settings")]
    public float speed = 6f;
    public int damage = 10;
    public float lifeTime = 5f;

    private Rigidbody2D rb;
    private bool hasHit = false;

    private EnemyHealth owner;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(
        Vector2 direction,
        EnemyHealth shooter)
    {
        owner = shooter;

        rb.linearVelocity =
            direction.normalized * speed;
    }

    void Update()
    {
        if (owner != null && owner.isDead)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
        {
            return;
        }

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            hasHit = true;

            if (!playerHealth.isDead &&
                (owner == null || !owner.isDead))
            {
                playerHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
        else if (
            other.gameObject.layer ==
            LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}