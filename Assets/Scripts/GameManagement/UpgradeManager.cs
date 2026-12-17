
using System.Collections.Generic;
using UnityEngine;

// Karakterlerin baðýmsýz yükseltme iþlemlerini yönetir.
public class UpgradeManager : MonoBehaviour
{
    // Kullanýlabilecek yükseltme tanýmlarýný Inspector üzerinden alýr.
    [Header("Yükseltme Tanýmlarý")]
    [SerializeField] private UpgradeData[] upgrades;

    // Yükseltme tanýmlarýnýn dýþarýdan okunmasýný saðlar.
    public UpgradeData[] Upgrades => upgrades;

    // Bir karakterin kayýtlý yükseltme verisini bulur.
    private CharacterSaveData GetCharacterSaveData(string characterId)
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return null;
        }

        // Karakter kayýt listesini alýr.
        List<CharacterSaveData> characters =
            GameDataManager.Instance.SaveData.characters;

        // Kayýt listesi null ise yeniden oluþturur.
        if (characters == null)
        {
            characters = new List<CharacterSaveData>();
            GameDataManager.Instance.SaveData.characters = characters;
        }

        // Ýstenen karakterin kayýt verisini arar.
        foreach (CharacterSaveData character in characters)
        {
            if (character != null &&
                character.characterId == characterId)
            {
                return character;
            }
        }

        // Kayýt bulunamazsa yeni karakter kaydý oluþturur.
        CharacterSaveData newCharacter = new CharacterSaveData(characterId);

        characters.Add(newCharacter);

        return newCharacter;
    }

    // Bir karakterin belirli yükseltmedeki mevcut seviyesini getirir.
    public int GetUpgradeLevel(string characterId, string upgradeId)
    {
        // Karakterin kayýt verisini alýr.
        CharacterSaveData characterData =
            GetCharacterSaveData(characterId);

        if (characterData == null ||
            string.IsNullOrWhiteSpace(upgradeId))
        {
            return 0;
        }

        // Yükseltme kayýt listesi null ise baþlangýç seviyesini döndürür.
        if (characterData.upgrades == null)
        {
            characterData.upgrades = new List<UpgradeSaveData>();
            return 0;
        }

        // Ýstenen yükseltmenin kayýtlý seviyesini arar.
        foreach (UpgradeSaveData upgrade in characterData.upgrades)
        {
            if (upgrade != null &&
                upgrade.upgradeId == upgradeId)
            {
                return Mathf.Max(0, upgrade.level);
            }
        }

        // Henüz kayýt bulunmuyorsa baþlangýç seviyesi sýfýrdýr.
        return 0;
    }

    // Karakterin yükseltmeden kazandýðý toplam özellik artýþýný hesaplar.
    public float GetUpgradeValue(string characterId, string upgradeId)
    {
        // Ýlgili yükseltme tanýmýný bulur.
        foreach (UpgradeData upgrade in upgrades)
        {
            if (upgrade != null && upgrade.upgradeId == upgradeId)
            {
                // Kayýtlý seviyeyi, seviye baþýna artýþla çarpar.
                return GetUpgradeLevel(characterId, upgradeId)
                    * upgrade.valuePerLevel;
            }
        }

        // Yükseltme tanýmý bulunamazsa artýþ uygulanmaz.
        return 0f;
    }

    // Bir yükseltmenin sonraki seviyesinin Coin maliyetini hesaplar.
    public int GetUpgradeCost(string characterId, string upgradeId)
    {
        // Yükseltme kimliðinin geçerli olup olmadýðýný kontrol eder.
        if (string.IsNullOrWhiteSpace(characterId) ||
            string.IsNullOrWhiteSpace(upgradeId))
        {
            return -1;
        }

        // Ýstenen yükseltme tanýmýný bulur.
        UpgradeData upgradeData = null;

        if (upgrades == null)
        {
            return -1;
        }

        // Yükseltme tanýmlarý arasýnda arama yapar.
        foreach (UpgradeData upgrade in upgrades)
        {
            // Geçersiz veya boþ kimlikli tanýmlarý atlar.
            if (upgrade == null ||
                string.IsNullOrWhiteSpace(upgrade.upgradeId))
            {
                continue;
            }

            // Ýstenen yükseltme tanýmýný bulur.
            if (upgrade.upgradeId == upgradeId)
            {
                upgradeData = upgrade;
                break;
            }
        }

        // Yükseltme tanýmý bulunamazsa geçersiz deðer döndürür.
        if (upgradeData == null)
        {
            return -1;
        }

        // Karakterin mevcut yükseltme seviyesini alýr.
        int currentLevel = GetUpgradeLevel(characterId, upgradeId);

        // Yükseltme maliyetini hesaplar.
        long calculatedCost = (long)upgradeData.baseCost +
            ((long)currentLevel * upgradeData.costIncreasePerLevel);

        // Maliyetin negatif olmasýný engeller.
        if (calculatedCost < 0)
        {
            return 0;
        }

        // Maliyetin int sýnýrýný aþmasýný engeller.
        if (calculatedCost > int.MaxValue)
        {
            return int.MaxValue;
        }

        // Hesaplanan maliyeti döndürür.
        return (int)calculatedCost;
    }

    // Bir karakterin yükseltme için kullanýlabilir olup olmadýðýný kontrol eder.
    public bool CanUpgrade(string characterId, string upgradeId)
    {
        // Karakter ve yükseltme kimliklerini kontrol eder.
        if (string.IsNullOrWhiteSpace(characterId) ||
            string.IsNullOrWhiteSpace(upgradeId))
        {
            return false;
        }

        // Karakter kilit sistemine eriþir.
        CharacterUnlockManager unlockManager =
            FindFirstObjectByType<CharacterUnlockManager>();

        // Kilit yöneticisinin ve karakter listesinin kullanýlabilir olduðunu kontrol eder.
        if (unlockManager == null ||
            unlockManager.Characters == null ||
            !unlockManager.IsCharacterUnlocked(characterId))
        {
            return false;
        }

        // Karakter tanýmýný bulur.
        CharacterData characterData = null;

        foreach (CharacterData character in unlockManager.Characters)
        {
            if (character != null &&
                character.characterId == characterId)
            {
                characterData = character;
                break;
            }
        }

        if (characterData == null)
        {
            return false;
        }

        // Yükseltme tanýmýnýn mevcut olduðunu kontrol eder.
        if (upgrades == null)
        {
            return false;
        }

        bool upgradeExists = false;

        foreach (UpgradeData upgrade in upgrades)
        {
            if (upgrade != null &&
                upgrade.upgradeId == upgradeId)
            {
                upgradeExists = true;
                break;
            }
        }

        if (!upgradeExists)
        {
            return false;
        }

        // Mevcut seviyenin maksimum seviyenin altýnda olduðunu kontrol eder.
        return GetUpgradeLevel(characterId, upgradeId) <
            characterData.maxUpgradeLevel;
    }

    // Oyuncunun yükseltme için yeterli Coin miktarýna sahip olup olmadýðýný kontrol eder.
    public bool HasEnoughCoins(string characterId, string upgradeId)
    {
        // Yükseltmenin yapýlabilir olduðunu kontrol eder.
        if (!CanUpgrade(characterId, upgradeId))
        {
            return false;
        }

        // Kalýcý kayýt sisteminin mevcut olduðunu kontrol eder.
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            return false;
        }

        // Yükseltmenin maliyetini hesaplar.
        int cost = GetUpgradeCost(characterId, upgradeId);

        if (cost < 0)
        {
            return false;
        }

        // Oyuncunun Coin bakiyesini kontrol eder.
        return GameDataManager.Instance.SaveData.coins >= cost;
    }

    // Bir karakterin yükseltmesini Coin harcayarak satýn alýr.
    public bool TryUpgrade(string characterId, string upgradeId)
    {
        // Yükseltme koþullarýný kontrol eder.
        if (!HasEnoughCoins(characterId, upgradeId))
        {
            Debug.LogWarning("Yükseltme yapýlamadý: Koþullar uygun deðil!");
            return false;
        }

        // Karakterin kayýt verisini alýr.
        CharacterSaveData characterData =
            GetCharacterSaveData(characterId);

        if (characterData == null)
        {
            return false;
        }

        // Yükseltme maliyetini hesaplar.
        int cost = GetUpgradeCost(characterId, upgradeId);

        // Mevcut Coin bakiyesini ve seviyeyi yedekler.
        int previousCoins = GameDataManager.Instance.SaveData.coins;
        int previousLevel = GetUpgradeLevel(characterId, upgradeId);

        // Yükseltme kayýt listesi yoksa oluþturur.
        if (characterData.upgrades == null)
        {
            characterData.upgrades = new List<UpgradeSaveData>();
        }

        // Mevcut yükseltme kaydýný arar.
        UpgradeSaveData upgradeSave = null;

        foreach (UpgradeSaveData upgrade in characterData.upgrades)
        {
            if (upgrade != null &&
                upgrade.upgradeId == upgradeId)
            {
                upgradeSave = upgrade;
                break;
            }
        }

        // Yeni yükseltme kaydý oluþturulup oluþturulmadýðýný takip eder.
        bool newUpgradeCreated = false;

        // Kayýt yoksa yeni yükseltme kaydý oluþturur.
        if (upgradeSave == null)
        {
            upgradeSave = new UpgradeSaveData(upgradeId, 0);
            characterData.upgrades.Add(upgradeSave);
            newUpgradeCreated = true;
        }

        // Coin bakiyesini ve yükseltme seviyesini günceller.
        GameDataManager.Instance.SaveData.coins -= cost;
        upgradeSave.level++;

        // Deðiþiklikleri kaydeder.
        if (!GameDataManager.Instance.SaveGame())
        {
            // Kayýt baþarýsýzsa Coin bakiyesini geri yükler.
            GameDataManager.Instance.SaveData.coins = previousCoins;

            // Yükseltme seviyesini eski hâline getirir.
            upgradeSave.level = previousLevel;

            // Yeni oluþturulan yükseltme kaydýný kaldýrýr.
            if (newUpgradeCreated)
            {
                characterData.upgrades.Remove(upgradeSave);
            }

            Debug.LogError("Yükseltme kaydedilemedi. Ýþlem geri alýndý!");
            return false;
        }

        Debug.Log("Yükseltme satýn alýndý: " + upgradeId);

        return true;
    }
}
