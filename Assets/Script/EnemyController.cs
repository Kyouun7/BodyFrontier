using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Rigidbody2D rb;
    public float speed;
    private Transform playerTransform;
    public float damage;
    public float hitCooldown;
    private float lastHitTime;
    void Start()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
            playerTransform = FindFirstObjectByType<PlayerController>().transform;
        else
            playerTransform = transform;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;

        if(lastHitTime > 0)
        {
            lastHitTime -= Time.deltaTime;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && lastHitTime <= 0)
        {
            PlayerHealth.instance.TakeDamage(damage);

            lastHitTime = hitCooldown;
        }
    }
}
