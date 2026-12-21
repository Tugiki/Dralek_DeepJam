using UnityEngine;

// Oyunun duraklatýlmasýný ve devam ettirilmesini yönetir.
public class PauseManager : MonoBehaviour
{
    [Header("Pause Arayüzü")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseButton;

    private void Awake()
    {
        // Oyun baþlangýcýnda duraklatma panelini gizler.
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);
    }

    // Oyunu duraklatýr.
    public void PauseGame()
    {
        // Oyun bittiyse duraklatma iþlemini engeller.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
        {
            return;
        }

        // Duraklatma penceresini açar.
        pausePanel.SetActive(true);

        // Duraklatma butonunu gizler.
        pauseButton.SetActive(false);

        // Oyun zamanýný durdurur.
        Time.timeScale = 0f;
    }

    // Duraklatýlan oyunu devam ettirir.
    public void ResumeGame()
    {
        // Oyun bittiyse devam ettirme iþlemini engeller.
        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
        {
            return;
        }

        // Duraklatma penceresini gizler.
        pausePanel.SetActive(false);

        // Duraklatma butonunu tekrar gösterir.
        pauseButton.SetActive(true);

        // Oyun zamanýný normale döndürür.
        Time.timeScale = 1f;
    }
}