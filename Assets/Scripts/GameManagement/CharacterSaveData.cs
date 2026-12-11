
using System;
using System.Collections.Generic;

// Bir karaktere ait bütün kayýt bilgilerini tutar.
[System.Serializable]
public class CharacterSaveData
{
    // Karakterin benzersiz kimliði.
    public string characterId;

    // Bu karakterin sahip olduðu yükseltmeler.
    public List<UpgradeSaveData> upgrades = new List<UpgradeSaveData>();

    // Yeni karakter kayýt verisi oluþturur.
    public CharacterSaveData(string id)
    {
        characterId = id;
    }
}
