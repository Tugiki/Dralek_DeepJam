
using UnityEngine;

// Bir yükseltmenin temel ayarlarýný tanýmlar.
[System.Serializable]
[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "Dralek/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    // Yükseltmenin benzersiz kimliði.
    [Header("Yükseltme Kimliði")]
    public string upgradeId;

    // Oyuncuya gösterilecek yükseltme adý.
    public string upgradeName;

    // Her seviyede yükseltilecek özellik miktarý.
    [Header("Yükseltme Deðeri")]
    [Min(0.01f)]
    public float valuePerLevel = 1f;

    // Ýlk yükseltmenin Coin maliyeti.
    [Header("Coin Maliyeti")]
    [Min(0)]
    public int baseCost = 50;

    // Her seviyede maliyetin ne kadar artacaðýný belirler.
    [Min(0)]
    public int costIncreasePerLevel = 25;
}
