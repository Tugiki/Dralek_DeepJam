
using System.Collections;
using UnityEngine;

public class WarriorMovement : MonoBehaviour
{
    [Header("Doðma Ayarlarý")]
    [SerializeField] private float spawnY = -2.5f;
    [SerializeField] private float leftSpawnX = -4.5f;
    [SerializeField] private float rightSpawnX = 4.5f;

    [Header("Bekleme ve Ekrandan Çýkýþ")]
    [SerializeField] private float waitTime = 1.5f;
    [SerializeField] private float exitLeftX = -9.5f;
    [SerializeField] private float exitRightX = 9.5f;
    [SerializeField] private float exitSpeed = 5f;

    [Header("Fýrlatma Ayarlarý")]
    [SerializeField] private float launchY = 1.5f;
    [SerializeField] private float launchDuration = 1.2f;
    [SerializeField] private float arcHeight = 2f;

    [Header("Zemine Ýniþ")]
    [SerializeField] private float groundY = -1f;

    [Header("Yatay Hareket")]
    [SerializeField] private float horizontalSpeed = 2f;
    [SerializeField] private float minMoveDistance = 0.5f;
    [SerializeField] private float maxMoveDistance = 5f;

    [Header("Bekleme Ayarlarý")]
    [SerializeField] private float minWaitTime = 0.3f;
    [SerializeField] private float maxWaitTime = 0.5f;

    private float spawnSide;
    private bool hasLanded = false;

    private void Start()
    {
        spawnSide = Random.value < 0.5f ? -1f : 1f;

        float spawnX = spawnSide < 0f ? leftSpawnX : rightSpawnX;

        transform.position = new Vector3(
            spawnX,
            spawnY,
            transform.position.z
        );

        StartCoroutine(WarriorSequence());
    }

    private IEnumerator WarriorSequence()
    {
        yield return new WaitForSeconds(waitTime);

        float exitX = spawnSide < 0f ? exitLeftX : exitRightX;

        yield return MoveToPosition(
            new Vector3(exitX, spawnY, transform.position.z),
            exitSpeed
        );

        Vector3 launchStart = new Vector3(
            exitX,
            launchY,
            transform.position.z
        );

        Vector3 launchEnd = new Vector3(
            spawnSide < 0f ? leftSpawnX : rightSpawnX,
            groundY,
            transform.position.z
        );

        transform.position = launchStart;

        yield return LaunchMovement(launchStart, launchEnd);

        hasLanded = true;

        StartCoroutine(MovementLoop());
    }

    private IEnumerator MoveToPosition(Vector3 target, float speed)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                speed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
    }

    private IEnumerator LaunchMovement(Vector3 start, Vector3 end)
    {
        float timer = 0f;

        while (timer < launchDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / launchDuration);
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            float x = Mathf.Lerp(start.x, end.x, smoothProgress);
            float y = Mathf.Lerp(start.y, end.y, smoothProgress);

            float arc = Mathf.Sin(progress * Mathf.PI) * arcHeight;

            transform.position = new Vector3(
                x,
                y + arc,
                transform.position.z
            );

            yield return null;
        }

        transform.position = end;
    }

    private IEnumerator MovementLoop()
    {
        while (hasLanded)
        {
            float direction = Random.value < 0.5f ? -1f : 1f;
            float distance = Random.Range(minMoveDistance, maxMoveDistance);

            float targetX = Mathf.Clamp(
                transform.position.x + direction * distance,
                -8.5f,
                8.5f
            );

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

            yield return new WaitForSeconds(
                Random.Range(minWaitTime, maxWaitTime)
            );
        }
    }
}
