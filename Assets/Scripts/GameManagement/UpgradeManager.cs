using System.Collections.Generic;
using UnityEngine;

// Karakter yükseltmelerini ve satýn alma iþlemlerini yönetir.
public class UpgradeManager : MonoBehaviour
{
    [Header("Yükseltme Tanýmlarý")]
    [SerializeField] private UpgradeData[] upgrades;

    // Ortak Augment yükseltmesinin maksimum seviyesi.
    private const int MaxAugmentLevel = 6;

    public UpgradeData[] Upgrades => upgrades;

    // Kimliðine göre yükseltme tanýmýný bulur.
    private UpgradeData GetUpgradeData(string upgradeId)
    {
        if (upgrades == null ||
            string.IsNullOrWhiteSpace(upgradeId))
        {
            return null;
        }

        foreach (UpgradeData upgrade in upgrades)
        {
            if (upgrade != null &&
                upgrade.upgradeId == upgradeId)
            {
                return upgrade;
            }
        }

        return null;
    }

    // Karakterin kayýt verisini bulur veya oluþturur.
    private CharacterSaveData GetCharacterSaveData(string characterId)
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return null;
        }

        PlayerSaveData saveData = GameDataManager.Instance.SaveData;

        if (saveData.characters == null)
        {
            saveData.characters = new List<CharacterSaveData>();
        }

        foreach (CharacterSaveData character in saveData.characters)
        {
            if (character != null &&
                character.characterId == characterId)
            {
                return character;
            }
        }

        CharacterSaveData newCharacter =
            new CharacterSaveData(characterId);

        saveData.characters.Add(newCharacter);

        return newCharacter;
    }

    // Karakterin belirli bir yükseltme kaydýný bulur.
    private UpgradeSaveData GetUpgradeSaveData(
        CharacterSaveData characterData,
        string upgradeId)
    {
        if (characterData == null ||
            characterData.upgrades == null ||
            string.IsNullOrWhiteSpace(upgradeId))
        {
            return null;
        }

        foreach (UpgradeSaveData upgrade in characterData.upgrades)
        {
            if (upgrade != null &&
                upgrade.upgradeId == upgradeId)
            {
                return upgrade;
            }
        }

        return null;
    }

    // Yükseltmenin mevcut seviyesini döndürür.
    public int GetUpgradeLevel(string characterId, string upgradeId)
    {
        CharacterSaveData characterData =
            GetCharacterSaveData(characterId);

        UpgradeSaveData upgradeSave =
            GetUpgradeSaveData(characterData, upgradeId);

        return upgradeSave != null
            ? Mathf.Max(0, upgradeSave.level)
            : 0;
    }

    // Yükseltmenin karaktere saðladýðý toplam deðeri hesaplar.
    public float GetUpgradeValue(string characterId, string upgradeId)
    {
        UpgradeData upgrade = GetUpgradeData(upgradeId);

        if (upgrade == null)
        {
            return 0f;
        }

        return GetUpgradeLevel(characterId, upgradeId) *
               upgrade.valuePerLevel;
    }

    // Bir sonraki yükseltmenin maliyetini hesaplar.
    public int GetUpgradeCost(string characterId, string upgradeId)
    {
        UpgradeData upgrade = GetUpgradeData(upgradeId);

        if (upgrade == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return -1;
        }

        int level = GetUpgradeLevel(characterId, upgradeId);

        long cost = (long)upgrade.baseCost +
                    (long)level * upgrade.costIncreasePerLevel;

        return (int)System.Math.Max(
            0L,
            System.Math.Min(cost, int.MaxValue)
        );
    }

    // Karakterin yükseltme yapmaya uygun olup olmadýðýný kontrol eder.
    public bool CanUpgrade(string characterId, string upgradeId)
    {
        if (string.IsNullOrWhiteSpace(characterId) ||
            GetUpgradeData(upgradeId) == null)
        {
            return false;
        }

        CharacterUnlockManager unlockManager =
            FindFirstObjectByType<CharacterUnlockManager>();

        if (unlockManager == null ||
            !unlockManager.IsCharacterUnlocked(characterId))
        {
            return false;
        }

        // Karakter tanýmýný merkezi karakter sisteminden alýr.
        CharacterData character =
            unlockManager.FindCharacter(characterId);

        if (character == null)
        {
            return false;
        }

        // Maksimum yükseltme seviyesini kontrol eder.
        return GetUpgradeLevel(characterId, upgradeId) <
               character.maxUpgradeLevel;
    }

    // Oyuncunun yükseltme için yeterli Coin'i olup olmadýðýný kontrol eder.
    public bool HasEnoughCoins(string characterId, string upgradeId)
    {
        if (!CanUpgrade(characterId, upgradeId) ||
            GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            return false;
        }

        int cost = GetUpgradeCost(characterId, upgradeId);

        return cost >= 0 &&
               GameDataManager.Instance.SaveData.coins >= cost;
    }

    // Yükseltme satýn alma iþlemini gerçekleþtirir.
    public bool TryUpgrade(string characterId, string upgradeId)
    {
        if (!HasEnoughCoins(characterId, upgradeId))
        {
            Debug.LogWarning(
                "Yükseltme yapýlamadý: Koþullar uygun deðil!"
            );

            return false;
        }

        CharacterSaveData characterData =
            GetCharacterSaveData(characterId);

        if (characterData == null)
        {
            return false;
        }

        PlayerSaveData saveData = GameDataManager.Instance.SaveData;

        int cost = GetUpgradeCost(characterId, upgradeId);
        int previousCoins = saveData.coins;

        if (characterData.upgrades == null)
        {
            characterData.upgrades = new List<UpgradeSaveData>();
        }

        UpgradeSaveData upgradeSave =
            GetUpgradeSaveData(characterData, upgradeId);

        bool newUpgradeCreated = upgradeSave == null;

        // Yükseltme kaydý yoksa oluþturur.
        if (newUpgradeCreated)
        {
            upgradeSave = new UpgradeSaveData(upgradeId, 0);
            characterData.upgrades.Add(upgradeSave);
        }

        int previousLevel = upgradeSave.level;

        // Coin harcar ve yükseltme seviyesini artýrýr.
        saveData.coins -= cost;
        upgradeSave.level = Mathf.Max(0, previousLevel) + 1;

        // Kayýt baþarýsýz olursa iþlemi geri alýr.
        if (!GameDataManager.Instance.SaveGame())
        {
            saveData.coins = previousCoins;
            upgradeSave.level = previousLevel;

            if (newUpgradeCreated)
            {
                characterData.upgrades.Remove(upgradeSave);
            }

            Debug.LogError(
                "Yükseltme kaydedilemedi. Ýþlem geri alýndý!"
            );

            return false;
        }

        Debug.Log("Yükseltme satýn alýndý: " + upgradeId);

        return true;
    }

    // Ortak Augment yükseltme seviyesini döndürür.
    public int GetAugmentLevel()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            return 0;
        }

        return Mathf.Clamp(
            GameDataManager.Instance.SaveData.augmentLevel,
            0,
            MaxAugmentLevel
        );
    }

    // Oyuncuya sunulacak Augment seçeneði sayýsýný hesaplar.
    public int GetAugmentOptionCount()
    {
        int level = GetAugmentLevel();

        if (level == 0)
        {
            return 0;
        }

        return Mathf.Min(level, 3) + 1;
    }

    // Yeni oyun turundaki baþlangýç Roll hakkýný hesaplar.
    public int GetAugmentRollCount()
    {
        return Mathf.Max(0, GetAugmentLevel() - 3);
    }

    // Bir sonraki Augment yükseltmesinin maliyetini hesaplar.
    public int GetAugmentUpgradeCost()
    {
        int level = GetAugmentLevel();

        // Maksimum seviyede yeni yükseltme yapýlamaz.
        if (level >= MaxAugmentLevel)
        {
            return -1;
        }

        return (level + 1) * 100;
    }

    // Augment yükseltmesi için yeterli Coin olup olmadýðýný kontrol eder.
    public bool CanUpgradeAugment()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            return false;
        }

        int cost = GetAugmentUpgradeCost();

        return cost > 0 &&
               GameDataManager.Instance.SaveData.coins >= cost;
    }

    // Ortak Augment yükseltmesini satýn alýr ve kaydeder.
    public bool TryUpgradeAugment()
    {
        if (!CanUpgradeAugment())
        {
            return false;
        }

        PlayerSaveData saveData =
            GameDataManager.Instance.SaveData;

        int cost = GetAugmentUpgradeCost();

        // Ýþlem öncesindeki deðerleri saklar.
        int previousCoins = saveData.coins;
        int previousLevel = saveData.augmentLevel;

        // Coin harcar ve Augment seviyesini artýrýr.
        saveData.coins -= cost;
        saveData.augmentLevel = GetAugmentLevel() + 1;

        // Kayýt baþarýsýz olursa iþlemi geri alýr.
        if (!GameDataManager.Instance.SaveGame())
        {
            saveData.coins = previousCoins;
            saveData.augmentLevel = previousLevel;

            Debug.LogError(
                "Augment yükseltmesi kaydedilemedi. Ýþlem geri alýndý!"
            );

            return false;
        }

        Debug.Log(
            "Augment yükseltildi. Yeni seviye: " +
            saveData.augmentLevel
        );

        return true;
    }
}