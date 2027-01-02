using System.Collections.Generic;

// Oyuncunun bütün kalýcý ilerleme bilgilerini tutar.
[System.Serializable]
public class PlayerSaveData
{
    // Kayýt yapýsýnýn sürümü.
    public int saveVersion = 1;

    // Oyuncunun ortak Coin miktarý.
    public int coins = 0;

    // Seçili karakterin benzersiz kimliði.
    public string selectedCharacterId = "";

    // Seçili silahýn benzersiz kimliði.
    public string selectedWeaponId = "";

    // Ortak Augment yükseltme seviyesi.
    public int augmentLevel = 0;
    public int comboLevel;

    // Karakterlerin ayrý yükseltme kayýtlarý.
    public List<CharacterSaveData> characters =
        new List<CharacterSaveData>();

    // Ortak özel yetenek kayýtlarý.
    public List<SpecialUpgradeSaveData> specialUpgrades =
        new List<SpecialUpgradeSaveData>();

    // Kilidi açýlmýþ karakterlerin kimlikleri.
    public List<string> unlockedCharacterIds =
        new List<string>();

    // Kilidi açýlmýþ silahlarýn kimlikleri.
    public List<string> unlockedWeaponIds =
        new List<string>();
}