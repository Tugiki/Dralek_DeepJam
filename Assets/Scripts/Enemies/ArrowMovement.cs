
using UnityEngine;

public class ArrowMovement : MonoBehaviour
{
    [Header("Ok Hareket Ayarlarý")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float destroyX = 10f;
    [SerializeField] private int damage = 1;

    private float direction = 1f;

    public void SetDirection(float newDirection)
    {
        direction = Mathf.Sign(newDirection);
    }

    private void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        if (Mathf.Abs(transform.position.x) >= destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
