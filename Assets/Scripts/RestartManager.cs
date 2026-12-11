
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyunun yeniden baþlatýlmasýný yönetir.
public class RestartManager : MonoBehaviour
{
    public void RestartGame()
    {
        // Oyun duraklatýlmýþsa zamaný normale döndürür.
        Time.timeScale = 1f;

        // Yeni tur baþlamadan önce geçici Coin bakiyesini sýfýrlar.
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.StartNewRun();
        }

        // Mevcut oyun sahnesini yeniden yükler.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
