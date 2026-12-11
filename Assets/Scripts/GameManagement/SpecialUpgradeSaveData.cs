
using System;

// Tüm karakterler için ortak özel yetenek bilgilerini tutar.
[System.Serializable]
public class SpecialUpgradeSaveData
{
    // Özel yeteneðin benzersiz kimliði.
    public string abilityId;

    // Özel yeteneðin kilidinin açýlýp açýlmadýðýný tutar.
    public bool isUnlocked;

    // Yeni bir özel yetenek kayýt verisi oluþturur.
    public SpecialUpgradeSaveData(string id, bool unlocked)
    {
        abilityId = id;
        isUnlocked = unlocked;
    }
}
