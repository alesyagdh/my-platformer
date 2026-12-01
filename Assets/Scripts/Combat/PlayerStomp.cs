using UnityEngine;

public class PlayerStomp : MonoBehaviour
{
    [SerializeField] private Transform stompPoint;
    [SerializeField, Range(0.1f, 1f)] private float radius = 0.3f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private int damage = 10;
    [SerializeField] private float bounceForce = 9f;

    private Rigidbody2D body;
    private void Awake() => body = GetComponent<Rigidbody2D>();

    private void Update()
    {
        // Б'ємо тільки якщо реально падаємо
        if (body.linearVelocity.y >= -0.5f) return;

        Collider2D hit = Physics2D.OverlapCircle(stompPoint.position, radius, enemyLayer);
        if (hit == null) return;

        // Б'ємо тільки зверху (ноги вище центру ворога), а не при проході повз по землі
        if (stompPoint.position.y < hit.bounds.center.y) return;

        if (hit.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(damage, transform.position);
            body.linearVelocity = new Vector2(body.linearVelocity.x, bounceForce);
        }
    }
}