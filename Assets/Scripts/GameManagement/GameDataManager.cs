
using UnityEngine;

// Oyunun kalýcý verilerini yöneten merkezi sýnýftýr.
public class GameDataManager : MonoBehaviour
{
    // Diðer sistemlerin merkezi veri yöneticisine eriþmesini saðlar.
    public static GameDataManager Instance { get; private set; }

    // Oyuncunun bütün kayýt verilerini bellekte tutar.
    public PlayerSaveData SaveData { get; private set; }

    // Tur Coin miktarý deðiþtiðinde arayüzü bilgilendirir.
    public static event System.Action<int> OnRunCoinsChanged;

    // Oyun turunda toplanan geçici Coin miktarýný tutar.
    public int RunCoins { get; private set; } = 0;

    // Yeni oyun turunu sýfýr Coin ile baþlatýr.
    public void StartNewRun()
    {
        RunCoins = 0;
    }


    // Oyun turunda geçici Coin miktarýný artýrýr.
    public void AddRunCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        RunCoins += amount;

        // Yeni Coin miktarýný arayüze bildirir.
        OnRunCoinsChanged?.Invoke(RunCoins);

        Debug.Log("Tur Coin miktarý: " + RunCoins);
    }


    private void Awake()
    {
        // Sahnedeki diðer kopyalarýn oluþturulmasýný engeller.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Bu nesneyi merkezi yönetici olarak belirler.
        Instance = this;

        // Sahne deðiþtiðinde yöneticinin korunmasýný saðlar.
        DontDestroyOnLoad(gameObject);

        // Oyun açýlýrken kayýt verilerini yükler.
        LoadGame();
    }

    // Kayýt dosyasýndaki oyuncu verilerini yükler.
    public void LoadGame()
    {
        SaveData = SaveSystem.Load();

        // Yükleme sonrasýnda veri nesnesinin boþ kalmasýný önler.
        if (SaveData == null)
        {
            SaveData = new PlayerSaveData();
        }
    }

    // Bellekteki oyuncu verilerini dosyaya kaydeder.
    public void SaveGame()
    {
        if (SaveData == null)
        {
            Debug.LogError("Kaydedilecek veri bulunamadý!");
            return;
        }

        SaveSystem.Save(SaveData);
    }

    // Oyuncunun ortak Coin miktarýný artýrýr.
    public void AddCoins(int amount)
    {
        if (SaveData == null || amount <= 0)
        {
            return;
        }

        SaveData.coins += amount;

        // Coin deðiþikliðini hemen kaydeder.
        SaveGame();
    }

    // Oyuncunun yeterli Coin'i varsa harcama yapar.
    public bool SpendCoins(int amount)
    {
        if (SaveData == null || amount <= 0)
        {
            return false;
        }

        // Yeterli Coin yoksa iþlem gerçekleþtirilmez.
        if (SaveData.coins < amount)
        {
            return false;
        }

        SaveData.coins -= amount;

        // Harcama sonrasýnda yeni bakiyeyi kaydeder.
        SaveGame();

        return true;
    }

    // Seçili karakterin kimliðini deðiþtirir.
    public void SetSelectedCharacter(string characterId)
    {
        if (SaveData == null || string.IsNullOrWhiteSpace(characterId))
        {
            return;
        }

        SaveData.selectedCharacterId = characterId;

        // Karakter seçimini kalýcý olarak kaydeder.
        SaveGame();
    }
}
