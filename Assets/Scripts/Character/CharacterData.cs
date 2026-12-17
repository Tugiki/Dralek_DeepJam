
using UnityEngine;

// Oyundaki bir karakterin temel bilgilerini tanýmlar.
[System.Serializable]
[CreateAssetMenu(fileName = "NewCharacterData", menuName = "Dralek/Character Data")]
public class CharacterData : ScriptableObject
{
    // Karakterin benzersiz kimliði.
    [Header("Karakter Kimliði")]
    public string characterId;

    // Oyuncuya gösterilecek karakter adý.
    public string characterName;

    // Karakterin baþlangýçta açýk olup olmadýðýný belirler.
    public bool unlockedByDefault;

    // Karakter kilidini açmak için gereken Coin miktarý.
    [Header("Kilit Ayarlarý")]
    [Min(0)]
    public int unlockCost = 0;

    // Karakterin maksimum yükseltme seviyesini belirler.
    [Header("Yükseltme Ayarlarý")]
    [Min(1)]
    public int maxUpgradeLevel = 5;

    // Karakterin temel can deðerini belirler.
    [Header("Temel Özellikler")]
    [Min(1)]
    public int baseHealth = 5;

    // Karakterin temel hareket hýzýný belirler.
    [Min(0.1f)]
    public float baseMoveSpeed = 3f;

    // Karakterin oyun içindeki görsel nesnesi.
    [Header("Karakter Görseli")]
    public Sprite characterSprite;

    // Karakterin kullanacaðý silah prefabý.
    [Header("Silah Ayarlarý")]
    public GameObject weaponPrefab;
}
