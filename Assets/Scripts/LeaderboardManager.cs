using UnityEngine;
using TMPro;
using System.Text;
using System.Collections.Generic;

// Oyun skorlarýný kaydeder ve sýralamayý yönetir.
public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    // Eski skor kayýtlarýnýn anahtarýný korur.
    private const string scoreKey = "LeaderboardScore_";

    // Toplam kayýtlý skor sayýsýný saklar.
    private const string scoreCountKey = "LeaderboardScoreCount";

    [SerializeField] private TMP_Text leaderboardText;

    // Bütün kayýtlý skorlarý bellekte tutar.
    private List<int> scores = new List<int>();

    // Son tamamlanan turun sýralama indeksini tutar.
    private int lastScoreIndex = -1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadScores();
    }

    // Kayýtlý skorlarý PlayerPrefs üzerinden yükler.
    private void LoadScores()
    {
        scores.Clear();

        // Yeni kayýt sistemi mevcutsa bütün skorlarý yükler.
        if (PlayerPrefs.HasKey(scoreCountKey))
        {
            int count = PlayerPrefs.GetInt(scoreCountKey, 0);

            for (int i = 0; i < count; i++)
            {
                scores.Add(
                    PlayerPrefs.GetInt(scoreKey + i, 0)
                );
            }
        }
        else
        {
            // Eski sistemdeki 10 skoru korur.
            for (int i = 0; i < 10; i++)
            {
                int score =
                    PlayerPrefs.GetInt(scoreKey + i, 0);

                // Eski boþ sýralarý listeye eklemez.
                if (score > 0)
                {
                    scores.Add(score);
                }
            }
        }

        // Skorlarý büyükten küçüðe sýralar.
        scores.Sort((a, b) => b.CompareTo(a));
    }

    // Yeni skoru doðru sýraya yerleþtirir ve kaydeder.
    public void SaveScore(int newScore)
    {
        int index = 0;

        // Eþit skorlarda eski kayýtlar önceliklidir.
        while (index < scores.Count &&
               scores[index] >= newScore)
        {
            index++;
        }

        // Yeni skoru listeye ekler.
        scores.Insert(index, newScore);

        // Oyuncunun bu turdaki sýrasýný saklar.
        lastScoreIndex = index;

        // Bütün skorlarý kaydeder.
        for (int i = 0; i < scores.Count; i++)
        {
            PlayerPrefs.SetInt(scoreKey + i, scores[i]);
        }

        PlayerPrefs.SetInt(scoreCountKey, scores.Count);
        PlayerPrefs.Save();

        UpdateLeaderboardUI();

        Debug.Log(
            "Skor kaydedildi: " + newScore +
            " | Sýralama: " + (lastScoreIndex + 1)
        );
    }

    // Belirtilen indeksteki skoru döndürür.
    public int GetScoreAt(int index)
    {
        if (index < 0 || index >= scores.Count)
        {
            return 0;
        }

        return scores[index];
    }

    // Oyuncunun son turdaki sýralamasýný döndürür.
    public int GetLastRank()
    {
        return lastScoreIndex + 1;
    }

    // Toplam kayýtlý skor sayýsýný döndürür.
    public int GetScoreCount()
    {
        return scores.Count;
    }

    // Oyuncunun bulunduðu üç sýralamayý hazýrlar.
    public void UpdateLeaderboardUI()
    {
        if (leaderboardText == null)
        {
            return;
        }

        if (lastScoreIndex < 0 ||
            lastScoreIndex >= scores.Count)
        {
            leaderboardText.text = "";
            return;
        }

        // Ýlk ve son sýralardaki sýnýrlarý kontrol eder.
        int startIndex = Mathf.Clamp(
            lastScoreIndex - 1,
            0,
            Mathf.Max(0, scores.Count - 3)
        );

        int endIndex = Mathf.Min(
            startIndex + 3,
            scores.Count
        );

        StringBuilder text = new StringBuilder();

        for (int i = startIndex; i < endIndex; i++)
        {
            // Oyuncunun kendi skorunu vurgular.
            if (i == lastScoreIndex)
            {
                text.Append("<color=#FACC15><b>");
                text.Append(i + 1);
                text.Append(". YOU ");
                text.Append(scores[i]);
                text.Append("</b></color>");
            }
            else
            {
                text.Append(i + 1);
                text.Append(". ——— ");
                text.Append(scores[i]);
            }

            // Son satýrdan sonra boþ satýr oluþturmaz.
            if (i < endIndex - 1)
            {
                text.AppendLine();
            }
        }

        leaderboardText.text = text.ToString();
    }

    // Oyuncunun sýralama sonucunu gösterir.
    public void ShowLeaderboard()
    {
        if (leaderboardText == null)
        {
            return;
        }

        UpdateLeaderboardUI();
        leaderboardText.gameObject.SetActive(true);
    }
}