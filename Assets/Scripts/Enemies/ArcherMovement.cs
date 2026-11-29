
using System.Collections;
using UnityEngine;

public class ArcherMovement : MonoBehaviour
{
    [Header("Dogma Ayarlari")]
    [SerializeField] private float groundY = -1f;
    [SerializeField] private float leftSpawnX = -9.5f;
    [SerializeField] private float rightSpawnX = 9.5f;

    [Header("Hareket Ayarlari")]
    [SerializeField] private float targetLeftX = -7.9f;
    [SerializeField] private float targetRightX = 7.9f;
    [SerializeField] private float movementSpeed = 1f;

    [Header("Atis Ayarlari")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private float minShotInterval = 2f;
    [SerializeField] private float maxShotInterval = 6f;
    [SerializeField] private float arrowSpawnOffset = 0.6f;

    [Header("Sahnede Kalma")]
    [SerializeField] private float stayDuration = 15f;

    private float spawnSide;
    private bool isLeaving = false;
    private Coroutine shootingCoroutine;

    private void Start()
    {
        spawnSide = Random.value < 0.5f ? -1f : 1f;

        float spawnX = spawnSide < 0f ? leftSpawnX : rightSpawnX;

        transform.position = new Vector3(
            spawnX,
            groundY,
            transform.position.z
        );

        StartCoroutine(ArcherSequence());
    }

    private IEnumerator ArcherSequence()
    {
        float targetX = spawnSide < 0f ? targetLeftX : targetRightX;

        while (Mathf.Abs(transform.position.x - targetX) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(targetX, groundY, transform.position.z),
                movementSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = new Vector3(
            targetX,
            groundY,
            transform.position.z
        );

        shootingCoroutine = StartCoroutine(ShootingLoop());

        yield return new WaitForSeconds(stayDuration);

        isLeaving = true;

        if (shootingCoroutine != null)
        {
            StopCoroutine(shootingCoroutine);
        }

        yield return LeaveScreen();
    }

    private IEnumerator ShootingLoop()
    {
        while (!isLeaving)
        {
            float waitTime = Random.Range(
                minShotInterval,
                maxShotInterval
            );

            yield return new WaitForSeconds(waitTime);

            if (isLeaving)
            {
                yield break;
            }

            ShootArrow();
        }
    }

    private void ShootArrow()
    {
        if (arrowPrefab == null)
        {
            Debug.LogError("Archer Arrow Prefab atanmamis!");
            return;
        }

        float direction = spawnSide < 0f ? 1f : -1f;

        Vector3 arrowPosition = transform.position +
            Vector3.right * direction * arrowSpawnOffset;

        GameObject arrow = Instantiate(
            arrowPrefab,
            arrowPosition,
            Quaternion.identity
        );

        ArrowMovement arrowMovement =
            arrow.GetComponent<ArrowMovement>();

        if (arrowMovement != null)
        {
            arrowMovement.SetDirection(direction);
        }
        else
        {
            Debug.LogError("ArrowMovement scripti Arrow prefabinda bulunamadi!");
        }
    }

    private IEnumerator LeaveScreen()
    {
        float exitX = spawnSide < 0f ? leftSpawnX : rightSpawnX;

        while (Mathf.Abs(transform.position.x - exitX) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(exitX, groundY, transform.position.z),
                movementSpeed * Time.deltaTime
            );

            yield return null;
        }

        Destroy(gameObject);
    }
}
