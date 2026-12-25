using UnityEngine;
using System.Collections.Generic;

// Augment nesnesinin hareketini ve oyun içi etkileþimlerini yönetir.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerArrowMovement : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float destroyX = 10f;

    private Rigidbody2D rb;
    private float direction = 1f;

    // Daha önce iþlenen oyun nesnelerini saklar.
    private readonly HashSet<Component> processedTargets =
        new HashSet<Component>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetDirection(float newDirection)
    {
        direction = Mathf.Sign(newDirection);
    }

    private void FixedUpdate()
    {
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        Vector2 nextPosition = rb.position +
            Vector2.right * direction * speed *
            Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);

        if (Mathf.Abs(nextPosition.x) >= destroyX)
        {
            Destroy(gameObject);
        }
    }

    // Oyun içindeki can bileþenleriyle etkileþime girer.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            if (processedTargets.Add(enemy))
            {
                enemy.TakeDamage(1);
            }

            return;
        }

        BossHealth boss =
            other.GetComponentInParent<BossHealth>();

        if (boss != null && !boss.IsDefeated)
        {
            if (processedTargets.Add(boss))
            {
                boss.TakeDamage(1);
            }
        }
    }
}