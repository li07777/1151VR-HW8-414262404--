using UnityEngine;
using TMPro;

public class MemberManager : MonoBehaviour
{
    public static MemberManager Instance;

    [Header("收集設定")]
    public int totalMembers = 6;

    [Header("收集數量文字")]
    public TMP_Text memberText;

    private int collectedMembers = 0;

    // 保留過關時的收集數量
    public static int finalCount = 0;

    void Awake()
    {
        Instance = this;

        collectedMembers = 0;
        finalCount = 0;
    }

    void Start()
    {
        UpdateUI();
    }

    // 收集成員
    public void CollectMember()
    {
        if (collectedMembers >= totalMembers)
        {
            return;
        }

        collectedMembers++;

        finalCount = collectedMembers;

        UpdateUI();

        Debug.Log(
            "收集成員：" +
            collectedMembers + " / " +
            totalMembers
        );

        if (collectedMembers == totalMembers)
        {
            Debug.Log("全部成員收集完成！");
        }
    }

    // 更新畫面文字
    void UpdateUI()
    {
        if (memberText != null)
        {
            memberText.text =
                "WISH " +
                collectedMembers +
                " / " +
                totalMembers;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}