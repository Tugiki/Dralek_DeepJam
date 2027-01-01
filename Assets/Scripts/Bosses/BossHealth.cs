using System;
using System.Collections;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Boss Health")]
    [SerializeField] private int maxHealth = 5;

    private BossAI knight;
    private GiantSlimeBossAI slime;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDefeated { get; private set; }
    public event Action BossDefeated;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        knight = GetComponent<BossAI>();
        slime = GetComponent<GiantSlimeBossAI>();
    }

    public void TakeDamage(int damage)
    {
        if (IsDefeated || damage <= 0)
            return;
        if (slime != null && !slime.CanTakeDamage)
            return;
        if (knight != null && knight.isActiveAndEnabled && knight.IsAttacking)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        IsDefeated = CurrentHealth == 0;
        if (slime != null)
            slime.OnAcceptedHit(IsDefeated);

        if (!IsDefeated)
            return;

        if (slime != null)
            StartCoroutine(FinishAfterHit());
        else
            BossDefeated?.Invoke();
    }

    private IEnumerator FinishAfterHit()
    {
        // Oyun durmadan önce son Hit animasyonu tamamlansın.
        yield return new WaitForSeconds(slime.HitDuration);
        BossDefeated?.Invoke();
    }
}
