
using UnityEngine;
using System.Collections;

public class BossAI : MonoBehaviour
{
    [Header("Player Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private float attackRange = 4f;

    [Header("Boss Projectile")]
    [SerializeField] private GameObject slashWavePrefab;
    [SerializeField] private GameObject highSlashWavePrefab;

    [Header("Wave Spawn Points")]
    [SerializeField] private Transform waveSpawnPoint;
    [SerializeField] private Transform waveSpawnPointHigh;

    [Header("Wave Attack")]
    [SerializeField] private float secondWaveDelay = 0.5f;

    [Header("Close Range Attack")]
    [SerializeField] private float meleeAttackCooldown = 2f;
    [SerializeField] private float meleeAttackDuration = 0.4f;
    [SerializeField] private int meleeDamage = 1;
    [SerializeField] private BossMeleeHitbox meleeHitbox;

    private float nextMeleeAttackTime = 0f;


    private string currentAttackType = "";
    private bool isWaveAttackRunning = false;

    private bool isAttacking = false;

    public bool IsAttacking => isAttacking;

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


        if (newAttackType == "Yakin Saldiri" &&
            Time.time >= nextMeleeAttackTime)
        {
            StartCoroutine(PerformMeleeAttack());

            nextMeleeAttackTime =
                Time.time + meleeAttackCooldown;
        }


        // Gecici test: T tusuyla iki dalgali saldiri.
        if (Input.GetKeyDown(KeyCode.T) && !isWaveAttackRunning)
        {
            StartCoroutine(SpawnWaveSequence());
        }
    }

    private IEnumerator SpawnWaveSequence()
    {
        isAttacking = true; 
        //SONRADAN DEÐÝÞTÝR SALDIRI ÝSTÝYOSAN

        if (slashWavePrefab == null ||
            highSlashWavePrefab == null ||
            waveSpawnPoint == null ||
            waveSpawnPointHigh == null)
        {
            Debug.LogWarning("Boss dalga referanslari eksik!");
            yield break;
        }

        isWaveAttackRunning = true;

        SpawnWave(
            slashWavePrefab,
            waveSpawnPoint,
            "Alcak"
        );

        yield return new WaitForSeconds(secondWaveDelay);

        SpawnWave(
            highSlashWavePrefab,
            waveSpawnPointHigh,
            "Yuksek"
        );

        isAttacking = false;
        isWaveAttackRunning = false;
    }

    private void SpawnWave(
        GameObject prefab,
        Transform spawnPoint,
        string waveName)
    {
        GameObject waveObject = Instantiate(
            prefab,
            spawnPoint.position,
            Quaternion.identity
        );

        BossSlashWave waveScript =
            waveObject.GetComponent<BossSlashWave>();

        if (waveScript == null)
        {
            Debug.LogWarning(
                waveName + " dalga prefabinda BossSlashWave scripti yok!"
            );

            Destroy(waveObject);
            return;
        }

        waveScript.SetDirection(Vector2.right);

        Debug.Log("Boss " + waveName + " kýlýç dalgasý oluþturdu!");
    }
        
        private IEnumerator PerformMeleeAttack()
    {
        if (meleeHitbox == null)
        {
            Debug.LogWarning("Boss yakýn saldýrý alaný atanmamýþ!");
            yield break;
        }

        Debug.Log("Dev Þövalye yakýn kýlýç saldýrýsýna hazýrlanýyor!");

        isAttacking = true;

        meleeHitbox.ActivateHitbox();

        yield return new WaitForSeconds(meleeAttackDuration);

        meleeHitbox.DeactivateHitbox();

        isAttacking = false;

        Debug.Log("Dev Þövalye yakýn kýlýç saldýrýsýný tamamladý!");
    }


}
