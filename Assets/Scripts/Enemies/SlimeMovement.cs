using System.Collections;
using UnityEngine;

// Slime'ýn doðmasýný, hareketlerini ve animasyonlarýný yönetir.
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

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool hasReachedGround;
    private float secondFrameTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        // Art arda yerleþtirilen karelerden ikinci karenin zamanýný hesaplar.
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name != "Slime_Move" || clip.length <= 0f || clip.frameRate <= 0f)
                continue;

            float normalized = 1f / (clip.frameRate * clip.length);
            secondFrameTime = normalized < 1f ? normalized : 0f;
            break;
        }
    }

    private void Start()
    {
        float randomX = Random.Range(minSpawnX, maxSpawnX);
        transform.position = new Vector3(randomX, spawnY, transform.position.z);
        PlayAnimation("Rise");
        if (spriteRenderer != null)
            spriteRenderer.flipX = false;
    }

    private void Update()
    {
        if (!hasReachedGround)
            RiseToGround();
    }

    // Yüzeye çýkarken zemine yakýn hýzlanýr.
    private void RiseToGround()
    {
        float currentSpeed = riseSpeed;
        float remainingDistance = groundY - transform.position.y;
        if (remainingDistance <= speedUpDistance)
            currentSpeed *= 2f;

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(transform.position.x, groundY, transform.position.z),
            currentSpeed * Time.deltaTime);

        if (Mathf.Abs(transform.position.y - groundY) < 0.001f)
        {
            hasReachedGround = true;
            StartCoroutine(MovementLoop());
        }
    }

    private IEnumerator MovementLoop()
    {
        while (true)
        {
            float direction = Random.value < 0.5f ? -1f : 1f;
            float distance = Random.Range(minMoveDistance, maxMoveDistance);
            float targetX = Mathf.Clamp(transform.position.x + direction * distance,
                minSpawnX, maxSpawnX);

            if (Mathf.Abs(transform.position.x - targetX) > 0.01f)
            {
                if (spriteRenderer != null)
                    spriteRenderer.flipX = targetX < transform.position.x;
                // Hareket animasyonu ikinci kareden baþlar.
                PlayAnimation("Move", secondFrameTime);
            }

            while (Mathf.Abs(transform.position.x - targetX) > 0.01f)
            {
                Vector3 targetPosition = new Vector3(targetX, groundY, transform.position.z);
                transform.position = Vector3.MoveTowards(transform.position,
                    targetPosition, horizontalSpeed * Time.deltaTime);
                yield return null;
            }

            // Beklerken iki kareli Idle animasyonunu oynatýr.
            PlayAnimation("Idle");

            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(waitTime);
        }
    }

    // State'i tam adýyla seçer, eksik baðlantýyý bildirir.
    private bool PlayAnimation(string state, float normalizedTime = 0f)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return false;
        int hash = Animator.StringToHash(animator.GetLayerName(0) + "." + state);
        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning("Slime Animator state bulunamadý: " + state, this);
            return false;
        }
        animator.speed = 1f;
        animator.Play(hash, 0, normalizedTime);
        return true;
    }
}
