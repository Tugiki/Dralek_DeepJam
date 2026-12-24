using UnityEngine;

// Seçilen Augment'lerin oyun üzerindeki etkilerini yönetir.
public class AugmentEffects : MonoBehaviour
{
    [Header("Oyuncu Referanslarý")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerHealth playerHealth;

    // Arrow Burst aktivasyon durumunu tutar.
    private bool arrowBurstActive;

    // Arrow Burst için öldürülen düþman sayýsýný tutar.
    private int arrowBurstKillCount;

    // Arrow Burst tetiklenmesi için gereken düþman sayýsý.
    private const int ArrowBurstRequiredKills = 10;

    // Düþman ölümü eventine abone olur.
    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilled += HandleEnemyKilled;
    }

    // Nesne devre dýþý kaldýðýnda aboneliði kaldýrýr.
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
        // Eksik referans varsa hiçbir etki uygulamaz.
        if (playerController == null || playerHealth == null)
        {
            Debug.LogError("Oyuncu referanslarý atanmamýþ!");
            return false;
        }

        // Hareket hýzýný üç katýna çýkarýr.
        playerController.MultiplyMoveSpeed(3f);

        // Maksimum caný yarýya indirir.
        playerHealth.MultiplyMaxHealth(0.5f);

        Debug.Log("Glass Runner etkisi uygulandý!");

        return true;
    }

    // Arrow Burst Augment'ini etkinleþtirir.
    private bool ApplyArrowBurst()
    {
        if (arrowBurstActive)
            return false;

        arrowBurstActive = true;

        // Sayaç Augment seçildiðinde sýfýrdan baþlar.
        arrowBurstKillCount = 0;

        Debug.Log("Arrow Burst etkinleþtirildi!");

        return true;
    }

    // Bir düþman öldüðünde çalýþýr.
    private void HandleEnemyKilled()
    {
        // Augment aktif deðilse düþmanlarý saymaz.
        if (!arrowBurstActive)
            return;

        // Oyun sona ermiþse sayacý ilerletmez.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        arrowBurstKillCount++;

        Debug.Log(
            "Arrow Burst sayacý: " +
            arrowBurstKillCount + " / " +
            ArrowBurstRequiredKills
        );

        // Gerekli öldürme sayýsýna ulaþýldýðýnda
        // sayacý sýfýrlar ve Augment'i tetikler.
        if (arrowBurstKillCount >= ArrowBurstRequiredKills)
        {
            arrowBurstKillCount = 0;

            TriggerArrowBurst();
        }
    }

    // Arrow Burst tetiklenmesini yönetir.
    private void TriggerArrowBurst()
    {
        // Þimdilik yalnýzca sayaç sistemini test eder.
        Debug.Log("Arrow Burst tetiklendi!");
    }
}