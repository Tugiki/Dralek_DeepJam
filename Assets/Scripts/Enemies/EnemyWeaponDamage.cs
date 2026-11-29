
using UnityEngine;

public class EnemyWeaponDamage : MonoBehaviour
{
    [Header("Silah Hasar Ayarlarý")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageCooldown = 1f;

    [Header("Silah Konum Ayarlarý")]
    [SerializeField] private float horizontalOffset = 0.55f;
    [SerializeField] private float verticalOffset = 0f;

    private Transform warrior;
    private float previousX;
    private float direction = 1f;
    private float nextDamageTime = 0f;

    private Vector3 rightPosition;
    private Vector3 leftPosition;

    private void Start()
    {
        warrior = transform.parent;

        if (warrior == null)
        {
            Debug.LogError("EnemyWeapon parent Warrior bulunamadý!");
            enabled = false;
            return;
        }

        previousX = warrior.position.x;

        rightPosition = new Vector3(
            horizontalOffset,
            verticalOffset,
            0f
        );

        leftPosition = new Vector3(
            -horizontalOffset,
            verticalOffset,
            0f
        );

        UpdateWeaponDirection();
    }

    private void Update()
    {
        float movement = warrior.position.x - previousX;

        if (movement > 0.001f)
        {
            direction = 1f;
        }
        else if (movement < -0.001f)
        {
            direction = -1f;
        }

        previousX = warrior.position.x;

        UpdateWeaponDirection();
    }

    private void UpdateWeaponDirection()
    {
        if (direction > 0f)
        {
            transform.localPosition = rightPosition;
            transform.localRotation = Quaternion.identity;
        }
        else
        {
            transform.localPosition = leftPosition;
            transform.localRotation = Quaternion.identity;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (Time.time < nextDamageTime)
        {
            return;
        }

        PlayerHealth playerHealth =
            other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);

            nextDamageTime = Time.time + damageCooldown;

            Debug.Log("EnemyWeapon oyuncuya hasar verdi!");
        }
    }
}

