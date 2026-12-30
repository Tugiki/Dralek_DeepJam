using System.Collections;
using UnityEngine;

// Fly'ýn uçuþ hareketlerini ve ortak kanat animasyonunu yönetir.
public class FlyMovement : MonoBehaviour
{
    [Header("Doðma Ayarlarý")]
    [SerializeField] private float spawnY = 6f;
    [SerializeField] private float minSpawnX = -8.5f;
    [SerializeField] private float maxSpawnX = 8.5f;

    [Header("Ýlk Ýniþ Ayarlarý")]
    [SerializeField] private float firstTargetY = 3.5f;
    [SerializeField] private float firstDescentSpeed = 4f;
    [SerializeField] private float firstWaitTime = 1f;

    [Header("Ýkinci Ýniþ Ayarlarý")]
    [SerializeField] private float secondTargetY = 1.5f;
    [SerializeField] private float secondDescentSpeed = 2f;

    [Header("Balon Hareketi Ayarlarý")]
    [SerializeField] private float verticalDistance = 1f;
    [SerializeField] private float horizontalDistance = 1f;
    [SerializeField] private float movementDuration = 2f;

    [Header("Dalýþ Ayarlarý")]
    [SerializeField] private float diveTargetY = -0.1f;
    [SerializeField] private float minDiveInterval = 4f;
    [SerializeField] private float maxDiveInterval = 10f;
    [SerializeField] private float diveSpeed = 4f;

    [Header("Görsel Ayarlar")]
    [SerializeField] private bool mirrorWhenMovingLeft = true;

    private SpriteRenderer spriteRenderer;
    private float currentDirection = 1f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        float randomX = Random.Range(minSpawnX, maxSpawnX);
        transform.position = new Vector3(randomX, spawnY, transform.position.z);
        if (spriteRenderer != null)
            spriteRenderer.flipX = false;
        StartCoroutine(SpawnMovement());
    }

    private IEnumerator SpawnMovement()
    {
        yield return MoveToY(firstTargetY, firstDescentSpeed);
        yield return new WaitForSeconds(firstWaitTime);
        yield return MoveToY(secondTargetY, secondDescentSpeed);
        StartCoroutine(BalloonMovementLoop());
    }

    // Dikey hareket sýrasýnda son bakýþ yönünü korur.
    private IEnumerator MoveToY(float targetY, float speed)
    {
        while (Mathf.Abs(transform.position.y - targetY) > 0.01f)
        {
            Vector3 targetPosition = new Vector3(transform.position.x, targetY, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position,
                targetPosition, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = new Vector3(transform.position.x, targetY, transform.position.z);
    }

    private IEnumerator BalloonMovementLoop()
    {
        float nextDiveTime = Random.Range(minDiveInterval, maxDiveInterval);
        float elapsedTime = 0f;

        while (true)
        {
            if (elapsedTime >= nextDiveTime)
            {
                yield return Dive();
                elapsedTime = 0f;
                nextDiveTime = Random.Range(minDiveInterval, maxDiveInterval);
                continue;
            }

            currentDirection = Random.value < 0.5f ? -1f : 1f;
            float startX = transform.position.x;
            float startY = transform.position.y;
            float targetX = Mathf.Clamp(startX + currentDirection * horizontalDistance,
                minSpawnX, maxSpawnX);
            float targetY = startY - verticalDistance;

            yield return SmoothMovement(startX, startY, targetX, targetY, movementDuration);
            yield return SmoothMovement(targetX, targetY,
                Mathf.Clamp(targetX + currentDirection * horizontalDistance, minSpawnX, maxSpawnX),
                targetY + verticalDistance, movementDuration);

            elapsedTime += movementDuration * 2f;
        }
    }

    private IEnumerator SmoothMovement(float startX, float startY,
        float targetX, float targetY, float duration)
    {
        SetFacingDirection(targetX - startX);
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / duration);
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);
            transform.position = new Vector3(Mathf.Lerp(startX, targetX, smoothProgress),
                Mathf.Lerp(startY, targetY, smoothProgress), transform.position.z);
            yield return null;
        }
        transform.position = new Vector3(targetX, targetY, transform.position.z);
    }

    private IEnumerator Dive()
    {
        float originalY = transform.position.y;
        yield return MoveToY(diveTargetY, diveSpeed);
        yield return MoveToY(originalY, diveSpeed);
    }

    // Tek Right animasyonu sürekli oynar; yalnýzca görsel yönü deðiþir.
    private void SetFacingDirection(float horizontalDelta)
    {
        if (spriteRenderer == null)
            return;

        if (!mirrorWhenMovingLeft)
        {
            spriteRenderer.flipX = false;
            return;
        }

        if (Mathf.Abs(horizontalDelta) > 0.0001f)
            spriteRenderer.flipX = horizontalDelta < 0f;
    }
}
