using UnityEngine;

// Oyuncunun kullanacaðý karakteri seçmesini yönetir.
public class CharacterSelectionManager : MonoBehaviour
{
    // Karakter kilit sistemine eriþim saðlar.
    [Header("Karakter Sistemi")]
    [SerializeField] private CharacterUnlockManager unlockManager;

    // Seçili karakterin tanýmýný bellekte tutar.
    private CharacterData selectedCharacter;

    // Seçili karakterin bilgisine dýþarýdan eriþim saðlar.
    public CharacterData SelectedCharacter => selectedCharacter;

    // Oyun baþladýðýnda kayýtlý karakter seçimini yükler.
    private void Start()
    {
        LoadSelectedCharacter();
    }

    // Kayýtlý karakterin tanýmýný bulur ve seçer.
    private void LoadSelectedCharacter()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            Debug.LogError("Karakter seçimi: Kayýt sistemi bulunamadý!");
            return;
        }

        if (unlockManager == null)
        {
            Debug.LogError("CharacterUnlockManager atanmamýþ!");
            return;
        }

        // Kayýtlý karakter kimliðini alýr.
        string selectedId =
            GameDataManager.Instance.SaveData.selectedCharacterId;

        if (string.IsNullOrWhiteSpace(selectedId))
        {
            Debug.LogWarning("Henüz bir karakter seçilmemiþ!");
            return;
        }

        // Karakter listesini alýr.
        CharacterData[] characters = unlockManager.Characters;

        if (characters == null)
        {
            Debug.LogError("Karakter tanýmlarý bulunamadý!");
            return;
        }

        // Kayýtlý kimliðe karþýlýk gelen karakteri arar.
        foreach (CharacterData character in characters)
        {
            if (character == null)
            {
                continue;
            }

            if (character.characterId == selectedId)
            {
                // Karakterin kilidinin açýk olduðunu doðrular.
                if (!unlockManager.IsCharacterUnlocked(selectedId))
                {
                    Debug.LogWarning("Seçili karakterin kilidi açýk deðil!");
                    return;
                }

                selectedCharacter = character;

                Debug.Log(character.characterName + " karakteri yüklendi!");
                return;
            }
        }

        Debug.LogWarning("Kayýtlý karakter tanýmý bulunamadý: " + selectedId);
    }

    // Kilidi açýk bir karakteri seçer ve kaydeder.
    public bool SelectCharacter(CharacterData character)
    {
        if (character == null ||
            string.IsNullOrWhiteSpace(character.characterId))
        {
            Debug.LogWarning("Geçersiz karakter seçimi!");
            return false;
        }

        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            Debug.LogError("Karakter seçimi: Kayýt sistemi bulunamadý!");
            return false;
        }

        if (unlockManager == null)
        {
            Debug.LogError("CharacterUnlockManager atanmamýþ!");
            return false;
        }

        // Karakter listesinin kullanýlabilir olduðunu kontrol eder.
        if (unlockManager.Characters == null ||
            unlockManager.Characters.Length == 0)
        {
            Debug.LogWarning("Karakter listesi boþ!");
            return false;
        }

        // Seçilecek karakterin kayýtlý karakter listesinde bulunmasýný doðrular.
        bool characterExists = false;

        foreach (CharacterData availableCharacter in unlockManager.Characters)
        {
            if (availableCharacter == character)
            {
                characterExists = true;
                break;
            }
        }

        if (!characterExists)
        {
            Debug.LogWarning("Bu karakter, karakter listesinde bulunmuyor!");
            return false;
        }

        // Seçilmek istenen karakterin kilidini kontrol eder.
        if (!unlockManager.IsCharacterUnlocked(character.characterId))
        {
            Debug.LogWarning("Bu karakterin kilidi açýk deðil!");
            return false;
        }

        // Seçilen karakteri bellekte günceller.
        selectedCharacter = character;

        // Karakter seçimini kalýcý kayda aktarýr.
        GameDataManager.Instance.SetSelectedCharacter(
            character.characterId
        );

        Debug.Log(character.characterName + " seçildi!");

        return true;
    }

    
}