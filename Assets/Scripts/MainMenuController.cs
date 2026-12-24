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

    [Header("Yükseltme Sistemi")]
    [SerializeField] private CharacterSelectionManager characterSelectionManager;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private TMP_Text healthUpgradeText;
    [SerializeField] private TMP_Text moveSpeedUpgradeText;
    [SerializeField] private Button healthUpgradeButton;
    [SerializeField] private Button moveSpeedUpgradeButton;

    // Karakter yükseltme butonlarýnýn yazýlarýný yönetir.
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
        UpdatePermanentCoinUI();
    }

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
        // Satýn alma ve kayýt iþlemi baþarýlýysa arayüzü günceller.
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

    // Belirtilen yükseltmenin bilgilerini ve buton durumunu günceller.
    private void UpdateUpgradeUI(
        string upgradeId,
        string title,
        TMP_Text upgradeText,
        Button upgradeButton,
        TMP_Text upgradeButtonText)
    {
        // Seçili karakterin bilgilerini alýr.
        CharacterData character = characterSelectionManager.SelectedCharacter;

        if (character == null)
            return;

        string characterId = character.characterId;

        // Mevcut seviye, maksimum seviye ve maliyeti alýr.
        int level = upgradeManager.GetUpgradeLevel(characterId, upgradeId);
        int maxLevel = character.maxUpgradeLevel;
        int cost = upgradeManager.GetUpgradeCost(characterId, upgradeId);

        // Yükseltmenin adýný ve seviyesini gösterir.
        upgradeText.text =
            title + "\nLevel: " + level + " / " + maxLevel;

        // Maksimum seviyeye ulaþýldýðýnda butonu devre dýþý býrakýr.
        if (level >= maxLevel)
        {
            upgradeButtonText.text = "MAX LEVEL";
            upgradeButton.interactable = false;
            return;
        }

        // Yükseltme maliyetini buton üzerinde gösterir.
        upgradeButtonText.text = "UPGRADE (" + cost + ")";

        // Yeterli Coin varsa butonu etkinleþtirir.
        upgradeButton.interactable =
            upgradeManager.HasEnoughCoins(characterId, upgradeId);
    }

    // Ortak Augment yükseltmesinin arayüzünü günceller.
    private void UpdateAugmentUI()
    {
        // Augment seviyesini ve mevcut haklarý alýr.
        int level = upgradeManager.GetAugmentLevel();
        int options = upgradeManager.GetAugmentOptionCount();
        int rolls = upgradeManager.GetAugmentRollCount();
        int cost = upgradeManager.GetAugmentUpgradeCost();

        // Augment bilgilerini ortak seviye kurallarýna göre gösterir.
        augmentUpgradeText.text =
            "AUGMENT" +
            "\nLevel: " + level + " / " + AugmentRules.MaxLevel +
            "\nOptions: " + options + " Rolls: " + rolls;

        // Maksimum seviyede butonu devre dýþý býrakýr.
        if (cost == -1)
        {
            augmentUpgradeButtonText.text = "MAX LEVEL";
            augmentUpgradeButton.interactable = false;
            return;
        }

        // Seviyeye göre kilit açma veya yükseltme yazýsýný gösterir.
        augmentUpgradeButtonText.text =
            (level == 0 ? "UNLOCK" : "UPGRADE") +
            " (" + cost + ")";

        // Satýn alma koþullarý uygunsa butonu etkinleþtirir.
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

    // Yükseltme ekranýný kapatýp ana menüye döner.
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

    // Ana menüye geri döner.
    public void BackToMainMenu()
    {
        modeSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Solo modunu seçili karakterin güncel özellikleriyle baþlatýr.
    public void StartSoloGame()
    {
        CharacterData character = characterSelectionManager.SelectedCharacter;

        if (character == null)
        {
            Debug.LogWarning("Seçili karakter bulunamadý!");
            return;
        }

        // Yükseltmeler dahil maksimum caný hesaplar.
        int health = character.baseHealth + Mathf.RoundToInt(
            upgradeManager.GetUpgradeValue(character.characterId, "health"));

        // Yükseltmeler dahil hareket hýzýný hesaplar.
        float moveSpeed = character.baseMoveSpeed +
            upgradeManager.GetUpgradeValue(character.characterId, "moveSpeed");

        // Hesaplanan özellikleri merkezi veri yöneticisine aktarýr.
        GameDataManager.Instance.SetCharacterStats(health, moveSpeed);

        // Ana oyun sahnesini yükler.
        SceneManager.LoadScene("MainScene");
    }

    // Oyundan çýkar.
    public void QuitGame()
    {
        Application.Quit();
    }
}