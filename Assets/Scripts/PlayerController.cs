using UnityEngine;

// Oyuncunun hareketlerini ve hareket animasyonlarýný yönetir.
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float slamSpeed = 20f;

    // Zýplama sonrasýnda Ground Slam için gereken bekleme süresi.
    [SerializeField, Min(0f)] private float slamDelay = 0.15f;

    private Rigidbody2D rb;
    private Animator animator;

    // Oyuncunun yatay hareket yönünü tutar.
    private float horizontalInput = 1f;

    private bool isGrounded;
    private bool isGroundSlamming;

    // Ground Slam yeteneðinin kullanýlabileceði zamaný tutar.
    private float slamAvailableTime;

    // Oyuncunun baktýðý yönü dýþarýya bildirir.
    public float FacingDirection => horizontalInput;

    // Ground Slam durumunu dýþarýya bildirir.
    public bool IsGroundSlamming => isGroundSlamming;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Yükseltmeler dahil hareket hýzýný alýr.
        if (GameDataManager.Instance != null)
        {
            moveSpeed = GameDataManager.Instance.CharacterMoveSpeed;
        }
    }

    // Mevcut hareket hýzýný belirtilen katsayýyla deðiþtirir.
    public void MultiplyMoveSpeed(float multiplier)
    {
        if (multiplier <= 0f)
            return;

        moveSpeed *= multiplier;

        Debug.Log("Yeni hareket hýzý: " + moveSpeed);
    }

    private void Update()
    {
        // Oyun durdurulduðunda oyuncu girdilerini engeller.
        if (Time.timeScale == 0f)
        {
            return;
        }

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

            // Ground Slam kullanýmýný belirli bir süre engeller.
            slamAvailableTime = Time.time + slamDelay;
        }

        // Bekleme süresi tamamlandýysa Ground Slam baþlatýr.
        if (!isGrounded && !isGroundSlamming &&
            Time.time >= slamAvailableTime &&
            (Input.GetKeyDown(KeyCode.S) ||
             Input.GetKeyDown(KeyCode.DownArrow)))
        {
            StartGroundSlam();
        }

        // Hareket animasyonlarýný günceller.
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                isGroundSlamming ? 0f : Mathf.Abs(horizontalInput)
            );

            animator.SetBool("IsGrounded", isGrounded);
        }
    }

    private void FixedUpdate()
    {
        // Ground Slam sýrasýnda dikey hareket uygular.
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