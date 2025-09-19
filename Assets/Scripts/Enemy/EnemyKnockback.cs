using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyKnockback : MonoBehaviour
{
    public float knockbackForce = 8f;   // 吹っ飛びの強さ（固定値）
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // チャージ攻撃用
    public void ApplyKnockback(Vector2 direction)
    {
        rb.velocity = Vector2.zero; // 直前の動きをリセット
        rb.AddForce(direction.normalized * knockbackForce, ForceMode2D.Impulse);
    }
}
