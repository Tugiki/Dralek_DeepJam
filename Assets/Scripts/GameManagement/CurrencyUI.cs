
using UnityEngine;
using TMPro;

// Oyun sýrasýnda toplanan geçici Coin miktarýný gösterir.
public class CurrencyUI : MonoBehaviour
{
    // Tur Coin miktarýnýn gösterileceði TextMeshPro alaný.
    [SerializeField] private TMP_Text currencyText;

    private void OnEnable()
    {
        // Coin miktarý deðiþtiðinde arayüzün haberdar olmasýný saðlar.
        GameDataManager.OnRunCoinsChanged += UpdateCurrencyUI;
    }

    private void OnDisable()
    {
        // Nesne devre dýþý kaldýðýnda bildirimi dinlemeyi býrakýr.
        GameDataManager.OnRunCoinsChanged -= UpdateCurrencyUI;
    }

    private void Start()
    {
        // Oyun baþladýðýnda mevcut tur Coin miktarýný gösterir.
        UpdateCurrencyUI(
            GameDataManager.Instance != null
                ? GameDataManager.Instance.RunCoins
                : 0
        );
    }

    // Güncel tur Coin miktarýný ekranda gösterir.
    private void UpdateCurrencyUI(int currentCoins)
    {
        if (currencyText == null)
        {
            Debug.LogWarning("CurrencyUI: Text alaný atanmamýþ!");
            return;
        }

        // Yalnýzca bu turda toplanan Coin miktarýný gösterir.
        currencyText.text = "Coin: " + currentCoins;
    }
}
