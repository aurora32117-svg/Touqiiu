
using UnityEngine;

public class MoveTarget : MonoBehaviour
{
    [Header("左右移动参数")]
    public float startX;
    public float endX;

    [Header("移动速度")]
    public float moveSpeed = 2f;

    private Vector3 startPos;
    private Vector3 endPos;
    private Vector3 targetPos;

    void Start()
    {
        // 记录起点和终点
        startPos = new Vector3(
            startX,
            transform.position.y,
            transform.position.z
        );

        endPos = new Vector3(
            endX,
            transform.position.y,
            transform.position.z
        );

        // 初始移动方向
        targetPos = endPos;
    }

    void Update()
    {
        // 控制靶子左右移动
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        // 到达终点后切换方向
        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            targetPos = targetPos == endPos
                ? startPos
                : endPos;
        }

        // 按 R 键重置靶子位置
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = startPos;
            targetPos = endPos;
        }
    }
}
