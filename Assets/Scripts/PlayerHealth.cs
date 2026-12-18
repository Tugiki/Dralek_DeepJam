using UnityEngine;
using TMPro;

// Oyuncunun canýný, hasar efektini ve oyun sonunu yönetir.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;

    private int currentHealth;
    private bool isDead;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Hasar efektinin ayarlarý.
    private const int FlashCount = 3;
    private const float FlashInterval = 0.05f;
    private int remainingFlashes;

    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private GameObject restartButton;

    private void Awake()
    {
        Time.timeScale = 1f;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        // Yükseltmeler dahil maksimum can deðerini alýr.
        if (GameDataManager.Instance != null)
        {
            maxHealth = GameDataManager.Instance.CharacterHealth;
        }

        // Oyuncuyu maksimum canýyla baþlatýr.
        currentHealth = maxHealth;

        UpdateHealthUI();

        // Oyun sonu arayüzünü baþlangýçta gizler.
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        Debug.Log("Oyuncunun caný: " + currentHealth);
    }

    // Oyuncunun aldýðý hasarý iþler.
    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        // Can deðerinin sýfýrýn altýna düþmesini engeller.
        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Hasar alýndýðýnda Combo sýfýrlanýr.
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetCombo();
        }

        UpdateHealthUI();

        Debug.Log("Oyuncu hasar aldý! Kalan can: " + currentHealth);

        // Can bittiyse oyun sonu iþlemlerini baþlatýr.
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Hasar efektini baþlatýr.
        if (spriteRenderer != null)
        {
            CancelInvoke(nameof(FlashPlayer));

            spriteRenderer.enabled = true;
            spriteRenderer.color = Color.red;

            remainingFlashes = FlashCount;

            Invoke(nameof(FlashPlayer), FlashInterval);
        }
    }

    // Oyun sonu iþlemlerini gerçekleþtirir.
    private void Die()
    {
        isDead = true;

        // Devam eden hasar efektini sonlandýrýr.
        CancelInvoke(nameof(FlashPlayer));

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor;
        }

        // Tur Coin'lerini kalýcý bakiyeye aktarýr.
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.BankRunCoins();
        }

        // Skoru kaydeder ve liderlik tablosunu gösterir.
        if (LeaderboardManager.Instance != null)
        {
            if (ScoreManager.Instance != null)
            {
                LeaderboardManager.Instance.SaveScore(
                    ScoreManager.Instance.GetScore()
                );
            }

            LeaderboardManager.Instance.ShowLeaderboard();
        }

        // Oyun sonu arayüzünü gösterir.
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }

        Debug.Log("Oyuncunun caný bitti! Oyun durduruldu.");

        Time.timeScale = 0f;
    }

    // Can miktarýný ve gösterge rengini günceller.
    private void UpdateHealthUI()
    {
        if (healthText == null)
        {
            return;
        }

        healthText.text = "Can: " + currentHealth + " / " + maxHealth;

        if (currentHealth > maxHealth / 2f)
        {
            healthText.color = Color.green;
        }
        else if (currentHealth > 1)
        {
            healthText.color = Color.yellow;
        }
        else
        {
            healthText.color = Color.red;
        }
    }

    // Hasar alýndýðýnda yanýp sönme efektini uygular.
    private void FlashPlayer()
    {
        if (spriteRenderer == null || isDead)
        {
            return;
        }

        spriteRenderer.enabled = !spriteRenderer.enabled;

        remainingFlashes--;

        if (remainingFlashes > 0)
        {
            Invoke(nameof(FlashPlayer), FlashInterval);
        }
        else
        {
            // Efekt tamamlandýðýnda normal görünüme döner.
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor;
        }
    }
}