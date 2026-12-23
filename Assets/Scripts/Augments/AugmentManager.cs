using System.Collections.Generic;
using UnityEngine;

// Oyun turundaki Augment iþlemlerini yönetir.
public class AugmentManager : MonoBehaviour
{
    [Header("Augment Havuzu")]

    // Oyunda seçilebilecek bütün Augment tanýmlarý.
    [SerializeField] private AugmentData[] availableAugments;

    // Mevcut oyun turunda seçilen Augment'ler.
    private readonly List<AugmentData> selectedAugments =
        new List<AugmentData>();

    // Seçim ekranýnda sunulacak Augment sayýsý.
    public int OptionCount { get; private set; }

    // Mevcut oyun turunda kalan Roll hakký.
    public int RemainingRolls { get; private set; }
}