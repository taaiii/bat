using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [Header("攻撃設定")]
    public Transform attackPoint;
    public float attackRange = 1f;
    public LayerMask enemyLayers;
    public float chargeTime = 0.7f;
    public float attackOffsetX = 1f;
    public float attackDuration = 0.2f;

    private bool isCharging = false;
    private float chargeCounter = 0f;
    private Vector2 chargeDirection = Vector2.right; // デフォルト右向き

    public bool IsCharging => isCharging;

    // ★ Controller から呼ばれる
    public void UpdateChargeDirection(Vector2 input)
    {
        if (input.sqrMagnitude > 0.01f)  // 入力がある場合のみ更新
        {
            chargeDirection = input.normalized; // 360度方向を保持
        }
    }


    public void HoldAttack(float deltaTime)
    {
        if (!isCharging)
        {
            isCharging = true;
            chargeCounter = 0f;
        }

        chargeCounter += deltaTime;
    }

    public void StartAttack()
    {
        isCharging = false;
        chargeCounter = 0f;

        DoAttack(false);
    }

    public void ReleaseChargedAttack()
    {
        if (!isCharging) return;

        isCharging = false;
        bool charged = chargeCounter >= chargeTime;
        chargeCounter = 0f;

        DoAttack(charged);
    }

    private void DoAttack(bool charged)
    {
        Vector2 attackDir;

        if (charged)
        {
            // チャージ攻撃 → チャージ中に入力された360度方向
            attackDir = chargeDirection.normalized;
        }
        else
        {
            // 通常攻撃 → プレイヤーが向いている方向（右向きなら右）
            attackDir = transform.localScale.x >= 0 ? Vector2.right : Vector2.left;
        }

        Vector3 attackPos = attackPoint.position + (Vector3)(attackDir * attackOffsetX);

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPos,
            charged ? attackRange * 1.5f : attackRange,
            enemyLayers
        );

        foreach (Collider2D enemy in hits)
        {
            EnemyKnockback knockback = enemy.GetComponent<EnemyKnockback>();
            if (knockback != null)
            {
                if (charged)
                {
                    knockback.ApplyKnockback(attackDir); // チャージ攻撃ノックバック
                }
                else
                {
                    StartCoroutine(HitFlash(enemy)); // 通常攻撃は色変化のみ
                }
            }
        }
    }


    private IEnumerator HitFlash(Collider2D enemy)
    {
        SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color original = sr.color;
            sr.color = Color.red;
            yield return new WaitForSeconds(2f);
            sr.color = original;
        }
    }


    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        // 攻撃位置を方向に応じてずらす（Gizmo 用）
        Vector3 attackPos = attackPoint.position + (Vector3)(chargeDirection * attackOffsetX);

        Gizmos.color = isCharging ? Color.yellow : Color.red;
        Gizmos.DrawWireSphere(
            attackPos,
            isCharging && chargeCounter >= chargeTime ? attackRange * 1.5f : attackRange
        );
    }
}
