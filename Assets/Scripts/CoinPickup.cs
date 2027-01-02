using System.Collections;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private Sprite silver, gold;
    [SerializeField] private Sprite[] spinningCoin;
    [SerializeField] private Sprite silverCup, goldCup, littleChest, bigChest;

    private enum Kind { Silver, Gold, Super, Treasure, SilverCup, GoldCup, LittleChest, BigChest }
    private int value;
    private bool reward;
    private bool collected;

    private static Kind Roll(int combo, int roll)
    {
        // 3000 dilimde her 20 combo 150, 60 ve 15 dilim ekler.
        // Son adýmda sadece normal coinden kalan payý daðýt.
        int growth = Mathf.Clamp(combo / 20 - 2, 0, 10) * 15;
        growth = Mathf.Min(growth, (3000 - 750 - 150 - 45) / 15);
        int goldRate = combo < 20 ? 540 : combo < 40 ? 600 : 750 + 10 * growth;
        int superRate = combo < 20 ? 45 : combo < 40 ? 90 : 150 + 4 * growth;
        int treasureRate = combo < 20 ? 15 : combo < 40 ? 30 : 45 + growth;
        if (roll < treasureRate) return Kind.Treasure;
        if (roll < treasureRate + superRate) return Kind.Super;
        if (roll < treasureRate + superRate + goldRate) return Kind.Gold;
        return Kind.Silver;
    }

    public static void Drop(GameObject prefab, Vector3 position)
    {
        int combo = ScoreManager.Instance != null ? ScoreManager.Instance.GetComboMultiplier() : 0;
        Kind kind = Roll(combo, Random.Range(0, 3000));
        int count = kind == Kind.Silver || kind == Kind.Gold ? Random.Range(1, 4) : 1;
        for (int i = 0; i < count; i++)
        {
            float speed = ((i + Random.Range(0.15f, 0.85f)) / count - 0.5f) * 4f;
            Instantiate(prefab, position, Quaternion.identity).GetComponent<CoinPickup>()
                .Launch(kind, speed);
        }
    }

    public static void SpawnReward(GameObject prefab, Vector3 position, int combo)
    {
        Kind kind = combo == 10 ? Kind.SilverCup : combo == 25 ? Kind.GoldCup
            : Random.Range(0, 100) < 70 ? Kind.LittleChest : Kind.BigChest;
        Instantiate(prefab, position, Quaternion.identity).GetComponent<CoinPickup>()
            .Launch(kind, 0f);
    }

    private void Launch(Kind kind, float speed)
    {
        SpriteRenderer image = GetComponent<SpriteRenderer>();
        (image.sprite, value) = kind switch
        {
            Kind.Silver => (silver, 1),
            Kind.Gold => (gold, 2),
            Kind.Super => (spinningCoin[0], 5),
            Kind.Treasure => (spinningCoin[0], 10),
            Kind.SilverCup => (silverCup, 10),
            Kind.GoldCup => (goldCup, 25),
            Kind.LittleChest => (littleChest, 50),
            _ => (bigChest, 100)
        };
        reward = kind >= Kind.SilverCup;
        if (kind == Kind.Treasure)
            StartCoroutine(Spin(image));
        GetComponent<CoinMovement>().Launch(speed, reward);
    }

    private IEnumerator Spin(SpriteRenderer image)
    {
        WaitForSeconds delay = new WaitForSeconds(0.1f);
        int frame = 0;
        while (true)
        {
            image.sprite = spinningCoin[frame];
            yield return delay;
            frame = (frame + 1) % spinningCoin.Length;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;
        if (!reward && ScoreManager.Instance != null)
            ScoreManager.Instance.AddCoinScore(10);
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.AddRunCoins(value);
        Destroy(gameObject);
    }
}
