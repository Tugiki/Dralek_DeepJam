using System.Collections;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    private int score;
    private int combo;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private GameObject rewardPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        UpdateUI();
    }

    public void RegisterKill()
    {
        int limit = GameDataManager.Instance != null ? GameDataManager.Instance.MaxCombo : 100;
        if (combo < limit)
        {
            combo++;
            if (combo == 10 || combo == 25 || combo % 50 == 0)
                SpawnReward();
        }
        UpdateUI();
    }

    public void AddCoinScore(int basePoints)
    {
        score = (int)System.Math.Min(int.MaxValue, score + (long)basePoints * Mathf.Max(1, combo));
        UpdateUI();
    }

    private void SpawnReward()
    {
        Camera cam = Camera.main;
        if (cam == null || rewardPrefab == null)
            return;

        Vector3 center = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, -cam.transform.position.z));
        CoinPickup.SpawnReward(rewardPrefab, center, combo);
        if (comboText != null)
            StartCoroutine(ShowCombo(combo));
    }

    private IEnumerator ShowCombo(int count)
    {
        TMP_Text label = Instantiate(comboText, comboText.transform.parent);
        label.raycastTarget = false;
        label.text = count + " COMBO";
        label.alignment = TextAlignmentOptions.Center;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(520f, 70f);
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            rect.anchoredPosition = Vector2.up * (38f + 32f * t);
            rect.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(Mathf.PI * Mathf.Min(t * 3f, 1f)));
            label.alpha = 1f - Mathf.InverseLerp(0.6f, 1f, t);
            yield return null;
        }
        Destroy(label.gameObject);
    }

    public void ResetCombo()
    {
        combo = 0;
        UpdateUI();
    }

    public int GetScore() => score;
    public int GetComboMultiplier() => combo;

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Skor: " + score;
        if (comboText != null)
            comboText.text = "Combo: " + combo + "x";
    }
}
