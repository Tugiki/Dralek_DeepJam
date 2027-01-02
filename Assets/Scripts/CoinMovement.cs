using UnityEngine;

public class CoinMovement : MonoBehaviour
{
    [SerializeField] private float groundY = -1.5f;
    private Vector2 velocity;
    private float floor;
    private float left;
    private float right;
    private const float Gravity = 16f;

    public void Launch(float horizontalSpeed, bool reward)
    {
        Camera cam = Camera.main;
        float halfWidth = cam != null ? cam.orthographicSize * cam.aspect - 0.3f : 9f;
        float center = cam != null ? cam.transform.position.x : 0f;
        left = center - halfWidth;
        right = center + halfWidth;
        floor = groundY + GetComponent<SpriteRenderer>().bounds.extents.y;
        velocity = new Vector2(horizontalSpeed, reward ? 0f : Random.Range(4f, 6f));
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + velocity.x * dt, left, right);
        pos.y += velocity.y * dt - Gravity * dt * dt * 0.5f;
        velocity.y -= Gravity * dt;
        if (pos.y <= floor && velocity.y <= 0f)
        {
            pos.y = floor;
            enabled = false;
        }
        transform.position = pos;
    }
}
