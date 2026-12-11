
using UnityEngine;

// Coin bakiyesine eriþim saðlayan yardýmcý yöneticidir.
// Asýl Coin verisi GameDataManager içerisinde tutulur.
public class CurrencyManager : MonoBehaviour
{
    // Diðer sistemlerin CurrencyManager'a eriþmesini saðlar.
    public static CurrencyManager Instance { get; private set; }

    private void Awake()
    {
        // Ayný yöneticinin birden fazla oluþturulmasýný engeller.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Bu nesneyi aktif CurrencyManager olarak belirler.
        Instance = this;
    }

    // Oyuncunun mevcut Coin bakiyesini döndürür.
    public int GetCoins()
    {
        // Merkezi veri yöneticisi henüz hazýr deðilse sýfýr döndürür.
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            return 0;
        }

        return GameDataManager.Instance.SaveData.coins;
    }

    // Oyuncunun Coin bakiyesine Coin ekler.
    public void AddCoins(int amount)
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.AddCoins(amount);
        }
    }

    // Oyuncunun Coin bakiyesinden harcama yapar.
    public bool SpendCoins(int amount)
    {
        if (GameDataManager.Instance == null)
        {
            return false;
        }

        return GameDataManager.Instance.SpendCoins(amount);
    }
}
