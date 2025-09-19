using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;       // プレイヤー
    public float minX = -5f;       // カメラ左端
    public float maxX = 95f;       // カメラ右端
    public float xOffset = 2f;     // プレイヤーのやや左に表示する分

    private float cameraY;
    private float cameraZ;

    void Start()
    {
        cameraY = transform.position.y;
        cameraZ = transform.position.z;

        if (player != null)
        {
            float startX = Mathf.Clamp(player.position.x + xOffset, minX, maxX);
            transform.position = new Vector3(startX, cameraY, cameraZ);
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        float targetX = Mathf.Clamp(player.position.x + xOffset, minX, maxX);
        transform.position = new Vector3(targetX, cameraY, cameraZ);
    }
}
