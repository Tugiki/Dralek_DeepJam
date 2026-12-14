
using System;
using System.Collections.Generic;

// Oyuncunun bütün kalýcý ilerleme bilgilerini tutar.
[System.Serializable]
public class PlayerSaveData
{
    // Kayýt yapýsýnýn sürümü.
    public int saveVersion = 1;

    // Oyuncunun ortak Coin miktarý.
    public int coins = 0;

    // Oyuncunun seçili karakterinin benzersiz kimliði.
    public string selectedCharacterId = "";

    // Bütün karakterlerin ayrý yükseltme kayýtlarý.
    public List<CharacterSaveData> characters =
        new List<CharacterSaveData>();

    // Bütün karakterlerde ortak olan özel yetenek kayýtlarý.
    public List<SpecialUpgradeSaveData> specialUpgrades =
        new List<SpecialUpgradeSaveData>();

    // Kilidi açýlmýþ karakterlerin kimlikleri.
    public List<string> unlockedCharacterIds =
        new List<string>();

    // Yeni ve varsayýlan bir oyuncu kayýt verisi oluþturur.
    public PlayerSaveData()
    {
        // Listeler baþlangýçta boþ oluþturulur.
    }
}
