using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ekipman ekranýný ve silah kartlarýný yönetir.
[RequireComponent(typeof(WeaponManager))]
public class WeaponSelectionUI : MonoBehaviour
{
    [Header("Menü Panelleri")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject equipmentPanel;

    [Header("Silah Arayüzü")]
    [SerializeField] private Transform weaponContainer;
    [SerializeField] private GameObject weaponCardPrefab;

    [Header("Coin Göstergesi")]
    [SerializeField] private TMP_Text permanentCoinText;

    private WeaponManager weaponManager;

    private void Awake()
    {
        weaponManager = GetComponent<WeaponManager>();
    }

    // Ekipman ekranýný açar.
    public void OpenEquipment()
    {
        if (mainMenuPanel == null ||
            equipmentPanel == null ||
            weaponContainer == null ||
            weaponCardPrefab == null)
        {
            Debug.LogError("Silah arayüzü referanslarý eksik!");
            return;
        }

        mainMenuPanel.SetActive(false);
        equipmentPanel.SetActive(true);

        RefreshUI();
    }

    // Ana menüye geri döner.
    public void CloseEquipment()
    {
        equipmentPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        UpdateCoinUI();
    }

    // Bütün silah kartlarýný günceller.
    private void RefreshUI()
    {
        ClearCards();

        if (weaponManager.Weapons != null)
        {
            foreach (WeaponData weapon in weaponManager.Weapons)
            {
                if (!weaponManager.IsWeaponRegistered(weapon))
                    continue;

                CreateCard(weapon);
            }
        }

        UpdateCoinUI();
    }

    // Eski kartlarý temizler.
    private void ClearCards()
    {
        foreach (Transform child in weaponContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    // Bir silah için arayüz kartý oluþturur.
    private void CreateCard(WeaponData weapon)
    {
        GameObject card = Instantiate(
            weaponCardPrefab,
            weaponContainer
        );

        Image weaponImage = card.transform
            .Find("WeaponImage")?.GetComponent<Image>();

        TMP_Text nameText = card.transform
            .Find("WeaponNameText")?.GetComponent<TMP_Text>();

        TMP_Text statsText = card.transform
            .Find("WeaponStatsText")?.GetComponent<TMP_Text>();

        Button actionButton = card.transform
            .Find("ActionButton")?.GetComponent<Button>();

        TMP_Text actionText = card.transform
            .Find("ActionButton/ActionButtonText")
            ?.GetComponent<TMP_Text>();

        // Eksik prefab baðlantýlarýnýn hata oluþturmasýný önler.
        if (weaponImage == null ||
            nameText == null ||
            statsText == null ||
            actionButton == null ||
            actionText == null)
        {
            Debug.LogError("WeaponCard prefab yapýsý hatalý!");
            Destroy(card);
            return;
        }

        nameText.text = weapon.weaponName;

        // Silah görseli varsa gösterir.
        weaponImage.sprite = weapon.weaponSprite;
        weaponImage.preserveAspect = true;
        weaponImage.enabled = weapon.weaponSprite != null;

        bool isUnlocked = weaponManager.IsWeaponUnlocked(
            weapon.weaponId
        );

        bool isSelected =
            isUnlocked &&
            weaponManager.SelectedWeapon == weapon;

        // Silahýn durumunu ve özelliklerini gösterir.
        statsText.text =
            (isUnlocked ? "UNLOCKED" : "LOCKED") +
            "\nDamage: " + weapon.damage +
            "\nLength: " + weapon.length.ToString("0.##") +
            "\n" + GetPassiveDescription(weapon);

        // Satýn alma ve seçim durumunu belirler.
        if (isSelected)
        {
            actionText.text = "SELECTED";
            actionButton.interactable = false;
        }
        else if (isUnlocked)
        {
            actionText.text = "SELECT";
            actionButton.interactable = true;
        }
        else
        {
            actionText.text =
                "BUY (" + Mathf.Max(0, weapon.unlockCost) + ")";

            actionButton.interactable =
                weaponManager.CanUnlockWeapon(weapon);
        }

        actionButton.onClick.RemoveAllListeners();

        actionButton.onClick.AddListener(
            () => HandleWeaponAction(weapon)
        );
    }

    // Silahýn özel pasifini metne dönüþtürür.
    private string GetPassiveDescription(WeaponData weapon)
    {
        switch (weapon.passiveType)
        {
            case WeaponPassiveType.HealOnKills:
                return "+" + weapon.passiveValue +
                       " HP / " + weapon.passiveThreshold +
                       " kills";

            case WeaponPassiveType.CoinMultiplier:
                return "Coin x" + weapon.passiveValue;

            default:
                return "Passive: None";
        }
    }

    // Silah satýn alma veya seçme iþlemini gerçekleþtirir.
    private void HandleWeaponAction(WeaponData weapon)
    {
        bool success;

        if (weaponManager.IsWeaponUnlocked(weapon.weaponId))
        {
            success = weaponManager.SelectWeapon(weapon);
        }
        else
        {
            success = weaponManager.TryUnlockWeapon(weapon);
        }

        if (success)
        {
            RefreshUI();
        }
    }

    // Kalýcý Coin göstergesini günceller.
    private void UpdateCoinUI()
    {
        if (permanentCoinText == null ||
            GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            return;
        }

        permanentCoinText.text =
            "Coin: " + GameDataManager.Instance.SaveData.coins;
    }
}