using UnityEngine;

// Karakterin sabit özelliklerini ve görsel verilerini tutar.
[System.Serializable]
[CreateAssetMenu(
    fileName = "NewCharacterData",
    menuName = "Dralek/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Karakter Kimliði")]
    public string characterId;
    public string characterName;
    public bool unlockedByDefault;

    [Header("Kilit Ayarlarý")]
    [Min(0)]
    public int unlockCost = 0;

    [Header("Yükseltme Ayarlarý")]
    [Min(1)]
    public int maxUpgradeLevel = 5;

    [Header("Temel Özellikler")]
    [Min(1)]
    public int baseHealth = 4;

    [Min(0.1f)]
    public float baseMoveSpeed = 3f;

    [Header("Menü Portresi")]
    public Sprite characterSprite;

    [Header("Oyun Ýçi Görseller")]
    public Sprite gameplaySprite;
    public RuntimeAnimatorController animatorController;
}