using UnityEngine;

// Karakter seçimini ve kayýtlý karakterin yüklenmesini yönetir.
public class CharacterSelectionManager : MonoBehaviour
{
    [SerializeField] private CharacterUnlockManager unlockManager;

    private CharacterData selectedCharacter;

    // Seçili karaktere dýþarýdan eriþim saðlar.
    public CharacterData SelectedCharacter => selectedCharacter;

    private void Start()
    {
        LoadSelectedCharacter();
    }

    // Kayýtlý karakteri yükler.
    private void LoadSelectedCharacter()
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null ||
            manager.SaveData == null ||
            unlockManager == null)
        {
            Debug.LogError("Karakter seçim sistemi baþlatýlamadý!");
            return;
        }

        string selectedId =
            manager.SaveData.selectedCharacterId;

        CharacterData character =
            unlockManager.FindCharacter(selectedId);

        // Karakterin geçerli ve açýk olduðunu kontrol eder.
        if (character == null ||
            !unlockManager.IsCharacterUnlocked(character.characterId))
        {
            selectedCharacter = null;
            manager.SetCharacterData(null);

            Debug.LogWarning("Kayýtlý karakter bulunamadý!");
            return;
        }

        selectedCharacter = character;

        // Karakter verisini oyun sahnesine aktarýlmak üzere tutar.
        manager.SetCharacterData(character);
    }

    // Açýlmýþ bir karakteri seçer.
    public bool SelectCharacter(CharacterData character)
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null ||
            manager.SaveData == null ||
            unlockManager == null ||
            character == null)
        {
            return false;
        }

        if (!unlockManager.IsCharacterRegistered(character) ||
            !unlockManager.IsCharacterUnlocked(character.characterId))
        {
            return false;
        }

        // Seçimi kalýcý olarak kaydeder.
        if (!manager.SetSelectedCharacter(character.characterId))
        {
            return false;
        }

        selectedCharacter = character;

        // Baþarýlý seçimi merkezi veri yöneticisine aktarýr.
        manager.SetCharacterData(character);

        Debug.Log("Seçili karakter: " + character.characterName);

        return true;
    }
}