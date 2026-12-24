using UnityEngine;

// Haritanýn oyun akýþýný ve aþamalarýný yönetir.
public class GameLoop : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private float survivalDuration = 60f;

    [Header("Spawn System")]
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Augment System")]
    [SerializeField] private AugmentUI augmentUI;

    // Haritada geçen oyun süresi.
    private float elapsedTime;

    // Mevcut oyun aþamasýnýn durumlarý.
    private bool gameStarted;
    private bool bossPhase;

    // Augment aþamasýnýn tekrar çalýþmasýný engeller.
    private bool augmentTriggered;

    // Yeni oyun turunu baþlatýr.
    private void Start()
    {
        elapsedTime = 0f;
        gameStarted = true;
        bossPhase = false;
        augmentTriggered = false;

        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.StartNewRun();
        }
        else
        {
            Debug.LogError("GameDataManager bulunamadý!");
        }

        Debug.Log("Harita 1 baþladý!");
    }

    // Haritanýn süresini ve aþamalarýný kontrol eder.
    private void Update()
    {
        if (!gameStarted || bossPhase)
            return;

        // Game Over durumunda oyun akýþýný durdurur.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        // Pause ve Augment seçimi sýrasýnda süreyi ilerletmez.
        if (Time.timeScale == 0f)
            return;

        elapsedTime += Time.deltaTime;

        // Haritanýn yarýsýnda Augment aþamasýný baþlatýr.
        if (!augmentTriggered &&
            elapsedTime >= survivalDuration * 0.5f)
        {
            augmentTriggered = true;

            if (augmentUI != null)
            {
                // Ekran açýldýysa bu karede oyun akýþýný durdurur.
                if (augmentUI.OpenAugmentPanel())
                    return;
            }
            else
            {
                Debug.LogWarning("AugmentUI atanmamýþ!");
            }
        }

        // Hayatta kalma süresi tamamlandýðýnda Boss aþamasýna geçer.
        if (elapsedTime >= survivalDuration)
        {
            StartBossPhase();
        }
    }

    // Boss aþamasýný baþlatýr.
    private void StartBossPhase()
    {
        bossPhase = true;
        gameStarted = false;

        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
        }

        Debug.Log(
            "Hayatta kalma süresi tamamlandý! Boss aþamasý baþladý!"
        );
    }
}