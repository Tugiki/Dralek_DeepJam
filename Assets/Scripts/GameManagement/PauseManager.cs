using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Oyunun duraklatýlmasýný ve Pause arayüzünü yönetir.
public class PauseManager : MonoBehaviour
{
    [Header("Pause Arayüzü")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseButton;

    [Header("Augment Arayüzü")]
    [SerializeField] private AugmentManager augmentManager;
    [SerializeField] private Transform selectedAugmentContainer;
    [SerializeField] private GameObject selectedAugmentIconPrefab;

    private void Awake()
    {
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);
    }

    // Oyunu duraklatýr ve seçili Augment'leri gösterir.
    public void PauseGame()
    {
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        pausePanel.SetActive(true);
        pauseButton.SetActive(false);

        Time.timeScale = 0f;

        RefreshAugmentIcons();
    }

    // Oyunu devam ettirir.
    public void ResumeGame()
    {
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        pausePanel.SetActive(false);
        pauseButton.SetActive(true);

        Time.timeScale = 1f;
    }

    // Önceki ikonlarý temizler.
    private void ClearAugmentIcons()
    {
        foreach (Transform child in selectedAugmentContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    // Seçili Augment'lerin ikonlarýný yeniden oluþturur.
    private void RefreshAugmentIcons()
    {
        if (augmentManager == null ||
            selectedAugmentContainer == null ||
            selectedAugmentIconPrefab == null)
        {
            Debug.LogWarning("Pause Augment referanslarý eksik!");
            return;
        }

        ClearAugmentIcons();

        foreach (AugmentData augment in
                 augmentManager.SelectedAugments)
        {
            if (augment == null)
                continue;

            GameObject iconObject = Instantiate(
                selectedAugmentIconPrefab,
                selectedAugmentContainer
            );

            Image iconImage = iconObject.transform
                .Find("IconImage").GetComponent<Image>();

            TMP_Text fallbackText = iconObject.transform
                .Find("FallbackText").GetComponent<TMP_Text>();

            // Gerçek ikon varsa onu gösterir.
            iconImage.sprite = augment.icon;
            iconImage.preserveAspect = true;
            iconImage.enabled = augment.icon != null;

            // Ýkon yoksa Augment'in baþ harflerini gösterir.
            fallbackText.text = GetAugmentInitials(
                augment.augmentName
            );

            fallbackText.gameObject.SetActive(
                augment.icon == null
            );
        }
    }

    // Augment isminin ilk iki kelimesinin baþ harflerini alýr.
    private string GetAugmentInitials(string augmentName)
    {
        if (string.IsNullOrWhiteSpace(augmentName))
            return "?";

        string initials = "";

        foreach (string word in augmentName.Split(' '))
        {
            if (string.IsNullOrWhiteSpace(word))
                continue;

            initials += char.ToUpperInvariant(word[0]);

            if (initials.Length >= 2)
                break;
        }

        return initials;
    }
}