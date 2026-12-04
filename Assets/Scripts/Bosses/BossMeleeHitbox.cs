
using UnityEngine;

public class BossMeleeHitbox : MonoBehaviour
{
    [Header("Melee Damage")]
    [SerializeField] private int damage = 1;

    private bool isActive = false;
    private bool hasDamagedThisAttack = false;

    public void ActivateHitbox()
    {
        isActive = true;
        hasDamagedThisAttack = false;
    }

    public void DeactivateHitbox()
    {
        isActive = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActive || hasDamagedThisAttack)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth =
            other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            hasDamagedThisAttack = true;

            playerHealth.TakeDamage(damage);

            Debug.Log(
                "Dev Þövalye kýlýç saldýrýsý Player'a hasar verdi!"
            );
        }
    }
}
