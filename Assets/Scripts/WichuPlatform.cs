using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class WichuPlatform : MonoBehaviour
{
    public enum PlatformType
    {
        Moving,
        Bounce,
        Disappear
    }

    [Header("平台種類")]
    public PlatformType platformType;

    [Header("左右移動設定")]
    public float moveDistance = 1.5f;
    public float moveSpeed = 1.5f;

    [Header("彈跳平台設定")]
    public float bounceForce = 16f;

    [Header("消失平台設定")]
    public float disappearDelay = 1.5f;
    public float respawnDelay = 3f;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;

    private Vector2 startPosition;
    private Color originalColor;

    private bool isDisappearing = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        boxCollider = GetComponent<BoxCollider2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosition = rb.position;

        originalColor = spriteRenderer.color;
    }

    void FixedUpdate()
    {
        if (platformType == PlatformType.Moving)
        {
            MovePlatform();
        }
    }

    // 左右移動
    void MovePlatform()
    {
        float offset =
            Mathf.Sin(Time.fixedTime * moveSpeed)
            * moveDistance;

        Vector2 targetPosition = new Vector2(
            startPosition.x + offset,
            startPosition.y
        );

        rb.MovePosition(targetPosition);
    }

    // 取得平台移動速度
    public float GetMoveVelocity()
    {
        if (platformType != PlatformType.Moving)
        {
            return 0f;
        }

        return Mathf.Cos(
            Time.fixedTime * moveSpeed
        ) * moveSpeed * moveDistance;
    }

    // 玩家踩到平台
    private void OnCollisionEnter2D(
        Collision2D collision)
    {
        PlayerController player =
            collision.gameObject
            .GetComponentInParent<PlayerController>();

        if (player == null)
        {
            return;
        }

        // 確認玩家從上方踩到平台
        bool landedOnTop = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y < -0.5f)
            {
                landedOnTop = true;
                break;
            }
        }

        if (!landedOnTop)
        {
            return;
        }

        switch (platformType)
        {
            case PlatformType.Bounce:

                player.Bounce(bounceForce);

                break;

            case PlatformType.Disappear:

                if (!isDisappearing)
                {
                    StartCoroutine(DisappearPlatform());
                }

                break;
        }
    }

    // 消失平台
    IEnumerator DisappearPlatform()
    {
        isDisappearing = true;

        float timer = 0f;

        // 消失前閃爍提醒
        while (timer < disappearDelay)
        {
            float alpha = Mathf.PingPong(
                timer * 5f, 0.7f
            ) + 0.3f;

            Color color = originalColor;
            color.a = originalColor.a * alpha;

            spriteRenderer.color = color;

            timer += Time.deltaTime;

            yield return null;
        }

        // 隱藏圖片及關閉碰撞
        spriteRenderer.enabled = false;
        boxCollider.enabled = false;

        // 等待平台恢復
        yield return new WaitForSeconds(respawnDelay);

        spriteRenderer.color = originalColor;
        spriteRenderer.enabled = true;
        boxCollider.enabled = true;

        isDisappearing = false;
    }
}