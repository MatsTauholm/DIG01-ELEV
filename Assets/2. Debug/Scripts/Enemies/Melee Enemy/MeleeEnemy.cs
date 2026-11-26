using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    private Transform player;
    private Rigidbody2D rb;
    private Vector2 direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player != null)
        {
            direction = (player.position - transform.position).normalized;
        }
              
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }
}
