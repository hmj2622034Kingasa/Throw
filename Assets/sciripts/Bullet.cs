using UnityEngine;
using System.Collections;

public class Ball : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Collider2D col;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    IEnumerator Start()
    {
        // 生成直後だけ当たり判定を一時停止（即消滅防止）
        col.enabled = false;

        yield return new WaitForSeconds(0.1f);

        col.enabled = true;

        // 直進開始（右方向）
        rb.linearVelocity = Vector2.right * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // プレイヤーに当たったら消える
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            return;
        }

        // それ以外（壁など）で停止
        rb.linearVelocity = Vector2.zero;
    }
}