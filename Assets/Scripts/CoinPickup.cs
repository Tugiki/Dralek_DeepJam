
using UnityEngine;

// Oyuncunun sahnedeki Coin nesnelerini toplamasýný yönetir.
public class CoinPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Yalnýzca Player ile temas edildiðinde Coin toplanýr.
        if (other.CompareTag("Player"))
        {
            // Mevcut skor ve Combo sistemi korunur.
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddCoinScore(10);
            }

            // Coin ana bakiye yerine geçici tur bakiyesine eklenir.
            if (GameDataManager.Instance != null)
            {
                GameDataManager.Instance.AddRunCoins(1);
            }

            // Coin toplama iþlemini Console'a bildirir.
            Debug.Log("Coin toplandý!");

            // Toplanan Coin nesnesini sahneden kaldýrýr.
            Destroy(gameObject);
        }
    }
}
