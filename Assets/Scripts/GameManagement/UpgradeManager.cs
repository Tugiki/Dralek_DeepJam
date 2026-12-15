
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
}
