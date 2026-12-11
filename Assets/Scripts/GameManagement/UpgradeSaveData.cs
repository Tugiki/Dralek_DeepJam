
using System;

// Yükseltmelerin kayýt dosyasýnda saklanacak bilgilerini tutar.
[System.Serializable]
public class UpgradeSaveData
{
    // Yükseltmenin benzersiz kimliði.
    public string upgradeId;

    // Oyuncunun bu yükseltmede ulaþtýðý seviye.
    public int level;

    // Yeni bir yükseltme kaydý oluþturur.
    public UpgradeSaveData(string id, int currentLevel)
    {
        upgradeId = id;
        level = currentLevel;
    }
}
