
using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Player Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private float attackRange = 4f;

    [Header("Boss Projectile")]
    [SerializeField] private GameObject slashWavePrefab;
    [SerializeField] private Transform waveSpawnPoint;

    private string currentAttackType = "";

    private void Update()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        string newAttackType =
            distance > attackRange ? "Uzak Saldiri" : "Yakin Saldiri";

        if (currentAttackType != newAttackType)
        {
            currentAttackType = newAttackType;

            Debug.Log(
                "Boss mesafe karari: " +
                currentAttackType +
                " | Mesafe: " +
                distance.ToString("F2")
            );
        }

        // Gecici test: T tusuyla bir dalga olustur.
        if (Input.GetKeyDown(KeyCode.T))
        {
            SpawnSlashWave();
        }
    }

    private void SpawnSlashWave()
    {
        if (slashWavePrefab == null || waveSpawnPoint == null)
        {
            Debug.LogWarning("Boss dalga referanslari eksik!");
            return;
        }

        GameObject waveObject = Instantiate(
            slashWavePrefab,
            waveSpawnPoint.position,
            Quaternion.identity
        );

        BossSlashWave waveScript =
            waveObject.GetComponent<BossSlashWave>();

        if (waveScript == null)
        {
            Debug.LogWarning("Prefab üzerinde BossSlashWave scripti yok!");
            Destroy(waveObject);
            return;
        }

        waveScript.SetDirection(Vector2.right);

        Debug.Log("Boss kýlýç dalgasý oluþturuldu!");
    }
}
