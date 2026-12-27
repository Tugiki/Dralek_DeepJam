using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Karakter seçim ekranýný ve karakter kartlarýný yönetir.
public class CharacterSelectionUI : MonoBehaviour
{
    [Header("Karakter Sistemi")]
    [SerializeField] private CharacterUnlockManager unlockManager;
    [SerializeField] private CharacterSelectionManager selectionManager;

    [Header("Karakter Arayüzü")]
    [SerializeField] private Transform characterContainer;
    [SerializeField] private GameObject characterCardPrefab;

    [Header("Ana Menü Arayüzü")]
    [SerializeField] private TMP_Text permanentCoinText;
    [SerializeField] private Image selectedCharacterImage;

    // Karakter seçim ekraný açýldýðýnda kartlarý yeniler.
    private void OnEnable()
    {
        RefreshUI();
    }

    // Karakter kartlarýný ve arayüz bilgilerini günceller.
    public void RefreshUI()
    {
        GameDataManager manager = GameDataManager.Instance;

        if (manager == null ||
            manager.SaveData == null ||
            unlockManager == null ||
            selectionManager == null ||
            characterContainer == null ||
            characterCardPrefab == null)
        {
            Debug.LogWarning("Karakter arayüzü referanslarý eksik!");
            return;
        }

        ClearCards();

        // Kayýtlý karakterler için kart oluþturur.
        if (unlockManager.Characters != null)
        {
            foreach (CharacterData character in
                     unlockManager.Characters)
            {
                if (character == null ||
                    !unlockManager.IsCharacterRegistered(character))
                {
                    continue;
                }

                CreateCard(character);
            }
        }

        UpdateCoinUI();
        UpdateSelectedCharacterImage();
    }

    // Önceki karakter kartlarýný temizler.
    private void ClearCards()
    {
        foreach (Transform child in characterContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    // Belirtilen karakter için arayüz kartý oluþturur.
    private void CreateCard(CharacterData character)
    {
        GameObject card = Instantiate(
            characterCardPrefab,
            characterContainer
        );

        Image characterImage = card.transform
            .Find("CharacterImage").GetComponent<Image>();

        TMP_Text nameText = card.transform
            .Find("CharacterNameText").GetComponent<TMP_Text>();

        TMP_Text statusText = card.transform
            .Find("CharacterStatusText").GetComponent<TMP_Text>();

        Button actionButton = card.transform
            .Find("ActionButton").GetComponent<Button>();

        TMP_Text actionText = actionButton.transform
            .Find("ActionButtonText").GetComponent<TMP_Text>();

        // Karakterin adýný ve görselini gösterir.
        nameText.text = character.characterName;

        characterImage.sprite = character.characterSprite;
        characterImage.preserveAspect = true;
        characterImage.enabled = character.characterSprite != null;

        // Karakterin kilit ve seçim durumunu kontrol eder.
        bool isUnlocked = unlockManager.IsCharacterUnlocked(
            character.characterId
        );

        bool isSelected =
            isUnlocked &&
            selectionManager.SelectedCharacter == character;

        if (isSelected)
        {
            statusText.text = "UNLOCKED";
            actionText.text = "SELECTED";
            actionButton.interactable = false;
        }
        else if (isUnlocked)
        {
            statusText.text = "UNLOCKED";
            actionText.text = "SELECT";
            actionButton.interactable = true;
        }
        else
        {
            int cost = Mathf.Max(0, character.unlockCost);

            statusText.text = "LOCKED";
            actionText.text = "BUY (" + cost + ")";

            actionButton.interactable =
                GameDataManager.Instance.SaveData.coins >= cost;
        }

        // Karakter kartýnýn butonunu ilgili iþleme baðlar.
        actionButton.onClick.AddListener(
            () => HandleCharacterAction(character)
        );
    }

    // Karakter satýn alma veya seçme iþlemini gerçekleþtirir.
    private void HandleCharacterAction(CharacterData character)
    {
        bool success;

        if (unlockManager.IsCharacterUnlocked(character.characterId))
        {
            success = selectionManager.SelectCharacter(character);
        }
        else
        {
            success = unlockManager.TryUnlockCharacter(character);
        }

        // Baþarýlý iþlem sonrasýnda arayüzü yeniler.
        if (success)
        {
            RefreshUI();
        }
    }

    // Kalýcý Coin miktarýný günceller.
    private void UpdateCoinUI()
    {
        if (permanentCoinText == null)
            return;

        permanentCoinText.text =
            "Coin: " + GameDataManager.Instance.SaveData.coins;
    }

    // Ana menüde seçili karakterin görselini günceller.
    public void UpdateSelectedCharacterImage()
    {
        if (selectedCharacterImage == null ||
            selectionManager == null)
        {
            return;
        }

        CharacterData character =
            selectionManager.SelectedCharacter;

        selectedCharacterImage.sprite =
            character != null ? character.characterSprite : null;

        selectedCharacterImage.preserveAspect = true;
        selectedCharacterImage.color = Color.white;
    }
}