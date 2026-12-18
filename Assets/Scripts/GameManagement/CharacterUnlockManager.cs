using System.Collections.Generic;
using UnityEngine;

// Karakterlerin kilit durumlarýný ve satýn alma iþlemlerini yönetir.
[DefaultExecutionOrder(-100)]
public class CharacterUnlockManager : MonoBehaviour
{
    [Header("Karakter Tanýmlarý")]
    [SerializeField] private CharacterData[] characters;

    // Diðer sistemlerin karakter tanýmlarýna eriþmesini saðlar.
    public CharacterData[] Characters => characters;

    private void Start()
    {
        InitializeUnlockedCharacters();
    }

    // Baþlangýçta açýk olmasý gereken karakterleri hazýrlar.
    private void InitializeUnlockedCharacters()
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null || manager.SaveData == null)
        {
            Debug.LogError("Karakter sistemi: Kayýt verisi bulunamadý!");
            return;
        }

        if (characters == null)
        {
            Debug.LogWarning("Karakter tanýmlarý atanmamýþ!");
            return;
        }

        PlayerSaveData saveData = manager.SaveData;

        if (saveData.unlockedCharacterIds == null)
        {
            saveData.unlockedCharacterIds = new List<string>();
        }

        List<string> unlockedIds = saveData.unlockedCharacterIds;

        bool changed = false;

        // Varsayýlan karakterlerin kilitlerini açar.
        foreach (CharacterData character in characters)
        {
            if (character == null ||
                string.IsNullOrWhiteSpace(character.characterId))
            {
                continue;
            }

            if (character.unlockedByDefault &&
                !unlockedIds.Contains(character.characterId))
            {
                unlockedIds.Add(character.characterId);
                changed = true;
            }
        }

        // Henüz karakter seçilmemiþse ilk açýk karakteri seçer.
        if (string.IsNullOrWhiteSpace(saveData.selectedCharacterId))
        {
            foreach (CharacterData character in characters)
            {
                if (character != null &&
                    IsCharacterUnlocked(character.characterId))
                {
                    saveData.selectedCharacterId = character.characterId;
                    changed = true;
                    break;
                }
            }
        }

        // Yalnýzca deðiþiklik yapýldýysa kayýt oluþturur.
        if (changed && !manager.SaveGame())
        {
            Debug.LogError("Baþlangýç karakter verileri kaydedilemedi!");
        }

        Debug.Log("Karakter kilitleri kontrol edildi.");
    }

    // Kimliðine göre karakter tanýmýný bulur.
    public CharacterData FindCharacter(string characterId)
    {
        if (characters == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return null;
        }

        foreach (CharacterData character in characters)
        {
            if (character != null &&
                character.characterId == characterId)
            {
                return character;
            }
        }

        return null;
    }

    // Karakterin kayýtlý karakter listesinde bulunmasýný kontrol eder.
    public bool IsCharacterRegistered(CharacterData character)
    {
        return character != null &&
               FindCharacter(character.characterId) == character;
    }

    // Karakterin kilidinin açýk olup olmadýðýný kontrol eder.
    public bool IsCharacterUnlocked(string characterId)
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null ||
            manager.SaveData == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return false;
        }

        List<string> unlockedIds =
            manager.SaveData.unlockedCharacterIds;

        return unlockedIds != null &&
               unlockedIds.Contains(characterId);
    }

    // Coin karþýlýðýnda karakterin kilidini açar.
    public bool TryUnlockCharacter(CharacterData character)
    {
        if (!IsCharacterRegistered(character))
        {
            Debug.LogWarning("Geçersiz veya kayýtlý olmayan karakter!");
            return false;
        }

        GameDataManager manager = GameDataManager.Instance;

        if (manager == null || manager.SaveData == null)
        {
            Debug.LogError("Kayýt verisi bulunamadý!");
            return false;
        }

        if (IsCharacterUnlocked(character.characterId))
        {
            Debug.Log("Bu karakter zaten açýk!");
            return false;
        }

        PlayerSaveData saveData = manager.SaveData;

        int cost = Mathf.Max(0, character.unlockCost);

        // Oyuncunun yeterli Coin miktarýna sahip olmasýný kontrol eder.
        if (saveData.coins < cost)
        {
            Debug.Log("Yetersiz Coin!");
            return false;
        }

        if (saveData.unlockedCharacterIds == null)
        {
            saveData.unlockedCharacterIds = new List<string>();
        }

        // Ýþlem öncesindeki Coin miktarýný saklar.
        int previousCoins = saveData.coins;

        // Coin harcama ve karakter açma iþlemlerini birlikte yapar.
        saveData.coins -= cost;
        saveData.unlockedCharacterIds.Add(character.characterId);

        // Her iki deðiþikliði tek seferde kaydeder.
        if (!manager.SaveGame())
        {
            // Kayýt baþarýsýz olursa satýn alma iþlemini geri alýr.
            saveData.coins = previousCoins;
            saveData.unlockedCharacterIds.Remove(character.characterId);

            Debug.LogError("Karakter satýn alma iþlemi geri alýndý!");
            return false;
        }

        Debug.Log(character.characterName + " karakterinin kilidi açýldý!");

        return true;
    }
}