
using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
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

        if (other.CompareTag("Boss"))
        {
            BossHealth bossHealth =
                other.GetComponentInParent<BossHealth>();

            if (bossHealth != null)
            {
                bossHealth.TakeDamage(damage);
                Debug.Log("Player Boss'a hasar verdi!");
            }
        }
    }
}
