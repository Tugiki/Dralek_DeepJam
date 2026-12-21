using UnityEngine;
using UnityEngine.SceneManagement;

// Oyun sonu ve tur sonlandýrma iþlemlerini yönetir.
public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("Game Over Arayüzü")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Pause Arayüzü")]
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject pausePanel;

    // Oyun sonu iþleminin tekrar çalýþmasýný engeller.
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        Instance = this;

        IsGameOver = false;

        gameOverPanel.SetActive(false);
    }

    // Oyuncunun caný bittiðinde çaðrýlýr.
    public void GameOver()
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;

        // Tur Coin'lerini kalýcý bakiyeye aktarýr.
        SaveBeforeExit();

        // Tur skorunu kaydeder ve sýralamayý gösterir.
        if (LeaderboardManager.Instance != null)
        {
            if (ScoreManager.Instance != null)
            {
                LeaderboardManager.Instance.SaveScore(
                    ScoreManager.Instance.GetScore()
                );
            }

            LeaderboardManager.Instance.ShowLeaderboard();
        }

        // Duraklatma arayüzünü tamamen gizler.
        pauseButton.SetActive(false);
        pausePanel.SetActive(false);

        // Oyun sonu penceresini açar.
        gameOverPanel.SetActive(true);

        // Oyunu durdurur.
        Time.timeScale = 0f;

        Debug.Log("Game Over: Oyun durduruldu.");
    }

    // Ortak kayýt iþlemini gerçekleþtirir.
    private bool SaveBeforeExit()
    {
        if (GameDataManager.Instance == null)
        {
            Debug.LogError("GameDataManager bulunamadý!");
            return false;
        }

        if (!GameDataManager.Instance.BankRunCoins())
        {
            Debug.LogError("Tur Coin'leri kaydedilemedi!");
            return false;
        }

        return true;
    }

    // Mevcut oyun sahnesini yeniden baþlatýr.
    public void RestartGame()
    {
        if (!SaveBeforeExit())
        {
            return;
        }


        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Oyuncuyu ana menüye döndürür.
    public void BackToMenu()
    {
        if (!SaveBeforeExit())
        {
            return;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    // Oyunu kaydederek kapatýr.
    public void QuitGame()
    {
        if (!SaveBeforeExit())
        {
            return;
        }

        Time.timeScale = 1f;

#if UNITY_EDITOR
        // Unity Editor içerisindeki Play modunu kapatýr.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Derlenmiþ oyunu kapatýr.
        Application.Quit();
#endif
    }
}