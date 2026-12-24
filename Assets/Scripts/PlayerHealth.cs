using UnityEngine;
using TMPro;

// Oyuncunun canýný ve hasar iþlemlerini yönetir.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;

    private int currentHealth;
    private bool isDead;

    // Hasar efekti için kullanýlan deðiþkenler.
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private const int FlashCount = 3;
    private const float FlashInterval = 0.05f;

    private int remainingFlashes;

    // Oyuncunun can göstergesi.
    [SerializeField] private TMP_Text healthText;

    private void Awake()
    {
        Time.timeScale = 1f;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        // Seçili karakterin güncel can deðerini alýr.
        if (GameDataManager.Instance != null)
        {
            maxHealth = GameDataManager.Instance.CharacterHealth;
        }

        currentHealth = maxHealth;

        UpdateHealthUI();

        Debug.Log("Oyuncunun caný: " + currentHealth);
    }

    // Maksimum caný belirtilen katsayýyla deðiþtirir.
    public void MultiplyMaxHealth(float multiplier)
    {
        if (isDead || multiplier <= 0f)
            return;

        // Sonucu aþaðý yuvarlar ve en az 1 can býrakýr.
        maxHealth = Mathf.Max(
            1,
            Mathf.FloorToInt(maxHealth * multiplier)
        );

        // Mevcut caný yeni maksimum canla sýnýrlandýrýr.
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        // Can göstergesini anýnda günceller.
        UpdateHealthUI();

        Debug.Log(
            "Yeni can: " + currentHealth + " / " + maxHealth
        );
    }

    // Oyuncuya gelen hasarý uygular.
    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Hasar alýndýðýnda Combo sýfýrlanýr.
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetCombo();
        }

        UpdateHealthUI();

        Debug.Log(
            "Oyuncu hasar aldý! Kalan can: " + currentHealth
        );

        // Can sýfýra ulaþtýðýnda oyun sonu iþlemini baþlatýr.
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Hasar görsel efektini baþlatýr.
        if (spriteRenderer != null)
        {
            CancelInvoke(nameof(FlashPlayer));

            spriteRenderer.enabled = true;
            spriteRenderer.color = Color.red;

            remainingFlashes = FlashCount;

            Invoke(nameof(FlashPlayer), FlashInterval);
        }
    }

    // Oyuncunun caný bittiðinde çalýþýr.
    private void Die()
    {
        isDead = true;

        CancelInvoke(nameof(FlashPlayer));

        // Hasar efektini sonlandýrýr.
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor;
        }

        // Oyun sonu iþlemlerini GameOverManager'a devreder.
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.GameOver();
        }
        else
        {
            Debug.LogError("GameOverManager bulunamadý!");
            Time.timeScale = 0f;
        }
    }

    // Can göstergesini ve rengini günceller.
    private void UpdateHealthUI()
    {
        if (healthText == null)
        {
            return;
        }

        healthText.text =
            "Can: " + currentHealth + " / " + maxHealth;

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
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor;
        }
    }
}