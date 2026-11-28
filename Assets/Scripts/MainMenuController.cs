
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menü Panelleri")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject modeSelectionPanel;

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
