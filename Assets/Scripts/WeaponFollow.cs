using UnityEngine;

// Silahýn konumunu, uzunluðunu ve görsel hareketini yönetir.
public class WeaponFollow : MonoBehaviour
{
    [Header("Silah Konumu")]
    [SerializeField] private Transform player;
    [SerializeField] private float distance = 0.8f;
    [SerializeField] private float verticalOffset = 0f;

    [Header("Ground Slam Konumu")]
    [SerializeField] private Vector2 slamOffset = Vector2.zero;

    [Header("Silah Görseli")]
    [SerializeField] private SpriteRenderer weaponVisual;

    [SerializeField]
    private Vector2 visualOffset =
        new Vector2(-0.3f, 0f);

    [Header("Pixel Art Animasyonu")]
    [SerializeField] private bool enableAnimation = true;

    [SerializeField, Min(1)]
    private int animationFPS = 8;

    [SerializeField, Min(0f)]
    private float animationAmplitude = 0.05f;

    private PlayerController playerController;
    private BoxCollider2D boxCollider;

    private Vector2 originalColliderOffset;

    private float lengthDistanceOffset;

    // Animasyonun kendi zaman sayacý.
    private float animationTime;

    private void Awake()
    {
        if (player != null)
        {
            playerController =
                player.GetComponent<PlayerController>();
        }

        boxCollider = GetComponent<BoxCollider2D>();

        if (boxCollider != null)
        {
            originalColliderOffset = boxCollider.offset;
        }

        ApplyWeaponData();
    }

    // Seçili silahýn görselini ve uzunluðunu uygular.
    private void ApplyWeaponData()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SelectedWeaponData == null)
        {
            return;
        }

        WeaponData weapon =
            GameDataManager.Instance.SelectedWeaponData;

        if (weaponVisual != null &&
            weapon.weaponSprite != null)
        {
            weaponVisual.sprite = weapon.weaponSprite;
            weaponVisual.color = Color.white;
        }

        float length = Mathf.Max(0.1f, weapon.length);

        Vector3 originalScale = transform.localScale;

        if (boxCollider != null)
        {
            float originalWidth =
                boxCollider.size.x *
                Mathf.Abs(originalScale.x);

            lengthDistanceOffset =
                originalWidth * (length - 1f) / 2f;
        }

        transform.localScale = new Vector3(
            originalScale.x * length,
            originalScale.y,
            originalScale.z
        );
    }

    // Oyuncunun hareketinden sonra silahý günceller.
    private void LateUpdate()
    {
        if (player == null || playerController == null)
            return;

        if (Time.timeScale == 0f)
            return;

        float effectiveDistance =
            distance + lengthDistanceOffset;

        // Ground Slam sýrasýnda silahý aþaðý yönlendirir.
        if (playerController.IsGroundSlamming)
        {
            transform.localPosition = new Vector3(
                slamOffset.x,
                -effectiveDistance + slamOffset.y,
                0f
            );

            transform.localRotation =
                Quaternion.Euler(0f, 0f, -90f);

            UpdateWeaponAlignment(1f, false);

            return;
        }

        float direction = playerController.FacingDirection;

        // Silahýn temel konumunu ayarlar.
        transform.localPosition = new Vector3(
            effectiveDistance * direction,
            verticalOffset,
            0f
        );

        transform.localRotation = Quaternion.identity;

        // Animasyon yalnýzca oyuncu yerdeyken çalýþýr.
        bool animate =
            enableAnimation && playerController.IsGrounded;

        UpdateWeaponAlignment(direction, animate);
    }

    // Görsel ve Hitbox hizalamasýný ayrý ayrý yönetir.
    private void UpdateWeaponAlignment(
        float direction, bool animate)
    {
        float animationOffset = 0f;

        if (animate)
        {
            animationOffset = GetAnimationOffset();

            animationTime += Time.deltaTime;
        }
        else
        {
            // Havada animasyonu durdurur ve sayacý sýfýrlar.
            animationTime = 0f;
        }

        if (weaponVisual != null)
        {
            weaponVisual.transform.localPosition =
                new Vector3(
                    (visualOffset.x + animationOffset)
                    * direction,
                    visualOffset.y,
                    0f
                );

            weaponVisual.flipX = direction < 0f;
        }

        // Hitbox yönünü simetrik olarak deðiþtirir.
        if (boxCollider != null)
        {
            boxCollider.offset = new Vector2(
                originalColliderOffset.x * direction,
                originalColliderOffset.y
            );
        }
    }

    // Geri, merkez, ileri, merkez sýrasýyla hareket eder.
    private float GetAnimationOffset()
    {
        int frame = Mathf.FloorToInt(
            animationTime * Mathf.Max(1, animationFPS)
        ) % 4;

        switch (frame)
        {
            case 0:
                return -animationAmplitude;

            case 2:
                return animationAmplitude;

            default:
                return 0f;
        }
    }
}