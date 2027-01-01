using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GiantSlimeBossAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private AnimationClip hitClip;
    [SerializeField] private SpriteRenderer warningPrefab;
    [SerializeField, Min(0)] private float targetDelay = 1f;
    [SerializeField, Min(0)] private float warningDuration = 1.5f;
    [SerializeField, Min(0.01f)] private float blinkInterval = 0.25f;
    [SerializeField, Min(0.01f)] private float jumpDuration = 1f;
    [SerializeField] private float jumpHeight = 3f;
    [SerializeField, Min(0)] private float landingWait = 1f;
    [SerializeField, Min(0)] private float restDuration = 1f;

    [Header("Laser")]
    [SerializeField] private BossSlashWave laserPrefab;
    [SerializeField] private Transform lowLaserPoint;
    [SerializeField] private Transform highLaserPoint;
    [SerializeField] private AnimationClip laserClip;
    [SerializeField, Min(0)] private float laserRest = 2f;
    [SerializeField, Min(0.01f)] private float laserPairDelay = 0.6f;

    private static readonly int Laser = Animator.StringToHash("Base Layer.Laser");
    private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
    private static readonly int Hit = Animator.StringToHash("Base Layer.Hit");
    private static readonly int Jump = Animator.StringToHash("Base Layer.Jump");

    private Rigidbody2D body;
    private Animator animator;
    private readonly SpriteRenderer[] warnings = new SpriteRenderer[3];
    private Vector2 homePosition;
    private bool playingHit;

    public bool CanTakeDamage { get; private set; } = true;
    public float HitDuration => hitClip != null ? hitClip.length : 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        homePosition = body.position;
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public void BeginEntrance(Vector2 landingPosition)
    {
        homePosition = landingPosition;
        CanTakeDamage = false;
        StartCoroutine(Entrance());
    }

    private IEnumerator Entrance()
    {
        // Uyarı sırasında solda bekleyen Boss henüz hasar vermez.
        body.simulated = false;
        yield return WarnAt(homePosition);
        body.simulated = true;
        yield return JumpTo(homePosition);
        CanTakeDamage = true;
        StartLaserPhase();
    }

    public void OnAcceptedHit(bool defeated)
    {
        CanTakeDamage = false;
        // Önceki beklemeyi ve sıradaki atışı iptal et. Uçan lazerler bağımsızdır.
        StopAllCoroutines();
        Play(Hit);
        animator.Update(0f);
        if (defeated)
        {
            body.simulated = false;
            return;
        }
        StartCoroutine(FinishHit());
        StartCoroutine(CounterAttack());
    }

    private IEnumerator FinishHit()
    {
        playingHit = true;
        yield return new WaitForSeconds(HitDuration);
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        while (state.fullPathHash == Hit && state.normalizedTime < 1f)
        {
            yield return null;
            state = animator.GetCurrentAnimatorStateInfo(0);
        }
        Play(Idle);
        playingHit = false;
    }

    private IEnumerator CounterAttack()
    {
        // Hasar kilidi başlangıç noktasına dönünce açılır.
        yield return new WaitForSeconds(targetDelay);

        // Hedefi yalnızca bir kez kaydet. İniş yüksekliği zemine bağlıdır.
        Vector2 target = homePosition;
        if (player != null)
            target.x = player.position.x;

        yield return WarnAt(target);
        yield return JumpTo(target);
        Play(Hit);
        animator.Update(0f);
        yield return FinishHit();
        if (landingWait > HitDuration)
            yield return new WaitForSeconds(landingWait - HitDuration);
        yield return JumpTo(homePosition);
        CanTakeDamage = true;
        yield return new WaitForSeconds(restDuration);
        StartLaserPhase();
    }

    private void StartLaserPhase()
    {
        if (laserPrefab == null || laserClip == null ||
            lowLaserPoint == null || highLaserPoint == null)
        {
            Debug.LogError("Giant Slime lazer bağlantıları eksik.", this);
            return;
        }
        StartCoroutine(FireLasers());
    }

    private IEnumerator FireLasers()
    {
        float windup = laserClip.length - 1f / laserClip.frameRate;
        yield return new WaitForSeconds(0.75f);
        while (true)
        {
            Play(Laser);
            yield return new WaitForSeconds(windup);
            FireLaser(lowLaserPoint);
            yield return new WaitForSeconds(laserPairDelay);
            FireLaser(highLaserPoint);
            Play(Idle);

            // İkinci atıştan sonraki beklemeye yeni çiftin hazırlığı da dahil.
            yield return new WaitForSeconds(Mathf.Max(0f, laserRest - windup));
        }
    }

    private void FireLaser(Transform point)
    {
        BossSlashWave shot = Instantiate(laserPrefab, point.position, Quaternion.identity);
        shot.SetDirection(Vector2.right);
    }

    private IEnumerator WarnAt(Vector2 target)
    {
        CanTakeDamage = false;
        if (warningPrefab != null)
        {
            // İşaretleri sabit hedefin soluna, merkezine ve sağına yerleştir.
            for (int i = 0; i < warnings.Length; i++)
            {
                Vector2 position = target + new Vector2(i - 1, -1f);
                warnings[i] = Instantiate(warningPrefab, position, Quaternion.identity);
            }
        }

        for (float elapsed = 0; elapsed < warningDuration || playingHit; elapsed += Time.deltaTime)
        {
            bool visible = Mathf.FloorToInt(elapsed / blinkInterval) % 2 == 0;
            foreach (SpriteRenderer warning in warnings)
            {
                if (warning != null)
                    warning.enabled = visible;
            }
            yield return null;
        }

        ClearWarnings();
    }

    private IEnumerator JumpTo(Vector2 destination)
    {
        CanTakeDamage = false;
        Play(Jump);
        Vector2 start = body.position;
        var step = new WaitForFixedUpdate();
        float elapsed = 0f;
        while (elapsed < jumpDuration)
        {
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsed / jumpDuration);
            Vector2 position = Vector2.Lerp(start, destination, t);
            position.y += 4f * jumpHeight * t * (1f - t);
            body.MovePosition(position);
            yield return step;
        }
        Play(Idle);
    }

    private void Play(int state)
    {
        if (animator.HasState(0, state))
            animator.Play(state, 0, 0f);
    }

    private void ClearWarnings()
    {
        for (int i = 0; i < warnings.Length; i++)
        {
            if (warnings[i] != null)
                Destroy(warnings[i].gameObject);
            warnings[i] = null;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ClearWarnings();
    }
}
