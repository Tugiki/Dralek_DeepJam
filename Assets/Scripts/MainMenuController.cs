
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Ana menü iþlemlerini yönetir.
public class MainMenuController : MonoBehaviour
{
    [Header("Menü Panelleri")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject modeSelectionPanel;

    [Header("Kalýcý Coin Göstergesi")]
    [SerializeField] private TMP_Text permanentCoinText;

    private void Start()
    {
        // Ana menü açýldýðýnda kalýcý Coin miktarýný gösterir.
        UpdatePermanentCoinUI();
    }

    // Kalýcý Coin miktarýný arayüzde gösterir.
    private void UpdatePermanentCoinUI()
    {
        if (permanentCoinText == null)
        {
            Debug.LogWarning("Permanent Coin Text atanmamýþ!");
            return;
        }

        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SaveData == null)
        {
            Debug.LogWarning("GameDataManager veya kayýt verisi bulunamadý!");
            return;
        }

        // Kayýtlý kalýcý Coin miktarýný ekranda gösterir.
        int coins = GameDataManager.Instance.SaveData.coins;
        permanentCoinText.text = "Coin: " + coins;
    }

    // Oyun modu seçim ekranýný açar.
    public void OpenModeSelection()
    {
        mainMenuPanel.SetActive(false);
        modeSelectionPanel.SetActive(true);
    }

    // Ana menüye geri döner.
    public void BackToMainMenu()
    {
        modeSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Solo seçildiðinde ana oyun sahnesini yükler.
    public void StartSoloGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Quit butonuna basýldýðýnda oyundan çýkar.
    public void QuitGame()
    {
        Application.Quit();
    }
}
