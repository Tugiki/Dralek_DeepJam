
using System.Collections.Generic;
using UnityEngine;

// Karakterlerin kilit açma iþlemlerini yönetir.
public class CharacterUnlockManager : MonoBehaviour
{
    // Oyundaki karakter tanýmlarýný Inspector üzerinden alýr.
    [Header("Karakter Tanýmlarý")]
    [SerializeField] private CharacterData[] characters;

    // Karakter tanýmlarýnýn dýþarýdan okunmasýný saðlar.
    public CharacterData[] Characters => characters;

    // Baþlangýçta açýk karakterleri kayýt sistemine ekler.
    private void Start()
    {
        InitializeUnlockedCharacters();
    }

    // Baþlangýçta açýk karakterleri kayýt listesine ekler.
    private void InitializeUnlockedCharacters()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            Debug.LogError("Karakter sistemi: GameDataManager bulunamadý!");
            return;
        }

        // Kilidi açýlmýþ karakter listesi null ise yeniden oluþturur.
        if (GameDataManager.Instance.SaveData.unlockedCharacterIds == null)
        {
            GameDataManager.Instance.SaveData.unlockedCharacterIds =
                new List<string>();
        }

        // Güvenli karakter listesini alýr.
        List<string> unlockedIds =
            GameDataManager.Instance.SaveData.unlockedCharacterIds;

        bool changed = false;

        // Karakter dizisi tanýmlanmamýþsa iþlemi güvenle sonlandýrýr.
        if (characters == null)
        {
            Debug.LogWarning("Karakter tanýmlarý henüz atanmamýþ!");
            return;
        }

        // Baþlangýçta açýk karakterleri kayýt listesine ekler.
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

        // Henüz karakter seçilmemiþse ilk açýk karakteri varsayýlan seçer.
        if (string.IsNullOrWhiteSpace(
            GameDataManager.Instance.SaveData.selectedCharacterId))
        {
            foreach (CharacterData character in characters)
            {
                if (character == null ||
                    string.IsNullOrWhiteSpace(character.characterId))
                {
                    continue;
                }

                if (unlockedIds.Contains(character.characterId))
                {
                    GameDataManager.Instance.SaveData.selectedCharacterId =
                        character.characterId;

                    changed = true;
                    break;
                }
            }
        }

        // Deðiþiklik varsa kayýt sistemine aktarýr.
        if (changed)
        {
            GameDataManager.Instance.SaveGame();
        }

        Debug.Log("Karakter kilitleri kontrol edildi.");
    }

    // Bir karakterin kilidinin açýk olup olmadýðýný kontrol eder.
    public bool IsCharacterUnlocked(string characterId)
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return false;
        }

        // Kilidi açýlmýþ karakter listesinin kullanýlabilir olduðunu kontrol eder.
        if (GameDataManager.Instance.SaveData.unlockedCharacterIds == null)
        {
            return false;
        }

        // Karakter kimliðinin açýk karakterler listesinde olup olmadýðýný kontrol eder.
        return GameDataManager.Instance.SaveData
            .unlockedCharacterIds.Contains(characterId);
    }

    // Bir karakterin tanýmlý karakter listesinde bulunup bulunmadýðýný kontrol eder.
    private bool IsCharacterRegistered(CharacterData character)
    {
        if (character == null || characters == null)
        {
            return false;
        }

        // Tanýmlý karakterler arasýnda eþleþme arar.
        foreach (CharacterData availableCharacter in characters)
        {
            if (availableCharacter == character)
            {
                return true;
            }
        }

        return false;
    }

    // Coin karþýlýðýnda karakter kilidini açar.
    public bool TryUnlockCharacter(CharacterData character)
    {
        if (character == null ||
            string.IsNullOrWhiteSpace(character.characterId))
        {
            Debug.LogWarning("Geçersiz karakter tanýmý!");
            return false;
        }

        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            Debug.LogError("GameDataManager bulunamadý!");
            return false;
        }

        // Karakterin sistemde tanýmlý olduðunu doðrular.
        if (!IsCharacterRegistered(character))
        {
            Debug.LogWarning("Bu karakter, karakter listesinde bulunmuyor!");
            return false;
        }

        // Kilidi açýlmýþ karakter listesi null ise yeniden oluþturur.
        if (GameDataManager.Instance.SaveData.unlockedCharacterIds == null)
        {
            GameDataManager.Instance.SaveData.unlockedCharacterIds =
                new List<string>();
        }

        // Karakter zaten açýksa tekrar satýn alýnmasýný engeller.
        if (IsCharacterUnlocked(character.characterId))
        {
            Debug.Log("Bu karakter zaten açýk!");
            return false;
        }

        // Karakterin kilit açma ücretini belirler.
        int cost = Mathf.Max(0, character.unlockCost);

        // Ücret sýfýrdan büyükse Coin harcar.
        if (cost > 0 &&
            !GameDataManager.Instance.SpendCoins(cost))
        {
            Debug.Log("Yetersiz Coin!");
            return false;
        }

        // Karakterin kimliðini açýk karakterler listesine ekler.
        GameDataManager.Instance.SaveData.unlockedCharacterIds
            .Add(character.characterId);

        // Yeni karakter kilidini kalýcý olarak kaydeder.
        GameDataManager.Instance.SaveGame();

        Debug.Log(character.characterName + " karakterinin kilidi açýldý!");

        return true;
    }

    
}
