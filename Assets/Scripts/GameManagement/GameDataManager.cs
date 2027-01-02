using UnityEngine;

// Oyunun kalýcý ve geçici oyuncu verilerini yönetir.
public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    public PlayerSaveData SaveData { get; private set; }

    // Seçili karakterin oyun baþlangýcýndaki özellikleri.
    public int CharacterHealth { get; private set; } = 4;
    public int MaxCombo => ComboLimit(SaveData?.comboLevel ?? 0);
    public static int ComboLimit(int level) => level >= 5 ? int.MaxValue : 100 * (1 + Mathf.Max(0, level));

    public int WeaponDamageBonus { get; private set; }
    public int WeaponBonusPixels { get; private set; }
    public float CharacterMoveSpeed { get; private set; } = 5f;

    // Seçili karakterin sahneler arasýnda taþýnan verisi.
    public CharacterData SelectedCharacterData { get; private set; }

    // Seçili silahýn sahneler arasýnda taþýnan verisi.
    public WeaponData SelectedWeaponData { get; private set; }

    // Tur Coin miktarý deðiþtiðinde arayüzü bilgilendirir.
    public static event System.Action<int> OnRunCoinsChanged;

    public int RunCoins { get; private set; }

    private bool runCoinsBanked;

    // Kesirli Coin bonuslarýnýn kaybolmasýný önler.
    private double coinRemainder;

    private void Awake()
    {
        // Birden fazla veri yöneticisi oluþmasýný engeller.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadGame();
    }

    // Karakterin hesaplanmýþ özelliklerini bellekte tutar.
    public void SetCharacterStats(int health, float moveSpeed, int weaponBonusPixels = 0, int weaponDamageBonus = 0)
    {
        CharacterHealth = health;
        CharacterMoveSpeed = moveSpeed;
        WeaponDamageBonus = Mathf.Max(0, weaponDamageBonus);
        WeaponBonusPixels = Mathf.Max(0, weaponBonusPixels);
    }

    // Seçili karakterin verisini bellekte tutar.
    public void SetCharacterData(CharacterData character)
    {
        SelectedCharacterData = character;
    }

    // Seçili silahýn verisini bellekte tutar.
    public void SetWeaponData(WeaponData weapon)
    {
        SelectedWeaponData = weapon;
    }

    // Yeni oyun turunu baþlatýr.
    public void StartNewRun()
    {
        RunCoins = 0;
        coinRemainder = 0;
        runCoinsBanked = false;

        OnRunCoinsChanged?.Invoke(RunCoins);
    }

    // Aktif silahýn Coin çarpanýný getirir.
    private float GetCoinMultiplier()
    {
        if (SelectedWeaponData != null &&
            SelectedWeaponData.passiveType ==
            WeaponPassiveType.CoinMultiplier)
        {
            return Mathf.Max(0f, SelectedWeaponData.passiveValue);
        }

        return 1f;
    }

    // Toplanan Coin'leri silah bonusuyla birlikte ekler.
    public void AddRunCoins(int amount)
    {
        if (amount <= 0 || runCoinsBanked)
            return;

        double total =
            amount * (double)GetCoinMultiplier() + coinRemainder;

        double wholeCoins = System.Math.Floor(total);

        // Kesirli kýsmý sonraki Coin'e aktarýr.
        coinRemainder = total - wholeCoins;

        int earnedCoins = (int)System.Math.Min(
            wholeCoins,
            int.MaxValue - RunCoins
        );

        RunCoins += earnedCoins;

        OnRunCoinsChanged?.Invoke(RunCoins);

        Debug.Log("Tur Coin miktarý: " + RunCoins);
    }

    // Tur Coin'lerini kalýcý bakiyeye aktarýr.
    public bool BankRunCoins()
    {
        if (runCoinsBanked)
            return true;

        if (SaveData == null)
        {
            Debug.LogError("Coin aktarýmý için kayýt verisi bulunamadý!");
            return false;
        }

        int earnedCoins = RunCoins;

        if (earnedCoins > 0)
        {
            if (!ChangeCoins(earnedCoins))
            {
                Debug.LogError("Tur Coin'leri aktarýlamadý!");
                return false;
            }
        }
        else if (!SaveGame())
        {
            return false;
        }

        // Baþarýlý aktarýmýn tekrar yapýlmasýný engeller.
        runCoinsBanked = true;

        RunCoins = 0;
        coinRemainder = 0;

        OnRunCoinsChanged?.Invoke(RunCoins);

        Debug.Log("Kalýcý bakiyeye aktarýlan Coin: " + earnedCoins);

        return true;
    }

    // Oyuncunun kayýt verilerini yükler.
    public void LoadGame()
    {
        SaveData = SaveSystem.Load() ?? new PlayerSaveData();
    }

    // Oyuncunun mevcut verilerini dosyaya kaydeder.
    public bool SaveGame()
    {
        if (SaveData == null)
        {
            Debug.LogError("Kaydedilecek veri bulunamadý!");
            return false;
        }

        return SaveSystem.Save(SaveData);
    }

    // Kalýcý Coin bakiyesini deðiþtirir ve kaydeder.
    private bool ChangeCoins(int amount)
    {
        if (SaveData == null)
            return false;

        int previousCoins = SaveData.coins;

        long newCoins = (long)previousCoins + amount;

        if (newCoins < 0 || newCoins > int.MaxValue)
            return false;

        SaveData.coins = (int)newCoins;

        // Kayýt baþarýsýz olursa eski bakiyeyi geri yükler.
        if (!SaveGame())
        {
            SaveData.coins = previousCoins;
            return false;
        }

        return true;
    }

    // Kalýcý bakiyeye Coin ekler.
    public void AddCoins(int amount)
    {
        if (amount > 0)
        {
            ChangeCoins(amount);
        }
    }

    // Kalýcý bakiyeden Coin harcar.
    public bool SpendCoins(int amount)
    {
        return amount > 0 && ChangeCoins(-amount);
    }

    // Seçili karakteri kaydeder.
    public bool SetSelectedCharacter(string characterId)
    {
        if (SaveData == null ||
            string.IsNullOrWhiteSpace(characterId))
        {
            return false;
        }

        string previousId = SaveData.selectedCharacterId;

        SaveData.selectedCharacterId = characterId;

        if (!SaveGame())
        {
            SaveData.selectedCharacterId = previousId;
            return false;
        }

        return true;
    }
}