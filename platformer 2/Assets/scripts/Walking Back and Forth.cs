using UnityEngine;

public class WalkingBackandForth : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float patrolDistance = 4f; // How far left and right from the starting point

    private Vector3 startPos;
    private int direction = 1; // 1 = right, -1 = left
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Move horizontally
        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        // Check bounds and reverse direction
        float offsetFromStart = transform.position.x - startPos.x;

        if (offsetFromStart >= patrolDistance)
        {
            direction = -1;
            if (spriteRenderer != null) spriteRenderer.flipX = true;
        }
        else if (offsetFromStart <= -patrolDistance)
        {
            direction = 1;
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }
    }
}