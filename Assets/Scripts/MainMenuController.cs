using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Ana menü iþlemlerini yönetir.
public class MainMenuController : MonoBehaviour
{
    [Header("Menü Panelleri")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject modeSelectionPanel;
    [SerializeField] private GameObject upgradesPanel;
    [SerializeField] private GameObject characterSelectionPanel;

    [Header("Karakter Arayüzü")]
    [SerializeField] private CharacterSelectionUI characterSelectionUI;

    [Header("Yükseltme Sistemi")]
    [SerializeField] private CharacterSelectionManager characterSelectionManager;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private TMP_Text healthUpgradeText;
    [SerializeField] private TMP_Text moveSpeedUpgradeText;
    [SerializeField] private Button healthUpgradeButton;
    [SerializeField] private Button moveSpeedUpgradeButton;

    [SerializeField] private TMP_Text healthUpgradeButtonText;
    [SerializeField] private TMP_Text moveSpeedUpgradeButtonText;

    [Header("Augment Yükseltme Sistemi")]
    [SerializeField] private TMP_Text augmentUpgradeText;
    [SerializeField] private Button augmentUpgradeButton;
    [SerializeField] private TMP_Text augmentUpgradeButtonText;

    [Header("Kalýcý Coin Göstergesi")]
    [SerializeField] private TMP_Text permanentCoinText;

    // Seçili karakterin kayýtlý kimliðini getirir.
    private string SelectedCharacterId =>
        GameDataManager.Instance.SaveData.selectedCharacterId;

    private void Start()
    {
        if (characterSelectionPanel != null)
        {
            characterSelectionPanel.SetActive(false);
        }

        UpdatePermanentCoinUI();
    }

    // Karakter yöneticisinin Start iþlemi tamamlandýktan
    // sonra ana menüdeki karakter görselini yükler.
    private void LateUpdate()
    {
        if (initialCharacterImageLoaded)
            return;

        if (characterSelectionUI != null &&
            characterSelectionManager != null &&
            characterSelectionManager.SelectedCharacter != null)
        {
            characterSelectionUI.UpdateSelectedCharacterImage();
            initialCharacterImageLoaded = true;
        }
    }

    // Baþlangýç görselinin yalnýzca bir kez yüklenmesini saðlar.
    private bool initialCharacterImageLoaded;

    // Kalýcý Coin miktarýný arayüzde gösterir.
    private void UpdatePermanentCoinUI()
    {
        if (permanentCoinText == null)
        {
            Debug.LogWarning("Permanent Coin Text atanmamýþ!");
            return;
        }

        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            Debug.LogWarning("GameDataManager veya kayýt verisi bulunamadý!");
            return;
        }

        permanentCoinText.text =
            "Coin: " + GameDataManager.Instance.SaveData.coins;
    }

    // Seçili karakterin belirtilen özelliðini yükseltir.
    public void UpgradeCharacter(string upgradeId)
    {
        if (upgradeManager.TryUpgrade(SelectedCharacterId, upgradeId))
        {
            UpdateUpgradesUI();
            UpdatePermanentCoinUI();
        }
    }

    // Ortak Augment yükseltmesini satýn alýr.
    public void UpgradeAugment()
    {
        if (upgradeManager.TryUpgradeAugment())
        {
            UpdateUpgradesUI();
            UpdatePermanentCoinUI();
        }
    }

    // Bütün yükseltme alanlarýný günceller.
    private void UpdateUpgradesUI()
    {
        UpdateUpgradeUI(
            "health",
            "HEALTH",
            healthUpgradeText,
            healthUpgradeButton,
            healthUpgradeButtonText
        );

        UpdateUpgradeUI(
            "moveSpeed",
            "MOVE SPEED",
            moveSpeedUpgradeText,
            moveSpeedUpgradeButton,
            moveSpeedUpgradeButtonText
        );

        UpdateAugmentUI();
    }

    // Belirtilen yükseltmenin bilgilerini günceller.
    private void UpdateUpgradeUI(
        string upgradeId,
        string title,
        TMP_Text upgradeText,
        Button upgradeButton,
        TMP_Text upgradeButtonText)
    {
        CharacterData character =
            characterSelectionManager.SelectedCharacter;

        if (character == null)
            return;

        string characterId = character.characterId;

        int level = upgradeManager.GetUpgradeLevel(
            characterId, upgradeId
        );

        int maxLevel = character.maxUpgradeLevel;

        int cost = upgradeManager.GetUpgradeCost(
            characterId, upgradeId
        );

        upgradeText.text =
            title + "\nLevel: " + level + " / " + maxLevel;

        if (level >= maxLevel)
        {
            upgradeButtonText.text = "MAX LEVEL";
            upgradeButton.interactable = false;
            return;
        }

        upgradeButtonText.text = "UPGRADE (" + cost + ")";

        upgradeButton.interactable =
            upgradeManager.HasEnoughCoins(characterId, upgradeId);
    }

    // Ortak Augment yükseltmesinin arayüzünü günceller.
    private void UpdateAugmentUI()
    {
        int level = upgradeManager.GetAugmentLevel();
        int options = upgradeManager.GetAugmentOptionCount();
        int rolls = upgradeManager.GetAugmentRollCount();
        int cost = upgradeManager.GetAugmentUpgradeCost();

        augmentUpgradeText.text =
            "AUGMENT" +
            "\nLevel: " + level + " / " + AugmentRules.MaxLevel +
            "\nOptions: " + options + " Rolls: " + rolls;

        if (cost == -1)
        {
            augmentUpgradeButtonText.text = "MAX LEVEL";
            augmentUpgradeButton.interactable = false;
            return;
        }

        augmentUpgradeButtonText.text =
            (level == 0 ? "UNLOCK" : "UPGRADE") +
            " (" + cost + ")";

        augmentUpgradeButton.interactable =
            upgradeManager.CanUpgradeAugment();
    }

    // Yükseltme ekranýný açar.
    public void OpenUpgrades()
    {
        mainMenuPanel.SetActive(false);
        upgradesPanel.SetActive(true);

        UpdateUpgradesUI();
    }

    // Yükseltme ekranýndan ana menüye döner.
    public void CloseUpgrades()
    {
        upgradesPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Oyun modu seçim ekranýný açar.
    public void OpenModeSelection()
    {
        mainMenuPanel.SetActive(false);
        modeSelectionPanel.SetActive(true);
    }

    // Mod seçim ekranýndan ana menüye döner.
    public void BackToMainMenu()
    {
        modeSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Ana menüden karakter seçim ekranýný açar.
    public void OpenCharacterSelection()
    {
        if (characterSelectionPanel == null)
            return;

        mainMenuPanel.SetActive(false);
        characterSelectionPanel.SetActive(true);
    }

    // Karakter seçim ekranýndan ana menüye döner.
    public void CloseCharacterSelection()
    {
        if (characterSelectionPanel == null)
            return;

        characterSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        UpdatePermanentCoinUI();

        if (characterSelectionUI != null)
        {
            characterSelectionUI.UpdateSelectedCharacterImage();
        }
    }

    // Solo modunu seçili karakterin özellikleriyle baþlatýr.
    public void StartSoloGame()
    {
        CharacterData character =
            characterSelectionManager.SelectedCharacter;

        if (character == null)
        {
            Debug.LogWarning("Seçili karakter bulunamadý!");
            return;
        }

        // Yükseltmeler dahil maksimum caný hesaplar.
        int health = character.baseHealth + Mathf.RoundToInt(
            upgradeManager.GetUpgradeValue(
                character.characterId, "health"
            )
        );

        // Yükseltmeler dahil hareket hýzýný hesaplar.
        float moveSpeed = character.baseMoveSpeed +
            upgradeManager.GetUpgradeValue(
                character.characterId, "moveSpeed"
            );

        // Karakter özelliklerini merkezi veri yöneticisine aktarýr.
        GameDataManager.Instance.SetCharacterStats(
            health, moveSpeed
        );

        SceneManager.LoadScene("MainScene");
    }

    // Oyundan çýkar.
    public void QuitGame()
    {
        Application.Quit();
    }
}