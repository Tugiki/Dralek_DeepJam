using UnityEngine;

// Silahlarýn düþman öldürmeye baðlý pasiflerini yönetir.
[RequireComponent(typeof(PlayerHealth))]
public class WeaponEffects : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private WeaponData activeWeapon;

    // Pasif için gereken düþman sayýsýný takip eder.
    private int killCount;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (GameDataManager.Instance != null)
        {
            activeWeapon =
                GameDataManager.Instance.SelectedWeaponData;
        }
    }

    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilled += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilled -= HandleEnemyKilled;
    }

    // Bir düþman öldürüldüðünde silah pasifini kontrol eder.
    private void HandleEnemyKilled()
    {
        if (activeWeapon == null)
            return;

        switch (activeWeapon.passiveType)
        {
            case WeaponPassiveType.HealOnKills:
                HandleHealOnKills();
                break;
        }
    }

    // Belirlenen düþman sayýsýna ulaþýldýðýnda can yeniler.
    private void HandleHealOnKills()
    {
        int threshold = Mathf.Max(
            1,
            activeWeapon.passiveThreshold
        );

        killCount++;

        if (killCount < threshold)
            return;

        killCount = 0;

        int healAmount = Mathf.Max(
            0,
            Mathf.RoundToInt(activeWeapon.passiveValue)
        );

        playerHealth.Heal(healAmount);
    }
}