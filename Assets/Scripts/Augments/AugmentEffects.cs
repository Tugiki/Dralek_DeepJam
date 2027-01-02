using UnityEngine;

// Seçilen Augment'lerin oyun üzerindeki etkilerini yönetir.
public class AugmentEffects : MonoBehaviour
{
    [Header("Oyuncu Referanslarý")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Arrow Burst Ayarlarý")]
    [SerializeField] private PlayerArrowMovement playerArrowPrefab;

    // Arrow Burst aktivasyon durumunu tutar.
    private bool arrowBurstActive;

    // Öldürülen düþman sayýsýný tutar.
    private int arrowBurstKillCount;

    // Tetiklenme için gereken düþman sayýsý.
    private const int ArrowBurstRequiredKills = 10;

    // Düþman ölümü eventine abone olur.
    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilled += HandleEnemyKilled;
    }

    // Event aboneliðini kaldýrýr.
    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilled -= HandleEnemyKilled;
    }

    // Seçilen Augment'in etkisini uygular.
    public bool ApplyAugment(AugmentData augment)
    {
        if (augment == null)
            return false;

        switch (augment.augmentId)
        {
            case "glassRunner":
                return ApplyGlassRunner();

            case "arrowBurst":
                return ApplyArrowBurst();

            default:
                Debug.LogWarning(
                    "Tanýmsýz Augment: " + augment.augmentId
                );
                return false;
        }
    }

    // Glass Runner etkisini uygular.
    private bool ApplyGlassRunner()
    {
        if (playerController == null || playerHealth == null)
        {
            Debug.LogError("Oyuncu referanslarý atanmamýþ!");
            return false;
        }

        playerController.MultiplyMoveSpeed(1.5f);
        playerHealth.MultiplyMaxHealth(0.5f);

        Debug.Log("Glass Runner etkisi uygulandý!");

        return true;
    }

    // Arrow Burst Augment'ini etkinleþtirir.
    private bool ApplyArrowBurst()
    {
        if (arrowBurstActive)
            return false;

        if (playerArrowPrefab == null ||
            playerController == null)
        {
            Debug.LogError("Arrow Burst referanslarý eksik!");
            return false;
        }

        arrowBurstActive = true;
        arrowBurstKillCount = 0;

        Debug.Log("Arrow Burst etkinleþtirildi!");

        return true;
    }

    // Bir düþman öldüðünde çalýþýr.
    private void HandleEnemyKilled()
    {
        if (!arrowBurstActive)
            return;

        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        arrowBurstKillCount++;

        Debug.Log(
            "Arrow Burst sayacý: " +
            arrowBurstKillCount + " / " +
            ArrowBurstRequiredKills
        );

        if (arrowBurstKillCount >= ArrowBurstRequiredKills)
        {
            arrowBurstKillCount = 0;

            TriggerArrowBurst();
        }
    }

    // Augment'in görsel oyun nesnelerini oluþturur.
    private void TriggerArrowBurst()
    {
        if (playerController == null ||
            playerArrowPrefab == null)
            return;

        Vector3 spawnPosition =
            playerController.transform.position;

        // Saða ilerleyen görsel nesneyi oluþturur.
        PlayerArrowMovement rightArrow = Instantiate(
            playerArrowPrefab,
            spawnPosition,
            Quaternion.identity
        );

        rightArrow.SetDirection(1f);

        // Sola ilerleyen görsel nesneyi oluþturur.
        PlayerArrowMovement leftArrow = Instantiate(
            playerArrowPrefab,
            spawnPosition,
            Quaternion.identity
        );

        leftArrow.SetDirection(-1f);

        Debug.Log("Arrow Burst tetiklendi!");
    }
}