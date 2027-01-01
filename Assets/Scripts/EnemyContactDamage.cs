using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    [SerializeField] private Collider2D contactOnly;
    private Rigidbody2D enemyBody;
    private Collider2D playerBody;
    private float separationTime;

    private void Awake()
    {
        enemyBody = GetComponentInParent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryContact(other);
    }

    public void TryContact(Collider2D other)
    {
        if (other.isTrigger || !other.CompareTag("Player") ||
            !other.TryGetComponent(out PlayerHealth health))
            return;

        separationTime = 0f;
        if (playerBody != null)
            return;

        playerBody = other;
        health.TakeDamage(damage);
    }

    private void FixedUpdate()
    {
        if (playerBody == null)
            return;

        // Aynı düşmanın gövdesi ve silahı tek temas sayılır.
        if (contactOnly != null ? contactOnly.IsTouching(playerBody) : enemyBody.IsTouching(playerBody))
        {
            separationTime = 0f;
            return;
        }

        // Kısa fizik kesintileri ikinci bir vuruş üretmesin.
        separationTime += Time.fixedDeltaTime;
        if (separationTime >= 0.1f - 0.00001f)
            playerBody = null;
    }

    private void OnDisable()
    {
        playerBody = null;
    }
}
