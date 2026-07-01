using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private LayerMask destroyTo;

    private float speed;
    private Vector2 direction;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (speed == 0)
            return;

        rb.linearVelocity = speed * direction * (Time.deltaTime * 100);
    }

    public void Move(float speed, Vector2 direction)
    {
        this.speed = speed;
        this.direction = direction;

        if (direction.normalized.x > 0) //face right
            sr.flipX = false; else 
        if (direction.normalized.x < 0) //face left
            sr.flipX = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((destroyTo & (1 << other.gameObject.layer)) != 0)
            Pool.instances.DestroyObject(this.gameObject);
    }
}
