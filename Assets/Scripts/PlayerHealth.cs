using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Oyuncunun canýný ve hasar iþlemlerini yönetir.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 4;

    private int currentHealth;
    private bool isDead;

    // Hasar efekti için kullanýlan deðiþkenler.
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private const int FlashCount = 3;
    private const float FlashInterval = 0.05f;

    private int remainingFlashes;

    [SerializeField] private RawImage firstHeart;
    private readonly List<RawImage> hearts = new List<RawImage>();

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

    // Oyuncunun canýný maksimum can sýnýrýna kadar yeniler.
    public void Heal(int amount)
    {
        if (isDead || amount <= 0 ||
            currentHealth >= maxHealth)
        {
            return;
        }

        int healedAmount = Mathf.Min(
            amount,
            maxHealth - currentHealth
        );

        currentHealth += healedAmount;

        UpdateHealthUI();

        Debug.Log("Yenilenen can: " + healedAmount);
    }

    // Maksimum caný belirtilen katsayýyla deðiþtirir.
    public void MultiplyMaxHealth(float multiplier)
    {
        if (isDead || multiplier <= 0f)
            return;

        maxHealth = Mathf.Max(
            1,
            Mathf.FloorToInt(maxHealth * multiplier)
        );

        currentHealth = Mathf.Min(currentHealth, maxHealth);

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

    private void UpdateHealthUI()
    {
        if (firstHeart == null)
            return;

        if (hearts.Count == 0)
            hearts.Add(firstHeart);

        int count = (maxHealth + 1) / 2;
        while (hearts.Count < count)
        {
            RawImage heart = Instantiate(firstHeart, firstHeart.transform.parent);
            float spacing = firstHeart.rectTransform.rect.width + 4f;
            heart.rectTransform.anchoredPosition = firstHeart.rectTransform.anchoredPosition
                + Vector2.right * (hearts.Count * spacing);
            hearts.Add(heart);
        }

        // Heart.png: 5 kareden sadece 0, 2 ve 4 kullanýlýr.
        const float frameWidth = 1f / 5f;
        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].gameObject.SetActive(i < count);
            int points = Mathf.Clamp(currentHealth - 2 * i, 0, 2);
            hearts[i].uvRect = new Rect(points * 2 * frameWidth, 0f, frameWidth, 1f);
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