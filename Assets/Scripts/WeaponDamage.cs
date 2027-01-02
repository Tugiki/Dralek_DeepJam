using UnityEngine;

// Oyuncunun silahýnýn düþmanlara verdiði hasarý yönetir.
public class WeaponDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void Awake()
    {
        // Seçili silahýn hasar deðerini yükler.
        if (GameDataManager.Instance != null &&
            GameDataManager.Instance.SelectedWeaponData != null)
        {
            damage = Mathf.Max(
                1,
                GameDataManager.Instance.SelectedWeaponData.damage
            );
        }

        if (GameDataManager.Instance != null)
            damage += GameDataManager.Instance.WeaponDamageBonus;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Normal düþmana hasar verir.
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth =
                other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                Debug.Log("Weapon düþmana hasar verdi!");
            }

            return;
        }

        // Boss hasarýný mevcut BossHealth sistemine iletir.
        if (other.CompareTag("Boss"))
        {
            BossHealth bossHealth =
                other.GetComponentInParent<BossHealth>();

            if (bossHealth != null)
            {
                int previousHealth = bossHealth.CurrentHealth;
                bossHealth.TakeDamage(damage);
                if (bossHealth.CurrentHealth < previousHealth)
                    Debug.Log("Player Boss'a hasar verdi!");
            }
        }
    }
}