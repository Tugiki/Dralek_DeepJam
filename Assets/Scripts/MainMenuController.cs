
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
    // Seçili karakterin temel bilgilerine eriþim saðlar.
    [SerializeField] private CharacterSelectionManager characterSelectionManager;
    // Mevcut yükseltme yöneticisine eriþim saðlar.
    [SerializeField] private UpgradeManager upgradeManager;

    // Saðlýk yükseltmesinin bilgilerini gösteren metin.
    [SerializeField] private TMP_Text healthUpgradeText;

    // Hareket hýzý yükseltmesinin bilgilerini gösteren metin.
    [SerializeField] private TMP_Text moveSpeedUpgradeText;

    // Saðlýk yükseltme butonu.
    [SerializeField] private Button healthUpgradeButton;

    // Hareket hýzý yükseltme butonu.
    [SerializeField] private Button moveSpeedUpgradeButton;

    [Header("Kalýcý Coin Göstergesi")]
    [SerializeField] private TMP_Text permanentCoinText;

    private void Start()
    {
        // Ana menü açýldýðýnda kalýcý Coin miktarýný gösterir.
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

        // Kayýtlý kalýcý Coin miktarýný ekranda gösterir.
        int coins = GameDataManager.Instance.SaveData.coins;
        permanentCoinText.text = "Coin: " + coins;
    }

    // Seçili karakterin belirtilen özelliðini yükseltir.
    public void UpgradeCharacter(string upgradeId)
    {
        // Seçili karakterin kimliðini alýr.
        string characterId = GameDataManager.Instance.SaveData.selectedCharacterId;

        // Yükseltme baþarýlýysa arayüzü günceller.
        if (upgradeManager.TryUpgrade(characterId, upgradeId))
        {
            UpdateUpgradesUI();
            UpdatePermanentCoinUI();
        }
    }

    // Seçili karakterin yükseltme bilgilerini arayüzde gösterir.
    private void UpdateUpgradesUI()
    {
        // Seçili karakterin kimliðini kayýt verisinden alýr.
        string characterId = GameDataManager.Instance.SaveData.selectedCharacterId;

        // Saðlýk yükseltmesinin seviyesini ve maliyetini alýr.
        int healthLevel = upgradeManager.GetUpgradeLevel(characterId, "health");
        int healthCost = upgradeManager.GetUpgradeCost(characterId, "health");

        // Hareket hýzý yükseltmesinin seviyesini ve maliyetini alýr.
        int moveSpeedLevel = upgradeManager.GetUpgradeLevel(characterId, "moveSpeed");
        int moveSpeedCost = upgradeManager.GetUpgradeCost(characterId, "moveSpeed");

        // Saðlýk yükseltmesinin bilgilerini gösterir.
        healthUpgradeText.text =
            "HEALTH\nLevel: " + healthLevel +
            "\nCost: " + healthCost;

        // Hareket hýzý yükseltmesinin bilgilerini gösterir.
        moveSpeedUpgradeText.text =
            "MOVE SPEED\nLevel: " + moveSpeedLevel +
            "\nCost: " + moveSpeedCost;

        // Saðlýk yükseltmesi yapýlabiliyorsa butonu etkinleþtirir.
        healthUpgradeButton.interactable =
            upgradeManager.CanUpgrade(characterId, "health") &&
            upgradeManager.HasEnoughCoins(characterId, "health");

        // Hareket hýzý yükseltmesi yapýlabiliyorsa butonu etkinleþtirir.
        moveSpeedUpgradeButton.interactable =
            upgradeManager.CanUpgrade(characterId, "moveSpeed") &&
            upgradeManager.HasEnoughCoins(characterId, "moveSpeed");
    }

    // Yükseltme ekranýný açar.
    public void OpenUpgrades()
    {
        mainMenuPanel.SetActive(false);
        upgradesPanel.SetActive(true);

        // Seçili karakterin güncel yükseltme bilgilerini gösterir.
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
        // Seçili karakterin temel bilgilerini alýr.
        CharacterData character = characterSelectionManager.SelectedCharacter;

        // Karakter seçimi bulunamadýysa oyunu baþlatmaz.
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

    // Quit butonuna basýldýðýnda oyundan çýkar.
    public void QuitGame()
    {
        Application.Quit();
    }
}
