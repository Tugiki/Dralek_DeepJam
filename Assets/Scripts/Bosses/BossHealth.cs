
using UnityEngine;
using System;

public class BossHealth : MonoBehaviour
{
    [Header("Boss Health")]
    [SerializeField] private int maxHealth = 5;

    private int currentHealth;
    private bool isDefeated = false;

    public bool IsDefeated => isDefeated;

    public event Action BossDefeated;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        BossAI bossAI = GetComponent<BossAI>();

        if (isDefeated || damage <= 0)
            return;

        if (bossAI != null && bossAI.IsAttacking)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log(
            "Dev Þövalye hasar aldý! Kalan can: " +
            currentHealth
        );

        if (currentHealth <= 0)
        {
            DefeatBoss();
        }
    }


    private void DefeatBoss()
    {
        if (isDefeated)
            return;

        isDefeated = true;

        Debug.Log("Dev Þövalye yenildi!");

        BossDefeated?.Invoke();
    }
}
