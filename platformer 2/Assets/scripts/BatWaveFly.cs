using UnityEngine;

public class BatWaveFly : MonoBehaviour
{
    public float horizontalSpeed = 3f;
    public float patrolDistance = 4f;
    public float bobHeight = 0.75f;
    public float bobFrequency = 4f;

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
        float nextX = transform.position.x + direction * horizontalSpeed * Time.deltaTime;
        float offsetFromStart = nextX - startPos.x;

        if (offsetFromStart >= patrolDistance)
        {
            nextX = startPos.x + patrolDistance;
            direction = -1;
            if (spriteRenderer != null) spriteRenderer.flipX = true;
        }
        else if (offsetFromStart <= -patrolDistance)
        {
            nextX = startPos.x - patrolDistance;
            direction = 1;
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }

        
        float waveOffset = Mathf.Sin(Time.time * bobFrequency) * bobHeight;
        transform.position = new Vector3(nextX, startPos.y + waveOffset, transform.position.z);
    }
}