using System.Collections;
using UnityEngine;

// Haritanýn oyun akýþýný ve aþamalarýný yönetir.
public class GameLoop : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private float survivalDuration = 60f;

    [Header("Spawn System")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private BossHealth bossPrefab;
    [SerializeField] private GameObject bossAlert;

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
            StartCoroutine(StartBossPhase());
        }
    }

    // Boss aþamasýný baþlatýr.
    private IEnumerator StartBossPhase()
    {
        bossPhase = true;
        gameStarted = false;

        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
            enemySpawner.ClearAllEnemies();
        }

        if (bossPrefab == null)
        {
            Debug.LogError("Boss prefab atanmamis!");
            yield break;
        }

        const float alertDuration = 1.5f;
        const float blinkInterval = 0.25f;
        for (float t = 0f; t < alertDuration; t += Time.deltaTime)
        {
            bossAlert.SetActive(Mathf.FloorToInt(t / blinkInterval) % 2 == 0);
            yield return null;
        }
        bossAlert.SetActive(false);

        if (GameOverManager.Instance != null && GameOverManager.Instance.IsGameOver)
            yield break;

        Vector3 landing = bossPrefab.transform.position;
        Vector3 spawn = landing;
        // Sol duvar ve kamera disinda, Boss tamamen gizli baslasin.
        const float leftWall = -10f;
        float leftEdge = leftWall;
        Camera cam = Camera.main;
        if (cam != null)
        {
            float screenLeft = cam.ViewportToWorldPoint(
                new Vector3(0f, 0.5f, landing.z - cam.transform.position.z)).x;
            leftEdge = Mathf.Min(leftWall, screenLeft);
        }
        SpriteRenderer sprite = bossPrefab.GetComponentInChildren<SpriteRenderer>();
        float width = sprite.sprite.bounds.size.x * Mathf.Abs(sprite.transform.lossyScale.x);
        spawn.x = leftEdge - width * 0.5f - 0.5f;

        BossHealth boss = Instantiate(bossPrefab, spawn, bossPrefab.transform.rotation);
        boss.BossDefeated += OnBossDefeated;
        if (boss.TryGetComponent(out GiantSlimeBossAI slime))
            slime.BeginEntrance(landing);
    }

    private void OnBossDefeated()
    {
        if (GameOverManager.Instance != null)
            GameOverManager.Instance.GameOver();
    }
}
