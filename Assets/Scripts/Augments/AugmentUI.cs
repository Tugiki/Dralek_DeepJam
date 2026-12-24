using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Augment seçim arayüzünü yönetir.
public class AugmentUI : MonoBehaviour
{
    [Header("Augment Yönetimi")]

    // Augment seçim ve Roll iþlemlerini yöneten sistem.
    [SerializeField] private AugmentManager augmentManager;

    [Header("Augment Arayüzü")]

    // Augment seçim ekranýnýn ana paneli.
    [SerializeField] private GameObject augmentPanel;

    // Augment kartlarýnýn oluþturulacaðý kapsayýcý.
    [SerializeField] private Transform augmentContainer;

    // Bütün Augment'lerde kullanýlan ortak kart prefabý.
    [SerializeField] private GameObject augmentCardPrefab;

    [Header("Roll Arayüzü")]

    // Augment seçeneklerini yenileyen buton.
    [SerializeField] private Button rollButton;

    // Kalan Roll hakkýný gösteren buton yazýsý.
    [SerializeField] private TMP_Text rollButtonText;

    [Header("Pause Arayüzü")]

    // Augment seçimi sýrasýnda gizlenecek Pause butonu.
    [SerializeField] private GameObject pauseButton;
}