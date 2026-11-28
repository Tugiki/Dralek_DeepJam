
using System.Collections;
using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    [Header("Doðma Ayarlarý")]
    [SerializeField] private float spawnY = -5.5f;
    [SerializeField] private float minSpawnX = -8.5f;
    [SerializeField] private float maxSpawnX = 8.5f;

    [Header("Yüzeye Çýkma Ayarlarý")]
    [SerializeField] private float groundY = -1f;
    [SerializeField] private float riseSpeed = 2f;
    [SerializeField] private float speedUpDistance = 0.5f;

    [Header("Yatay Hareket Ayarlarý")]
    [SerializeField] private float horizontalSpeed = 2f;
    [SerializeField] private float minMoveDistance = 0.5f;
    [SerializeField] private float maxMoveDistance = 5f;

    [Header("Bekleme Ayarlarý")]
    [SerializeField] private float minWaitTime = 0.3f;
    [SerializeField] private float maxWaitTime = 0.5f;

    // Slime'ýn yüzeye ulaþýp ulaþmadýðýný takip eder.
    private bool hasReachedGround = false;

    private void Start()
    {
        // Rastgele X konumunda yer altýnda doðar.
        float randomX = Random.Range(minSpawnX, maxSpawnX);

        transform.position = new Vector3(
            randomX,
            spawnY,
            transform.position.z
        );
    }

    private void Update()
    {
        // Yüzeye ulaþmadýysa yukarý hareket eder.
        if (!hasReachedGround)
        {
            RiseToGround();
        }
    }

    // Slime'ýn yer altýndan yüzeye çýkmasýný saðlar.
    private void RiseToGround()
    {
        float currentSpeed = riseSpeed;
        float remainingDistance = groundY - transform.position.y;

        // Zemine 0.5 birim kala hýzý iki katýna çýkar.
        if (remainingDistance <= speedUpDistance)
        {
            currentSpeed *= 2f;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(
                transform.position.x,
                groundY,
                transform.position.z
            ),
            currentSpeed * Time.deltaTime
        );

        // Yüzeye ulaþtýðýnda hareket döngüsünü baþlatýr.
        if (Mathf.Abs(transform.position.y - groundY) < 0.001f)
        {
            hasReachedGround = true;
            StartCoroutine(MovementLoop());
        }
    }

    // Rastgele hareket ve bekleme döngüsü.
    private IEnumerator MovementLoop()
    {
        while (true)
        {
            // Rastgele sað veya sol yön seçer.
            float direction = Random.value < 0.5f ? -1f : 1f;

            // Rastgele hareket mesafesi belirler.
            float distance = Random.Range(
                minMoveDistance,
                maxMoveDistance
            );

            // Hareket hedefini ekran sýnýrlarý içerisinde tutar.
            float targetX = Mathf.Clamp(
                transform.position.x + direction * distance,
                minSpawnX,
                maxSpawnX
            );

            // Belirlenen hedefe ulaþana kadar hareket eder.
            while (Mathf.Abs(transform.position.x - targetX) > 0.01f)
            {
                Vector3 targetPosition = new Vector3(
                    targetX,
                    groundY,
                    transform.position.z
                );

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    horizontalSpeed * Time.deltaTime
                );

                yield return null;
            }

            // Hareketten sonra 0.3-0.5 saniye bekler.
            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(waitTime);
        }
    }
}
