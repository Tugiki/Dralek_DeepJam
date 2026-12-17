
using UnityEngine;

// Oyunun kalýcý verilerini yöneten merkezi sýnýftýr.
public class GameDataManager : MonoBehaviour
{
    // Diðer sistemlerin merkezi veri yöneticisine eriþmesini saðlar.
    public static GameDataManager Instance { get; private set; }

    // Oyuncunun bütün kayýt verilerini bellekte tutar.
    public PlayerSaveData SaveData { get; private set; }

    // Seçili karakterin yükseltmeler dahil maksimum caný.
    public int CharacterHealth { get; private set; } = 5;

    // Seçili karakterin yükseltmeler dahil hareket hýzý.
    public float CharacterMoveSpeed { get; private set; } = 5f;

    // Tur Coin miktarý deðiþtiðinde arayüzü bilgilendirir.
    public static event System.Action<int> OnRunCoinsChanged;

    // Oyun turunda toplanan geçici Coin miktarýný tutar.
    public int RunCoins { get; private set; } = 0;

    // Tur Coin'lerinin ikinci kez aktarýlmasýný engeller.
    private bool runCoinsBanked = false;

    // Hesaplanan karakter özelliklerini oyun sahnesine aktarýlmak üzere saklar.
    public void SetCharacterStats(int health, float moveSpeed)
    {
        CharacterHealth = health;
        CharacterMoveSpeed = moveSpeed;
    }

    // Yeni oyun turunu sýfýr Coin ile baþlatýr.
    public void StartNewRun()
    {
        RunCoins = 0;
        runCoinsBanked = false;

        // Sýfýrlanan Coin miktarýný arayüze bildirir.
        OnRunCoinsChanged?.Invoke(RunCoins);
    }

    // Oyun turunda geçici Coin miktarýný artýrýr.
    public void AddRunCoins(int amount)
    {
        if (amount <= 0 || runCoinsBanked)
        {
            return;
        }

        RunCoins += amount;

        // Yeni Coin miktarýný arayüze bildirir.
        OnRunCoinsChanged?.Invoke(RunCoins);

        Debug.Log("Tur Coin miktarý: " + RunCoins);
    }

    // Tur boyunca kazanýlan Coin'leri kalýcý bakiyeye aktarýr.
    public void BankRunCoins()
    {
        // Ayný turun Coin'leri daha önce aktarýldýysa iþlemi durdurur.
        if (runCoinsBanked)
        {
            Debug.Log("Tur Coin'leri daha önce aktarýldý.");
            return;
        }

        // Kayýt verisi yoksa aktarým yapmaz.
        if (SaveData == null)
        {
            Debug.LogError("Coin aktarýmý yapýlamadý: Kayýt verisi bulunamadý!");
            return;
        }

        // Tekrarlý aktarýmý engellemek için iþlemi iþaretler.
        runCoinsBanked = true;

        // Bu turda kazanýlan Coin miktarýný alýr.
        int earnedCoins = RunCoins;

        // Kazanýlan Coin'leri kalýcý bakiyeye ekler.
        if (earnedCoins > 0)
        {
            SaveData.coins += earnedCoins;

            // Güncel kalýcý bakiyeyi kayýt dosyasýna yazar.
            SaveGame();
        }

        // Aktarým sonrasýnda geçici bakiyeyi sýfýrlar.
        RunCoins = 0;

        // Sýfýrlanan miktarý arayüze bildirir.
        OnRunCoinsChanged?.Invoke(RunCoins);

        Debug.Log("Tur tamamlandý. Kalýcý bakiyeye aktarýlan Coin: " + earnedCoins);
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

    // Bellekteki oyuncu verilerini dosyaya kaydeder ve sonucu bildirir.
    public bool SaveGame()
    {
        if (SaveData == null)
        {
            Debug.LogError("Kaydedilecek veri bulunamadý!");
            return false;
        }

        // Kayýt sisteminden iþlemin sonucunu alýr.
        return SaveSystem.Save(SaveData);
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
