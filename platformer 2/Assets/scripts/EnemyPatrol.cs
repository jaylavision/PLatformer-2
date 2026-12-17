using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator;

    public Transform pointLeft;
    public Transform pointRight;
    public float speed = 4f;

    public bool takingDamage = false;
    public bool isDead = false;

    private Transform currentPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        currentPoint = pointRight;
    }

    void Update()
    {
        if (currentPoint == null) return;

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f)
        {
            if (currentPoint == pointRight)
                currentPoint = pointLeft;
            else
                currentPoint = pointRight;
        }
        if (isDead) Destroy(gameObject); // added
        if (sprite != null && rb.linearVelocity.x != 0)
        {
            sprite.flipX = rb.linearVelocity.x < 0;
        }
    }

    void FixedUpdate()
    {
        if (currentPoint == null) return;

        if (currentPoint == pointRight)
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
    }
    public void GotHit()
    {
        animator.Play("enemy_death");
    }
}

