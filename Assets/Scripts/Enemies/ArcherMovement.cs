using System.Collections;
using UnityEngine;

// Archer'ýn hareketlerini ve animasyonlarýný yönetir.
public class ArcherMovement : MonoBehaviour
{
    [Header("Doðma Ayarlarý")]
    [SerializeField] private float groundY = -1f;
    [SerializeField] private float leftSpawnX = -9.5f;
    [SerializeField] private float rightSpawnX = 9.5f;

    [Header("Hareket Ayarlarý")]
    [SerializeField] private float targetLeftX = -7.9f;
    [SerializeField] private float targetRightX = 7.9f;
    [SerializeField] private float movementSpeed = 1f;

    [Header("Atýþ Ayarlarý")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private float minShotInterval = 2f;
    [SerializeField] private float maxShotInterval = 6f;
    [SerializeField] private float arrowSpawnOffset = 0.6f;

    [Header("Sahnede Kalma")]
    [SerializeField] private float stayDuration = 15f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float spawnSide;
    private bool isLeaving;
    private Coroutine shootingCoroutine;
    private float aimClipLength = 0.5f;
    private float shootClipLength = 0.25f;
    private float releaseTime = 0.25f;
    private bool awaitingRelease;
    private float lastReleaseTime;
    private int shootStateHash;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            shootStateHash = Animator.StringToHash(
                animator.GetLayerName(0) + ".Shoot");
            animator.fireEvents = true;
        }
        ReadAnimationLengths();
    }

    private void Start()
    {
        spawnSide = Random.value < 0.5f ? -1f : 1f;
        float spawnX = spawnSide < 0f ? leftSpawnX : rightSpawnX;
        transform.position = new Vector3(spawnX, groundY, transform.position.z);
        SetFacingDirection(-spawnSide);
        PlayAnimation("Run");
        StartCoroutine(ArcherSequence());
    }

    // Güncel clip sürelerini otomatik okur.
    private void ReadAnimationLengths()
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == "Archer_Aim")
                aimClipLength = clip.length;
            else if (clip.name == "Archer_Shoot")
            {
                shootClipLength = clip.length;
                // Event yoksa son örnek karesini yaklaþýk olarak kullanýr.
                releaseTime = Mathf.Max(0f, shootClipLength -
                    1f / Mathf.Max(1f, clip.frameRate));
                bool hasReleaseEvent = false;
                foreach (AnimationEvent animationEvent in clip.events)
                {
                    if (animationEvent.functionName != nameof(ReleaseArrow))
                        continue;
                    releaseTime = Mathf.Clamp(animationEvent.time, 0f, shootClipLength);
                    hasReleaseEvent = true;
                    break;
                }
                if (!hasReleaseEvent)
                    Debug.LogWarning("Archer_Shoot son Sprite karesine ReleaseArrow eventi eklenmeli.", this);
            }
        }
    }

    private IEnumerator ArcherSequence()
    {
        float targetX = spawnSide < 0f ? targetLeftX : targetRightX;
        while (Mathf.Abs(transform.position.x - targetX) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position,
                new Vector3(targetX, groundY, transform.position.z), movementSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = new Vector3(targetX, groundY, transform.position.z);
        shootingCoroutine = StartCoroutine(ShootingLoop());
        yield return new WaitForSeconds(stayDuration);
        isLeaving = true;
        awaitingRelease = false;
        if (shootingCoroutine != null)
            StopCoroutine(shootingCoroutine);
        yield return LeaveScreen();
    }

    // Atýþ aralýðýna hazýrlýk ve Shoot animasyonu birlikte dahil edilir.
    private IEnumerator ShootingLoop()
    {
        lastReleaseTime = Time.time;

        while (!isLeaving)
        {
            float interval = Mathf.Max(0.01f, Random.Range(minShotInterval, maxShotInterval));
            float aimDuration = Mathf.Max(0.01f,
                lastReleaseTime + interval - Time.time - releaseTime);

            PlayAnimation("Aim", aimClipLength / aimDuration);
            yield return new WaitForSeconds(aimDuration);
            if (isLeaving)
                yield break;

            // Shoot animasyonu baþlar; Event veya LateUpdate oku oluþturur.
            awaitingRelease = true;
            PlayAnimation("Shoot");

            // Animasyonun gerçek bitiþini bekler, sadece süreye güvenmez.
            float deadline = Time.time + Mathf.Max(0.1f, shootClipLength) * 2f + 0.5f;
            while (!isLeaving && Time.time < deadline)
            {
                yield return null;

                if (animator != null && animator.runtimeAnimatorController != null)
                {
                    AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                    if (state.fullPathHash == shootStateHash &&
                        state.normalizedTime >= 1f && !awaitingRelease)
                        break;
                }
            }

            // Animator ilerleyemezse oyun döngüsünün kilitlenmesini engeller.
            if (awaitingRelease && !isLeaving)
            {
                Debug.LogWarning("Archer Shoot state hedef kareye ulaþamadý; atýþ yedek zamanlamayla yapýldý.", this);
                ReleaseArrow();
            }
        }
    }

    // Event tetiklenmezse animasyonun gerçek ilerlemesini kontrol eder.
    private void LateUpdate()
    {
        if (!awaitingRelease || isLeaving || animator == null ||
            animator.runtimeAnimatorController == null || Time.timeScale == 0f)
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.fullPathHash != shootStateHash)
            return;

        float releaseNormalizedTime = releaseTime / Mathf.Max(0.0001f, shootClipLength);
        if (state.normalizedTime >= releaseNormalizedTime)
            ReleaseArrow();
    }

    // Event ve kare kontrolü ayný metodu kullanýr; ok yalnýzca bir kez çýkar.
    public void ReleaseArrow()
    {
        if (isLeaving || !awaitingRelease)
            return;

        awaitingRelease = false;
        lastReleaseTime = Time.time;
        ShootArrow();
    }

    // Mevcut oyun içi ok nesnesini oluþturur ve görselini çevirir.
    private void ShootArrow()
    {
        if (arrowPrefab == null)
        {
            Debug.LogError("Archer Arrow Prefab atanmamýþ!");
            return;
        }
        float direction = spawnSide < 0f ? 1f : -1f;
        Vector3 arrowPosition = transform.position + Vector3.right * direction * arrowSpawnOffset;
        GameObject arrow = Instantiate(arrowPrefab, arrowPosition, Quaternion.identity);
        ArrowMovement arrowMovement = arrow.GetComponent<ArrowMovement>();
        if (arrowMovement != null)
            arrowMovement.SetDirection(direction);
        else
            Debug.LogError("ArrowMovement scripti Arrow prefabýnda bulunamadý!");

        // Sadece Sprite yönünü deðiþtirir; collider deðiþmez.
        SpriteRenderer arrowSprite = arrow.GetComponentInChildren<SpriteRenderer>();
        if (arrowSprite != null)
            arrowSprite.flipX = direction < 0f;
    }

    private IEnumerator LeaveScreen()
    {
        float exitX = spawnSide < 0f ? leftSpawnX : rightSpawnX;
        SetFacingDirection(spawnSide);
        PlayAnimation("Run");
        while (Mathf.Abs(transform.position.x - exitX) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position,
                new Vector3(exitX, groundY, transform.position.z), movementSpeed * Time.deltaTime);
            yield return null;
        }
        Destroy(gameObject);
    }

    private void SetFacingDirection(float direction)
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = direction < 0f;
    }

    // State'i tam adýyla seçer ve eksik baðlantýyý bildirir.
    private void PlayAnimation(string animationName, float speed = 1f)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;
        int hash = Animator.StringToHash(animator.GetLayerName(0) + "." + animationName);
        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning("Archer Animator state bulunamadý: " + animationName +
                " | Controller: " + animator.runtimeAnimatorController.name +
                " | Layer: " + animator.GetLayerName(0), this);
            return;
        }
        animator.speed = Mathf.Max(0.01f, speed);
        animator.Play(hash, 0, 0f);
    }
}
