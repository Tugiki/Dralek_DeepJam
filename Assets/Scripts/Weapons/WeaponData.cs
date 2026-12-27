using UnityEngine;

// Silahlarýn sahip olabileceði özel pasif türleri.
public enum WeaponPassiveType
{
    None,
    HealOnKills,
    CoinMultiplier
}

// Bir silahýn bütün sabit özelliklerini tutar.
[CreateAssetMenu(
    fileName = "NewWeaponData",
    menuName = "Dralek/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Silah Kimliði")]
    public string weaponId;
    public string weaponName;

    [TextArea(2, 4)]
    public string description;

    [Header("Kilit Ayarlarý")]
    public bool unlockedByDefault;

    [Min(0)]
    public int unlockCost = 0;

    [Header("Silah Özellikleri")]
    [Min(1)]
    public int damage = 1;

    [Min(0.1f)]
    public float length = 1f;

    [Header("Özel Pasif")]
    public WeaponPassiveType passiveType =
        WeaponPassiveType.None;

    [Min(0)]
    public float passiveValue = 1f;

    [Min(1)]
    public int passiveThreshold = 50;

    [Header("Silah Görseli")]
    public Sprite weaponSprite;
}