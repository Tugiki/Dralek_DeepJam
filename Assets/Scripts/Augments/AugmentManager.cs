using System.Collections.Generic;
using UnityEngine;

// Oyun turundaki Augment iþlemlerini yönetir.
public class AugmentManager : MonoBehaviour
{
    [Header("Augment Havuzu")]
    [SerializeField] private AugmentData[] availableAugments;

    [Header("Augment Etkileri")]
    [SerializeField] private AugmentEffects augmentEffects;

    // Tur boyunca seçilen Augment'ler.
    private readonly List<AugmentData> selectedAugments =
        new List<AugmentData>();

    // Mevcut seçim ekranýndaki Augment'ler.
    private List<AugmentData> currentOptions =
        new List<AugmentData>();

    // Seçenek sayýsý ve kalan Roll hakký.
    public int OptionCount { get; private set; }
    public int RemainingRolls { get; private set; }

    // Listelere salt okunur eriþim saðlar.
    public IReadOnlyList<AugmentData> CurrentOptions =>
        currentOptions.AsReadOnly();

    public IReadOnlyList<AugmentData> SelectedAugments =>
        selectedAugments.AsReadOnly();

    // Yeni oyun turunun Augment bilgilerini hazýrlar.
    private void Start()
    {
        int level = GameDataManager.Instance?
            .SaveData?.augmentLevel ?? 0;

        OptionCount = AugmentRules.GetOptionCount(level);
        RemainingRolls = AugmentRules.GetRollCount(level);
    }

    // Rastgele Augment seçenekleri oluþturur.
    public IReadOnlyList<AugmentData> GenerateOptions()
    {
        currentOptions = new List<AugmentData>();

        if (OptionCount == 0 || availableAugments == null)
            return CurrentOptions;

        List<AugmentData> pool = new List<AugmentData>();
        HashSet<string> usedIds = new HashSet<string>();

        // Geçerli ve daha önce seçilmemiþ Augment'leri toplar.
        foreach (AugmentData augment in availableAugments)
        {
            if (augment == null ||
                string.IsNullOrWhiteSpace(augment.augmentId) ||
                HasAugment(augment.augmentId) ||
                !usedIds.Add(augment.augmentId))
                continue;

            pool.Add(augment);
        }

        // Havuz kapasitesine göre rastgele seçenek oluþturur.
        int count = Mathf.Min(OptionCount, pool.Count);

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);

            currentOptions.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return CurrentOptions;
    }

    // Geçerli bir Augment seçimini tur boyunca saklar.
    public bool TrySelectAugment(AugmentData augment)
    {
        // Geçersiz veya tekrar eden seçimleri engeller.
        if (augment == null ||
            !currentOptions.Contains(augment) ||
            HasAugment(augment.augmentId))
            return false;

        // Etki yöneticisinin mevcut olduðunu kontrol eder.
        if (augmentEffects == null)
        {
            Debug.LogError("AugmentEffects atanmamýþ!");
            return false;
        }

        // Etki uygulanamazsa seçimi tamamlamaz.
        if (!augmentEffects.ApplyAugment(augment))
            return false;

        // Baþarýlý seçimi kaydeder ve seçenekleri temizler.
        selectedAugments.Add(augment);
        currentOptions.Clear();

        return true;
    }

    // Bir Roll hakký kullanarak seçenekleri yeniler.
    public bool TryRoll()
    {
        if (RemainingRolls <= 0 || currentOptions.Count == 0)
            return false;

        List<AugmentData> previousOptions = currentOptions;

        GenerateOptions();

        // Baþarýsýz iþlemde eski seçenekleri ve Roll hakkýný korur.
        if (currentOptions.Count == 0)
        {
            currentOptions = previousOptions;
            return false;
        }

        RemainingRolls--;

        return true;
    }

    // Belirtilen Augment'in seçilip seçilmediðini kontrol eder.
    public bool HasAugment(string augmentId)
    {
        foreach (AugmentData augment in selectedAugments)
        {
            if (augment.augmentId == augmentId)
                return true;
        }

        return false;
    }
}