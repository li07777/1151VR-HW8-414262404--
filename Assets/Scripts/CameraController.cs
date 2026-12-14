using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("玩家物件")]
    public Transform player;

    [Header("相機設定")]
    public float offsetY = 2f;
    public float minY = 0f;

    void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        // 相機跟隨玩家的 Y 座標
        float targetY = player.position.y + offsetY;

        // 避免相機低於初始位置
        targetY = Mathf.Max(targetY, minY);

        // 保持 X 和 Z 座標不變
        transform.position = new Vector3(
            transform.position.x,
            targetY,
            transform.position.z
        );
    }
}