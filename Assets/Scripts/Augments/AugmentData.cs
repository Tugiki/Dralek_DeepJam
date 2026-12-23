using UnityEngine;

// Bir Augment'in temel taným bilgilerini tutar.
[CreateAssetMenu(
    fileName = "NewAugment",
    menuName = "Dralek/Augment Data")]
public class AugmentData : ScriptableObject
{
    [Header("Augment Bilgileri")]

    // Augment'in benzersiz kimliði.
    public string augmentId;

    // Oyuncuya gösterilecek Augment adý.
    public string augmentName;

    // Augment'in oyun üzerindeki etkisinin açýklamasý.
    [TextArea(3, 6)]
    public string description;

    // Seçim ve Pause ekranýnda kullanýlacak görsel.
    public Sprite icon;
}