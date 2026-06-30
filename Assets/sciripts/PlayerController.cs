using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    public float moveSpeed = 6f;
    public float jumpPower = 12f;

    [Header("弾")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;

    [Header("チャージ")]
    public int ballCharge = 0;
    public int maxCharge = 5;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 移動入力（WASD）
        Vector2 input = Vector2.zero;

        if (Keyboard.current.aKey.isPressed) input.x = -1;
        if (Keyboard.current.dKey.isPressed) input.x = 1;
        if (Keyboard.current.wKey.isPressed) input.y = 1;
        if (Keyboard.current.sKey.isPressed) input.y = -1;

        moveInput = input.normalized;

        // ジャンプ
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }

        // 矢印キーで発射
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            Shoot(Vector2.up);

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            Shoot(Vector2.down);

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            Shoot(Vector2.left);

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            Shoot(Vector2.right);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    void Shoot(Vector2 direction)
    {
        if (ballCharge <= 0) return;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        if (bulletRb != null)
        {
            bulletRb.linearVelocity = direction.normalized * bulletSpeed;
        }

        ballCharge--;

        Debug.Log("残りチャージ: " + ballCharge);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Destroy(collision.gameObject);

            if (ballCharge < maxCharge)
            {
                ballCharge++;
            }

            Debug.Log("チャージ: " + ballCharge);
        }
    }
}