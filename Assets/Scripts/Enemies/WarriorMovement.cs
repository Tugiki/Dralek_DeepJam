using System.Collections;
using UnityEngine;

// Warrior'ýn doðma, hareket ve animasyonlarýný yönetir.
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

    [Header("Görsel ve Silah Ayarlarý")]
    [SerializeField] private Transform enemyWeapon;
    [SerializeField] private bool runSpriteFacesLeft;
    [SerializeField] private bool jumpSpriteFacesLeft;

    [Header("Silah Animasyonu")]
    [SerializeField] private Transform weaponVisual;
    [SerializeField] private bool enableWeaponAnimation = true;

    [SerializeField, Min(1)]
    private int weaponAnimationFPS = 4;

    [SerializeField, Min(0f)]
    private float weaponAnimationAmplitude = 0.05f;

    private Vector3 weaponVisualStartPosition;
    private bool isWalking;
    private float weaponAnimationTime;

    private Vector3 weaponRightPosition;
    private Vector3 weaponRightScale;
    private Quaternion weaponRightRotation;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float spawnSide;
    private bool hasLanded;

    // Warrior'ýn mevcut bakýþ yönünü ve pozunu saklar.
    private float facingDirection = 1f;
    private bool isJumping;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Silahýn baþlangýç deðerlerini saklar.
        if (enemyWeapon != null &&
            enemyWeapon.parent == transform)
        {
            weaponRightPosition = enemyWeapon.localPosition;
            weaponRightScale = enemyWeapon.localScale;
            weaponRightRotation = enemyWeapon.localRotation;

            if (weaponVisual != null &&
                weaponVisual.parent == enemyWeapon)
            {
                weaponVisualStartPosition =
                    weaponVisual.localPosition;
            }
            else
            {
                Debug.LogWarning(
                    "Warrior Weapon Visual atanmamýþ!", this
                );

                weaponVisual = null;
            }
        }
        else
        {
            Debug.LogWarning(
                "Warrior Enemy Weapon atanmamýþ!", this
            );

            enemyWeapon = null;
            weaponVisual = null;
        }
    }

    private void Start()
    {
        spawnSide = Random.value < 0.5f ? -1f : 1f;

        float spawnX =
            spawnSide < 0f ? leftSpawnX : rightSpawnX;

        transform.position = new Vector3(
            spawnX,
            spawnY,
            transform.position.z
        );

        PlayAnimation("Run");

        // Doðduðu anda karakteri ve silahý yönlendirir.
        SetFacingDirection(spawnSide);

        if (animator != null)
        {
            animator.speed = 0f;
        }

        StartCoroutine(WarriorSequence());
    }

    // Haritaya giriþ sýrasýný yönetir.
    private IEnumerator WarriorSequence()
    {
        yield return new WaitForSeconds(waitTime);

        float exitX =
            spawnSide < 0f ? exitLeftX : exitRightX;

        PlayAnimation("Run");

        isWalking = true;

        yield return MoveToPosition(
            new Vector3(
                exitX,
                spawnY,
                transform.position.z
            ),
            exitSpeed
        );

        isWalking = false;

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

        SetFacingDirection(-spawnSide, true);

        PlayAnimation("Jump");

        yield return LaunchMovement(
            launchStart,
            launchEnd
        );

        hasLanded = true;

        SetFacingDirection(-spawnSide);

        PlayAnimation("Run");

        StartCoroutine(MovementLoop());
    }

    // Belirlenen konuma doðru hareket eder.
    private IEnumerator MoveToPosition(
        Vector3 target,
        float speed)
    {
        while (Vector3.Distance(
                   transform.position,
                   target
               ) > 0.01f)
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

    // Kavisli fýrlatma hareketini uygular.
    private IEnumerator LaunchMovement(
        Vector3 start,
        Vector3 end)
    {
        float timer = 0f;

        while (timer < launchDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                timer / launchDuration
            );

            float smoothProgress = Mathf.SmoothStep(
                0f,
                1f,
                progress
            );

            float x = Mathf.Lerp(
                start.x, end.x, smoothProgress
            );

            float y = Mathf.Lerp(
                start.y, end.y, smoothProgress
            );

            float arc =
                Mathf.Sin(progress * Mathf.PI) * arcHeight;

            transform.position = new Vector3(
                x,
                y + arc,
                transform.position.z
            );

            yield return null;
        }

        transform.position = end;
    }

    // Rastgele yatay hareket ve bekleme döngüsü.
    private IEnumerator MovementLoop()
    {
        while (hasLanded)
        {
            float direction =
                Random.value < 0.5f ? -1f : 1f;

            float distance = Random.Range(
                minMoveDistance,
                maxMoveDistance
            );

            float targetX = Mathf.Clamp(
                transform.position.x + direction * distance,
                -8.5f,
                8.5f
            );

            if (Mathf.Abs(
                    transform.position.x - targetX
                ) > 0.01f)
            {
                isWalking = true;

                SetFacingDirection(
                    targetX - transform.position.x
                );

                if (animator != null)
                {
                    animator.speed = 1f;
                }
            }

            while (Mathf.Abs(
                       transform.position.x - targetX
                   ) > 0.01f)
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

            isWalking = false;

            if (animator != null)
            {
                animator.speed = 0f;
            }

            yield return new WaitForSeconds(
                Random.Range(minWaitTime, maxWaitTime)
            );
        }
    }

    private void LateUpdate()
    {
        // Animator sonrasýnda doðru yönü ve konumu korur.
        ApplyFacingDirection();

        if (weaponVisual == null ||
            Time.timeScale == 0f)
        {
            return;
        }

        float offset = 0f;

        if (enableWeaponAnimation && isWalking)
        {
            int fps = Mathf.Max(1, weaponAnimationFPS);

            int frame = Mathf.FloorToInt(
                weaponAnimationTime * fps
            ) % 4;

            // Geri, merkez, ileri, merkez.
            if (frame == 0)
            {
                offset = -weaponAnimationAmplitude;
            }
            else if (frame == 2)
            {
                offset = weaponAnimationAmplitude;
            }

            weaponAnimationTime =
                (weaponAnimationTime + Time.deltaTime)
                % (4f / fps);
        }
        else
        {
            weaponAnimationTime = 0f;
        }

        // Yalnýzca silah görselini hareket ettirir.
        weaponVisual.localPosition =
            weaponVisualStartPosition +
            Vector3.right * offset;
    }

    // Yeni bakýþ yönünü ve hareket pozunu kaydeder.
    private void SetFacingDirection(
        float direction,
        bool jumping = false)
    {
        facingDirection = direction < 0f ? -1f : 1f;
        isJumping = jumping;

        ApplyFacingDirection();
    }

    // Karakter ve silah yönünü birlikte uygular.
    private void ApplyFacingDirection()
    {
        bool sourceFacesLeft =
            isJumping ? jumpSpriteFacesLeft
                      : runSpriteFacesLeft;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX =
                (facingDirection < 0f) != sourceFacesLeft;
        }

        if (enemyWeapon != null)
        {
            enemyWeapon.localPosition = new Vector3(
                weaponRightPosition.x * facingDirection,
                weaponRightPosition.y,
                weaponRightPosition.z
            );

            enemyWeapon.localScale = new Vector3(
                weaponRightScale.x * facingDirection,
                weaponRightScale.y,
                weaponRightScale.z
            );

            enemyWeapon.localRotation = facingDirection > 0f
                ? weaponRightRotation
                : Quaternion.Euler(
                    0f,
                    0f,
                    -weaponRightRotation.eulerAngles.z
                );
        }
    }

    // Belirtilen Animator state'ini oynatýr.
    private void PlayAnimation(string animationName)
    {
        if (animator == null ||
            animator.runtimeAnimatorController == null)
        {
            return;
        }

        int hash = Animator.StringToHash(
            animator.GetLayerName(0) + "." + animationName
        );

        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning(
                "Warrior Animator state bulunamadý: " +
                animationName,
                this
            );

            return;
        }

        animator.speed = 1f;
        animator.Play(hash, 0, 0f);
    }
}