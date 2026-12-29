using UnityEngine;

// Oyuncunun hareketlerini ve hareket animasyonlarýný yönetir.
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float slamSpeed = 20f;

    [SerializeField, Min(0f)]
    private float slamDelay = 0.15f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float horizontalInput = 1f;

    private bool isGrounded;
    private bool isGroundSlamming;

    private float slamAvailableTime;

    // Oyuncunun hareket durumlarýný dýþarýya bildirir.
    public float FacingDirection => horizontalInput;
    public bool IsGroundSlamming => isGroundSlamming;
    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Yükseltmeler dahil hareket hýzýný alýr.
        if (GameDataManager.Instance != null)
        {
            moveSpeed =
                GameDataManager.Instance.CharacterMoveSpeed;
        }

        ApplyCharacterVisuals();
    }

    // Seçili karakterin görsellerini ve animasyonlarýný yükler.
    private void ApplyCharacterVisuals()
    {
        if (GameDataManager.Instance == null)
            return;

        CharacterData character =
            GameDataManager.Instance.SelectedCharacterData;

        if (character == null)
            return;

        if (spriteRenderer != null &&
            character.gameplaySprite != null)
        {
            spriteRenderer.sprite = character.gameplaySprite;
            spriteRenderer.flipX = false;
        }

        if (animator != null &&
            character.animatorController != null)
        {
            animator.runtimeAnimatorController =
                character.animatorController;
        }
    }

    // Hareket hýzýný belirtilen katsayýyla deðiþtirir.
    public void MultiplyMoveSpeed(float multiplier)
    {
        if (multiplier <= 0f)
            return;

        moveSpeed *= multiplier;

        Debug.Log("Yeni hareket hýzý: " + moveSpeed);
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        // Oyuncunun yatay hareket yönünü deðiþtirir.
        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            horizontalInput = 1f;
        }
        else if (Input.GetKeyDown(KeyCode.A) ||
                 Input.GetKeyDown(KeyCode.LeftArrow))
        {
            horizontalInput = -1f;
        }

        // Oyuncu yerdeyse zýplamasýný saðlar.
        if ((Input.GetKeyDown(KeyCode.Space) ||
             Input.GetKeyDown(KeyCode.UpArrow) ||
             Input.GetKeyDown(KeyCode.W)) &&
            isGrounded && !isGroundSlamming)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            isGrounded = false;

            slamAvailableTime = Time.time + slamDelay;
        }

        // Ground Slam hareketini baþlatýr.
        if (!isGrounded && !isGroundSlamming &&
            Time.time >= slamAvailableTime &&
            (Input.GetKeyDown(KeyCode.S) ||
             Input.GetKeyDown(KeyCode.DownArrow)))
        {
            StartGroundSlam();
        }

        UpdateAnimations();
    }

    // Karakterin yönünü ve animasyonlarýný günceller.
    private void UpdateAnimations()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = horizontalInput < 0f;
        }

        if (animator == null ||
            animator.runtimeAnimatorController == null)
        {
            return;
        }

        animator.SetBool("IsGrounded", isGrounded);

        animator.SetBool(
            "IsGroundSlamming",
            isGroundSlamming
        );
    }

    private void FixedUpdate()
    {
        if (isGroundSlamming)
        {
            rb.linearVelocity = new Vector2(0f, -slamSpeed);
            return;
        }

        // Normal yatay hareketi uygular.
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    // Ground Slam hareketini baþlatýr.
    private void StartGroundSlam()
    {
        isGroundSlamming = true;
        rb.linearVelocity = new Vector2(0f, -slamSpeed);
    }

    // Oyuncunun zemine temasýný kontrol eder.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ground")
        {
            isGrounded = true;

            if (isGroundSlamming)
            {
                isGroundSlamming = false;
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    // Oyuncunun zeminden ayrýlmasýný kontrol eder.
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ground")
        {
            isGrounded = false;
        }
    }
}