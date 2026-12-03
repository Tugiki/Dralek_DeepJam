
using UnityEngine;

public class BossSlashWave : MonoBehaviour
{
    [Header("Wave Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float lifeTime = 5f;

    [Header("Player Damage")]
    [SerializeField] private int damage = 1;
    private Vector2 moveDirection = Vector2.left;
    private bool hasHitPlayer = false;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(
            moveDirection * moveSpeed * Time.deltaTime,
            Space.World
        );
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHitPlayer)
            return;


        if (other.CompareTag("Player"))
        {
            hasHitPlayer = true;

            PlayerHealth playerHealth =
                other.GetComponent<PlayerHealth>();
                
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Kýlýç dalgasý Player'a hasar verdi!");
            }
            else
            {
                Debug.LogWarning("Player üzerinde PlayerHealth bulunamadý!");
            }

            Debug.Log("Oyuncu kýlýç dalgasýna temas etti!");

            Destroy(gameObject);
        }

    }
}
