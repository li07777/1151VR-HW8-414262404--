using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5f;

    [Header("跳躍設定")]
    public float jumpForce = 12f;

    [Header("掉落設定")]
    public float fallLimit = -7f;

    [Header("過關設定")]
    public string clearSceneName = "ClearScene";
    public float clearDelay = 2f;

    [Header("過關慶祝圖片")]
    public Sprite clearSprite;

    [Header("過關粒子特效")]
    public GameObject clearEffect;

    [Header("過關音效")]
    public AudioClip clearSound;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 startPosition;

    private float moveInput;
    private float platformVelocity;

    private bool jumpRequested;
    private bool isGrounded;
    private bool isGameClear = false;

    private float bounceLockUntil;

    private ContactPoint2D[] contacts =
        new ContactPoint2D[16];

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosition = rb.position;

        Time.timeScale = 1f;
    }

    void Update()
    {
        // 過關後停止操作
        if (isGameClear)
        {
            return;
        }

        moveInput = 0f;

#if ENABLE_INPUT_SYSTEM

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed)
            {
                moveInput -= 1f;
            }

            if (keyboard.rightArrowKey.isPressed)
            {
                moveInput += 1f;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                jumpRequested = true;
            }

            if (keyboard.rKey.wasPressedThisFrame)
            {
                ResetPlayer();
                return;
            }
        }

#else

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            moveInput -= 1f;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            moveInput += 1f;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetPlayer();
            return;
        }

#endif

        // 角色左右翻轉
        if (moveInput > 0)
        {
            transform.localScale =
                new Vector3(1, 1, 1);
        }
        else if (moveInput < 0)
        {
            transform.localScale =
                new Vector3(-1, 1, 1);
        }

        // 掉落後重生
        if (rb.position.y < fallLimit)
        {
            ResetPlayer();
        }
    }

    void FixedUpdate()
    {
        if (isGameClear)
        {
            return;
        }

        CheckGrounded();

        // 左右移動及跟隨移動平台
        float horizontalVelocity =
            moveInput * moveSpeed + platformVelocity;

        rb.linearVelocity = new Vector2(
            horizontalVelocity,
            rb.linearVelocity.y
        );

        // 一般跳躍
        if (jumpRequested &&
            isGrounded &&
            rb.linearVelocity.y <= 0.1f &&
            Time.time >= bounceLockUntil)
        {
            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            isGrounded = false;
            platformVelocity = 0f;
        }

        jumpRequested = false;

        UpdateAnimation();
    }

    // 判斷是否站在平台上
    void CheckGrounded()
    {
        isGrounded = false;
        platformVelocity = 0f;

        if (Time.time < bounceLockUntil)
        {
            return;
        }

        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.65f)
            {
                isGrounded = true;

                WichuPlatform platform =
                    contacts[i].collider
                    .GetComponentInParent<WichuPlatform>();

                if (platform != null)
                {
                    platformVelocity =
                        platform.GetMoveVelocity();

                    break;
                }
            }
        }
    }

    // 彩虹 WICHU 超級彈跳
    public void Bounce(float force)
    {
        if (isGameClear ||
            Time.time < bounceLockUntil)
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            0f
        );

        rb.AddForce(
            Vector2.up * force,
            ForceMode2D.Impulse
        );

        isGrounded = false;
        jumpRequested = false;
        platformVelocity = 0f;

        bounceLockUntil = Time.time + 0.15f;

        animator.SetBool("isJumping", true);
    }

    // 動畫控制
    void UpdateAnimation()
    {
        animator.SetBool(
            "isWalking",
            Mathf.Abs(moveInput) > 0.01f
        );

        animator.SetBool(
            "isJumping",
            !isGrounded
        );
    }

    // 碰到終點旗子
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameClear)
        {
            return;
        }

        if (other.CompareTag("Finish"))
        {
            if (!Application.CanStreamedLevelBeLoaded(
                clearSceneName))
            {
                Debug.LogError(
                    "找不到 ClearScene，請檢查 Scene List！"
                );

                return;
            }

            StartCoroutine(GameClear());
        }
    }

    // 過關慶祝
    IEnumerator GameClear()
    {
        isGameClear = true;

        // 停止玩家移動
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.constraints =
            RigidbodyConstraints2D.FreezeAll;

        // 恢復正面方向
        transform.localScale =
            new Vector3(1, 1, 1);

        // 顯示慶祝圖片
        if (clearSprite != null)
        {
            // 關閉 Animator，避免覆蓋圖片
            animator.enabled = false;

            spriteRenderer.sprite = clearSprite;
        }
        else
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isJumping", false);

            Debug.LogWarning("尚未設定 Clear Sprite！");
        }

        // 播放過關粒子特效
        if (clearEffect != null)
        {
            Instantiate(
                clearEffect,
                transform.position,
                Quaternion.identity
            );
        }

        // 播放過關音效
        if (clearSound != null)
        {
            AudioSource audioSource =
                GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource =
                    gameObject.AddComponent<AudioSource>();
            }

            audioSource.spatialBlend = 0f;

            audioSource.PlayOneShot(clearSound);
        }

        Debug.Log("WISH COMPLETE!");

        // 等待指定秒數
        yield return new WaitForSecondsRealtime(
            clearDelay
        );

        // 切換過關場景
        SceneManager.LoadScene(clearSceneName);
    }

    // 玩家重生
    void ResetPlayer()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.position = startPosition;

        transform.localScale =
            new Vector3(1, 1, 1);

        moveInput = 0f;
        platformVelocity = 0f;

        jumpRequested = false;
        isGrounded = false;

        bounceLockUntil = Time.time + 0.05f;

        animator.SetBool("isWalking", false);
        animator.SetBool("isJumping", false);
    }
}