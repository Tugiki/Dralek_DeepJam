using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Augment seçim arayüzünü yönetir.
public class AugmentUI : MonoBehaviour
{
    [Header("Augment Yönetimi")]
    [SerializeField] private AugmentManager augmentManager;

    [Header("Augment Arayüzü")]
    [SerializeField] private GameObject augmentPanel;
    [SerializeField] private Transform augmentContainer;
    [SerializeField] private GameObject augmentCardPrefab;

    [Header("Roll Arayüzü")]
    [SerializeField] private Button rollButton;
    [SerializeField] private TMP_Text rollButtonText;

    [Header("Pause Arayüzü")]
    [SerializeField] private GameObject pauseButton;

    // Seçim ekranýnýn açýk olup olmadýðýný bildirir.
    public bool IsOpen => augmentPanel.activeSelf;

    // Baþlangýçta seçim ekranýný kapalý tutar.
    private void Awake()
    {
        augmentPanel.SetActive(false);
    }

    // Roll butonunun baðlantýsýný oluþturur.
    private void OnEnable()
    {
        rollButton.onClick.AddListener(RollAugments);
    }

    // Roll butonunun baðlantýsýný kaldýrýr.
    private void OnDisable()
    {
        rollButton.onClick.RemoveListener(RollAugments);
    }

    // Augment seçim ekranýný açar.
    public bool OpenAugmentPanel()
    {
        // Ekran zaten açýksa tekrar açýlmasýný engeller.
        if (IsOpen)
            return false;

        // Game Over durumunda seçim ekranýný açmaz.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return false;

        // Oyun zaten durdurulmuþsa seçim ekranýný açmaz.
        if (Time.timeScale == 0f)
            return false;

        // Rastgele Augment seçeneklerini oluþturur.
        augmentManager.GenerateOptions();

        // Seçenek yoksa oyun normal þekilde devam eder.
        if (augmentManager.CurrentOptions.Count == 0)
            return false;

        // Kartlarý ve Roll butonunu hazýrlar.
        CreateCards();
        UpdateRollButton();

        // Oyunu durdurur ve seçim ekranýný açar.
        Time.timeScale = 0f;
        pauseButton.SetActive(false);
        augmentPanel.SetActive(true);

        return true;
    }

    // Seçim ekranýný kapatýr ve oyunu devam ettirir.
    private void CloseAugmentPanel()
    {
        augmentPanel.SetActive(false);

        ClearCards();
        UpdateRollButton();

        // Game Over gerçekleþmiþse oyunu devam ettirmez.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        pauseButton.SetActive(true);
        Time.timeScale = 1f;
    }

    // Önceki seçim ekranýndan kalan kartlarý temizler.
    private void ClearCards()
    {
        foreach (Transform child in augmentContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    // Mevcut Augment seçeneklerini kart olarak oluþturur.
    private void CreateCards()
    {
        ClearCards();

        foreach (AugmentData augment in augmentManager.CurrentOptions)
        {
            // Ortak kart prefabýný oluþturur.
            GameObject card = Instantiate(
                augmentCardPrefab,
                augmentContainer
            );

            // Kartýn görsel bileþenlerine eriþir.
            Image icon = card.transform
                .Find("AugmentIcon").GetComponent<Image>();

            TMP_Text nameText = card.transform
                .Find("AugmentNameText").GetComponent<TMP_Text>();

            TMP_Text descriptionText = card.transform
                .Find("AugmentDescriptionText").GetComponent<TMP_Text>();

            Button cardButton = card.GetComponent<Button>();

            // Augment bilgilerini karta aktarýr.
            icon.sprite = augment.icon;
            icon.preserveAspect = true;
            icon.enabled = augment.icon != null;

            nameText.text = augment.augmentName;
            descriptionText.text = augment.description;

            // Kartýn tamamýný seçim butonu olarak kullanýr.
            cardButton.onClick.AddListener(
                () => SelectAugment(augment)
            );
        }
    }

    // Oyuncunun týkladýðý Augment'i seçer.
    private void SelectAugment(AugmentData augment)
    {
        if (!IsOpen)
            return;

        // Geçersiz seçimlerin yapýlmasýný engeller.
        if (!augmentManager.TrySelectAugment(augment))
            return;

        Debug.Log("Seçilen Augment: " + augment.augmentName);

        // Baþarýlý seçimden sonra oyuna geri döner.
        CloseAugmentPanel();
    }

    // Roll hakký kullanarak seçenekleri yeniler.
    private void RollAugments()
    {
        if (!IsOpen)
            return;

        // Baþarýlý Roll iþleminden sonra kartlarý yeniler.
        if (augmentManager.TryRoll())
        {
            CreateCards();
        }

        UpdateRollButton();
    }

    // Roll butonunun yazýsýný ve kullanýlabilirliðini günceller.
    private void UpdateRollButton()
    {
        int remainingRolls = augmentManager.RemainingRolls;

        rollButtonText.text = "ROLL (" + remainingRolls + ")";

        rollButton.interactable =
            remainingRolls > 0 &&
            augmentManager.CurrentOptions.Count > 0;
    }
}