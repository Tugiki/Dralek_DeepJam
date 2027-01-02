using UnityEngine;
using System;

// Düþmanýn canýný, hasar almasýný ve ölümünü yönetir.
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private GameObject coinPrefab;

    private int currentHealth;

    // Düþmanýn birden fazla kez ölmesini engeller.
    private bool isDead;
    public bool IsDead => isDead;

    // Düþman öldüðünde ilgili sistemleri bilgilendirir.
    public static event Action OnEnemyKilled;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    // Düþmana gelen hasarý uygular.
    public void TakeDamage(int damage)
    {
        // Ölmüþ düþmanýn tekrar hasar almasýný engeller.
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log(
            gameObject.name +
            " hasar aldý! Kalan can: " + currentHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Düþmanýn ölüm iþlemlerini gerçekleþtirir.
    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.RegisterKill();

        // Düþmanýn bulunduðu konumda Coin oluþturur.
        if (coinPrefab != null)
        {
            CoinPickup.Drop(coinPrefab, transform.position);
        }
        else
        {
            Debug.LogWarning("Coin Prefab atanmamýþ!");
        }

        Debug.Log(gameObject.name + " yok edildi!");

        // Düþman ölümü eventini tetikler.
        OnEnemyKilled?.Invoke();

        // Düþman nesnesini sahneden kaldýrýr.
        Destroy(gameObject);
    }
}