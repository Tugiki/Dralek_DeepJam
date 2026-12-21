using UnityEngine;

// Oyunun kalýcý ve geçici oyuncu verilerini yönetir.
public class GameDataManager : MonoBehaviour
{
    // Merkezi veri yöneticisine eriþim saðlar.
    public static GameDataManager Instance { get; private set; }

    // Oyuncunun kalýcý kayýt verilerini tutar.
    public PlayerSaveData SaveData { get; private set; }

    // Seçili karakterin oyun baþlangýcýndaki özellikleri.
    public int CharacterHealth { get; private set; } = 5;
    public float CharacterMoveSpeed { get; private set; } = 5f;

    // Tur Coin miktarý deðiþtiðinde arayüzü bilgilendirir.
    public static event System.Action<int> OnRunCoinsChanged;

    // Oyun turunda toplanan geçici Coin miktarý.
    public int RunCoins { get; private set; }

    // Tur Coin'lerinin birden fazla aktarýlmasýný engeller.
    private bool runCoinsBanked;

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
    public void SetCharacterStats(int health, float moveSpeed)
    {
        CharacterHealth = health;
        CharacterMoveSpeed = moveSpeed;
    }

    // Yeni oyun turunu baþlatýr.
    public void StartNewRun()
    {
        RunCoins = 0;
        runCoinsBanked = false;

        OnRunCoinsChanged?.Invoke(RunCoins);
    }

    // Oyun sýrasýnda toplanan Coin'leri geçici bakiyeye ekler.
    public void AddRunCoins(int amount)
    {
        if (amount <= 0 || runCoinsBanked)
        {
            return;
        }

        RunCoins += amount;

        OnRunCoinsChanged?.Invoke(RunCoins);

        Debug.Log("Tur Coin miktarý: " + RunCoins);
    }

    // Tur Coin'lerini kalýcý bakiyeye aktarýr ve sonucu bildirir.
    public bool BankRunCoins()
    {
        // Daha önce aktarýldýysa tekrar Coin eklemez.
        if (runCoinsBanked)
        {
            return true;
        }

        // Kayýt verisinin mevcut olduðunu kontrol eder.
        if (SaveData == null)
        {
            Debug.LogError("Coin aktarýmý için kayýt verisi bulunamadý!");
            return false;
        }

        int earnedCoins = RunCoins;

        // Kazanýlan Coin'leri kalýcý bakiyeye aktarýr.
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
            // Coin kazanýlmasa bile kayýt iþlemini doðrular.
            return false;
        }

        // Baþarýlý aktarýmýn tekrar yapýlmasýný engeller.
        runCoinsBanked = true;

        RunCoins = 0;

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
        {
            return false;
        }

        int previousCoins = SaveData.coins;

        // Yeni bakiyenin geçerli sayý aralýðýnda kalmasýný saðlar.
        long newCoins = (long)previousCoins + amount;

        if (newCoins < 0 || newCoins > int.MaxValue)
        {
            return false;
        }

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

        // Kayýt baþarýsýz olursa önceki seçimi geri yükler.
        if (!SaveGame())
        {
            SaveData.selectedCharacterId = previousId;
            return false;
        }

        return true;
    }
}