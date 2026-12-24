using UnityEngine;

// Bütün sahnelerde ortak kullanýlan Augment kurallarýný tutar.
public static class AugmentRules
{
    // Maksimum Augment yükseltme seviyesi.
    public const int MaxLevel = 6;

    // Her seviyedeki Coin maliyet artýþý.
    private const int CostPerLevel = 100;

    // Seviyenin geçerli sýnýrlar içerisinde kalmasýný saðlar.
    public static int ClampLevel(int level)
    {
        return Mathf.Clamp(level, 0, MaxLevel);
    }

    // Seviyeye göre sunulacak Augment sayýsýný hesaplar.
    public static int GetOptionCount(int level)
    {
        level = ClampLevel(level);

        if (level == 0)
            return 0;

        return Mathf.Min(level, 3) + 1;
    }

    // Yeni oyun turundaki baþlangýç Roll hakkýný hesaplar.
    public static int GetRollCount(int level)
    {
        return Mathf.Max(0, ClampLevel(level) - 3);
    }

    // Bir sonraki yükseltmenin Coin maliyetini hesaplar.
    public static int GetUpgradeCost(int level)
    {
        level = ClampLevel(level);

        if (level >= MaxLevel)
            return -1;

        return (level + 1) * CostPerLevel;
    }
}