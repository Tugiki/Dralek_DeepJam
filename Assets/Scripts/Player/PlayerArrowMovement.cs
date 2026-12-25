using UnityEngine;

// Augment'e ait geçici oyun nesnesinin hareketini yönetir.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerArrowMovement : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float destroyX = 10f;

    private Rigidbody2D rb;
    private float direction = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Oyun nesnesinin yatay hareket yönünü belirler.
    public void SetDirection(float newDirection)
    {
        direction = Mathf.Sign(newDirection);
    }

    private void FixedUpdate()
    {
        // Game Over durumunda hareketi durdurur.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
        {
            return;
        }

        // Fizik sistemi üzerinden yatay hareket saðlar.
        Vector2 nextPosition = rb.position +
            Vector2.right * direction * speed *
            Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);

        // Ekran sýnýrýný geçen nesneyi temizler.
        if (Mathf.Abs(nextPosition.x) >= destroyX)
        {
            Destroy(gameObject);
        }
    }
}