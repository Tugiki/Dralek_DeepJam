using UnityEngine;

// Silahýn oyuncuyu takip etmesini ve uzunluðunu yönetir.
public class WeaponFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float distance = 0.8f;

    private PlayerController playerController;

    private void Awake()
    {
        if (player != null)
        {
            playerController =
                player.GetComponent<PlayerController>();
        }

        ApplyWeaponLength();
    }

    // Seçili silahýn uzunluðunu uygular.
    private void ApplyWeaponLength()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.SelectedWeaponData == null)
        {
            return;
        }

        float length = Mathf.Max(
            0.1f,
            GameDataManager.Instance.SelectedWeaponData.length
        );

        Vector3 originalScale = transform.localScale;

        // BoxCollider varsa silahýn dýþa doðru uzamasýný saðlar.
        BoxCollider2D boxCollider =
            GetComponent<BoxCollider2D>();

        if (boxCollider != null)
        {
            float originalWidth =
                boxCollider.size.x *
                Mathf.Abs(originalScale.x);

            distance += originalWidth * (length - 1f) / 2f;
        }

        // Silahýn yatay boyutunu deðiþtirir.
        transform.localScale = new Vector3(
            originalScale.x * length,
            originalScale.y,
            originalScale.z
        );
    }

    private void Update()
    {
        if (player == null || playerController == null)
            return;

        // Ground Slam sýrasýnda silahý aþaðý yönlendirir.
        if (playerController.IsGroundSlamming)
        {
            transform.localPosition = new Vector3(
                0f,
                -distance,
                0f
            );

            transform.localRotation =
                Quaternion.Euler(0f, 0f, -90f);

            return;
        }

        // Normal harekette silahý oyuncunun yönüne taþýr.
        float direction = playerController.FacingDirection;

        transform.localPosition = new Vector3(
            distance * direction,
            0f,
            0f
        );

        transform.localRotation = Quaternion.identity;
    }
}