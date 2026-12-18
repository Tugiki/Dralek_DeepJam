using UnityEngine;

// Oyuncunun seçili karakterini yönetir.
public class CharacterSelectionManager : MonoBehaviour
{
    [Header("Karakter Sistemi")]
    [SerializeField] private CharacterUnlockManager unlockManager;

    // Oyuncunun mevcut seçili karakteri.
    private CharacterData selectedCharacter;

    // Diðer sistemlerin seçili karaktere eriþmesini saðlar.
    public CharacterData SelectedCharacter => selectedCharacter;

    private void Start()
    {
        LoadSelectedCharacter();
    }

    // Kayýtlý karakter seçimini yükler.
    private void LoadSelectedCharacter()
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null || manager.SaveData == null)
        {
            Debug.LogError("Karakter seçimi: Kayýt sistemi bulunamadý!");
            return;
        }

        if (unlockManager == null)
        {
            Debug.LogError("CharacterUnlockManager atanmamýþ!");
            return;
        }

        string selectedId = manager.SaveData.selectedCharacterId;

        // Kayýtlý karakterin tanýmýný bulur.
        CharacterData character = unlockManager.FindCharacter(selectedId);

        if (character == null)
        {
            Debug.LogWarning("Kayýtlý karakter bulunamadý!");
            return;
        }

        // Kilitli karakterin yüklenmesini engeller.
        if (!unlockManager.IsCharacterUnlocked(selectedId))
        {
            Debug.LogWarning("Seçili karakterin kilidi açýk deðil!");
            return;
        }

        selectedCharacter = character;

        Debug.Log(character.characterName + " karakteri yüklendi!");
    }

    // Oyuncunun karakter seçimini deðiþtirir.
    public bool SelectCharacter(CharacterData character)
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null || manager.SaveData == null)
        {
            Debug.LogError("Karakter seçimi: Kayýt sistemi bulunamadý!");
            return false;
        }

        if (unlockManager == null)
        {
            Debug.LogError("CharacterUnlockManager atanmamýþ!");
            return false;
        }

        // Karakterin tanýmlý karakterlerden biri olduðunu kontrol eder.
        if (!unlockManager.IsCharacterRegistered(character))
        {
            Debug.LogWarning("Geçersiz veya kayýtlý olmayan karakter!");
            return false;
        }

        // Kilitli karakterlerin seçilmesini engeller.
        if (!unlockManager.IsCharacterUnlocked(character.characterId))
        {
            Debug.LogWarning("Bu karakterin kilidi açýk deðil!");
            return false;
        }

        // Karakter seçimini kalýcý kayýt dosyasýna kaydeder.
        if (!manager.SetSelectedCharacter(character.characterId))
        {
            Debug.LogError("Karakter seçimi kaydedilemedi!");
            return false;
        }

        // Baþarýlý kayýt sonrasýnda seçili karakteri günceller.
        selectedCharacter = character;

        Debug.Log(character.characterName + " seçildi!");

        return true;
    }
}