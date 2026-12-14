using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class MemberCollectible : MonoBehaviour
{
    [Header("上下漂浮設定")]
    public float floatHeight = 0.15f;
    public float floatSpeed = 2f;

    [Header("收集音效")]
    public AudioClip collectSound;

    [Header("收集粒子特效")]
    public GameObject collectEffect;

    private Vector3 startPosition;

    private bool collected = false;

    private float randomOffset;

    void Start()
    {
        startPosition = transform.localPosition;

        // 讓每位成員漂浮時間不同
        randomOffset = Random.Range(
            0f,
            Mathf.PI * 2f
        );
    }

    void Update()
    {
        if (collected)
        {
            return;
        }

        // 上下漂浮
        float newY = Mathf.Sin(
            Time.time * floatSpeed + randomOffset
        ) * floatHeight;

        transform.localPosition =
            startPosition + Vector3.up * newY;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 防止重複收集
        if (collected)
        {
            return;
        }

        // 確認碰到的是玩家
        if (other.GetComponentInParent<PlayerController>()
            != null)
        {
            Collect();
        }
    }

    void Collect()
    {
        if (MemberManager.Instance == null)
        {
            Debug.LogError(
                "找不到 MemberManager，請確認 Members 物件！"
            );

            return;
        }

        collected = true;

        // 增加收集數量
        MemberManager.Instance.CollectMember();

        // 播放收集音效
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(
                collectSound,
                transform.position
            );
        }

        // 產生粒子特效
        if (collectEffect != null)
        {
            GameObject effect = Instantiate(
                collectEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 2f);
        }

        Debug.Log(gameObject.name + " 收集成功！");

        // 隱藏成員及泡泡
        gameObject.SetActive(false);
    }
}