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
    [System.Serializable]
    private class UpgradeCard
    {
        public Image frame;
        public Image icon;
        public Sprite unlocked;
        public Sprite locked;
        public TMP_Text level;
        public Image[] ranks;
    }

    [SerializeField] private UpgradeCard[] cards;
    [SerializeField] private TMP_Text upgradeCoins;
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private TMP_Text healthValue;
    [SerializeField] private TMP_Text speedValue;
    [SerializeField] private TMP_Text weaponValue;
    [SerializeField] private TMP_Text damageValue;
    [SerializeField] private TMP_Text optionsValue;
    [SerializeField] private TMP_Text rollsValue;
    [SerializeField] private Image detailIcon;
    [SerializeField] private TMP_Text detailTitle;
    [SerializeField] private TMP_Text description;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private TMP_Text purchaseText;

    private int selectedUpgrade;
    private static readonly string[] UpgradeIds = { "health", "moveSpeed", "augment", "weapon", "damage", "combo" };
    private static readonly string[] UpgradeTitles = { "HEALTH", "MOVE SPEED", "AUGMENT", "WEAPON", "DAMAGE", "COMBO" };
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

    public void SelectUpgrade(int index)
    {
        if (index < 0 || index >= cards.Length)
            return;

        selectedUpgrade = index;
        UpdateUpgradesUI();
    }

    public void BuySelectedUpgrade()
    {
        if (!upgradesPanel.activeInHierarchy || !purchaseButton.interactable)
            return;

        if (selectedUpgrade == 2)
            UpgradeAugment();
        else
            UpgradeCharacter(UpgradeIds[selectedUpgrade]);
    }

    private void UpdateUpgradesUI()
    {
        CharacterData character = characterSelectionManager.SelectedCharacter;
        if (character == null || GameDataManager.Instance == null)
        {
            purchaseButton.interactable = false;
            return;
        }

        string id = character.characterId;
        upgradeCoins.text = "COIN   " + GameDataManager.Instance.SaveData.coins;
        characterNameText.text = character.characterName;
        characterPortrait.sprite = character.characterSprite;
        healthValue.text = GetHealth(character).ToString();
        speedValue.text = GetSpeed(character).ToString("0.##");
        weaponValue.text = GetWeaponPixels(character).ToString();
        damageValue.text = GetDamageBonus(character).ToString();
        optionsValue.text = upgradeManager.GetAugmentOptionCount().ToString();
        rollsValue.text = upgradeManager.GetAugmentRollCount().ToString();

        for (int i = 0; i < cards.Length; i++)
        {
            bool augment = i == 2;
            int level = augment ? upgradeManager.GetAugmentLevel()
                : upgradeManager.GetUpgradeLevel(id, UpgradeIds[i]);
            int max = augment ? AugmentRules.MaxLevel : UpgradeManager.MaxLevel(character, UpgradeIds[i]);
            UpgradeCard card = cards[i];
            card.icon.sprite = level == 0 ? card.locked : card.unlocked;
            card.level.text = level + " / " + max;
            card.frame.color = i == selectedUpgrade
                ? new Color32(255, 206, 97, 255) : new Color32(83, 93, 136, 255);
            for (int j = 0; j < card.ranks.Length; j++)
                card.ranks[j].color = j < level
                    ? new Color32(255, 206, 97, 255) : new Color32(72, 82, 122, 255);

            if (i != selectedUpgrade)
                continue;

            detailIcon.sprite = card.icon.sprite;
            detailTitle.text = UpgradeTitles[i];
            description.text = DescribeUpgrade(character, level, max);
            int cost = augment ? upgradeManager.GetAugmentUpgradeCost()
                : upgradeManager.GetUpgradeCost(id, UpgradeIds[i]);
            purchaseButton.interactable = level < max && (augment
                ? upgradeManager.CanUpgradeAugment()
                : upgradeManager.HasEnoughCoins(id, UpgradeIds[i]));
            purchaseText.text = level >= max ? "MAX LEVEL"
                : (augment && level == 0 ? "UNLOCK" : "UPGRADE") + "   " + cost + " COIN";
        }
    }

    private string DescribeUpgrade(CharacterData character, int level, int max)
    {
        bool full = level >= max;
        if (selectedUpgrade == 2)
        {
            int next = Mathf.Min(level + 1, max);
            return "Shared by all characters.\n" +
                (full ? "Max level: " : "Next level: ") +
                AugmentRules.GetOptionCount(next) + " choices, " +
                AugmentRules.GetRollCount(next) + " rerolls per run.";
        }

        if (UpgradeIds[selectedUpgrade] == "combo")
        {
            if (full)
                return "Shared by all characters. Unlimited combo.";
            string next = level == max - 1 ? "Unlimited" : GameDataManager.ComboLimit(level + 1).ToString();
            return "Shared combo limit: " + GameDataManager.ComboLimit(level) + " -> " + next
                + "\n+100 per level. Unlimited at level 5.";
        }

        if (UpgradeIds[selectedUpgrade] == "damage")
        {
            string bonus = full ? "Max damage bonus: +" + level
                : "Bonus: +" + level + "     Next: +" + (level + 1);
            return character.characterName + ": +1 weapon damage per level.\n" + bonus;
        }

        if (UpgradeIds[selectedUpgrade] == "weapon")
        {
            string bonus = full ? "Max length bonus: +" + level + " px"
                : "Length: +" + level + " px   Next: +" + (level + 1) + " px";
            return character.characterName + ": +1 px per level on all weapons.\n" + bonus;
        }

        bool health = selectedUpgrade == 0;
        string stat = health ? "max health" : "move speed";
        string name = character.characterName;
        if (full)
            return name + " has reached the maximum " + stat + " upgrade.";

        UpgradeData data = System.Array.Find(upgradeManager.Upgrades,
            item => item != null && item.upgradeId == UpgradeIds[selectedUpgrade]);
        if (data == null)
            return "Upgrade unavailable.";

        float current = health ? GetHealth(character) : GetSpeed(character);
        float nextValue = health
            ? character.baseHealth + Mathf.RoundToInt((level + 1) * data.valuePerLevel)
            : character.baseMoveSpeed + (level + 1) * data.valuePerLevel;
        return "Increase " + name + "'s " + stat + ".\n" +
            "Current: " + current.ToString("0.##") + "     Next: " + nextValue.ToString("0.##");
    }

    private int GetDamageBonus(CharacterData character) =>
        Mathf.Clamp(upgradeManager.GetUpgradeLevel(character.characterId, "damage"),
            0, UpgradeManager.MaxLevel(character, "damage"));

    private int GetWeaponPixels(CharacterData character) =>
        Mathf.Clamp(upgradeManager.GetUpgradeLevel(character.characterId, "weapon"),
            0, UpgradeManager.MaxLevel(character, "weapon"));

    private int GetHealth(CharacterData character) =>
        character.baseHealth + Mathf.RoundToInt(
            upgradeManager.GetUpgradeValue(character.characterId, "health"));

    private float GetSpeed(CharacterData character) =>
        character.baseMoveSpeed + upgradeManager.GetUpgradeValue(character.characterId, "moveSpeed");

    public void OpenUpgrades()
    {
        mainMenuPanel.SetActive(false);
        permanentCoinText.gameObject.SetActive(false);
        upgradesPanel.SetActive(true);
        SelectUpgrade(0);
    }

    public void CloseUpgrades()
    {
        upgradesPanel.SetActive(false);
        UpdatePermanentCoinUI();
        permanentCoinText.gameObject.SetActive(true);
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

        int health = GetHealth(character);
        float moveSpeed = GetSpeed(character);

        // Karakter özelliklerini merkezi veri yöneticisine aktarýr.
        GameDataManager.Instance.SetCharacterStats(
            health, moveSpeed, GetWeaponPixels(character), GetDamageBonus(character)
        );

        SceneManager.LoadScene("MainScene");
    }

    // Oyundan çýkar.
    public void QuitGame()
    {
        Application.Quit();
    }
}