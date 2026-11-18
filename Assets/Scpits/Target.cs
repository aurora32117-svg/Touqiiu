
using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("靶心位置")]
    public Transform hitCenter;

    [Header("靶区半径")]
    public float yellowRadius = 0.145f;
    public float redRadius = 0.275f;
    public float blueRadius = 0.390f;
    public float outerRadius = 0.500f;

    [Header("各区域分数")]
    public int yellowScore = 5;
    public int redScore = 3;
    public int blueScore = 2;
    public int blackScore = 1;

    [Header("各区域是否已经计分")]
    private bool yellowScored = false;
    private bool redScored = false;
    private bool blueScored = false;
    private bool blackScored = false;

    [Header("命中评价")]
    public HitFeedback hitFeedback;
    private void OnCollisionEnter(Collision collision)
    {
        // 判断是否撞到玩家/球
        if (!collision.gameObject.CompareTag("Player"))
            return;
        // 检查小球是否碰撞过障碍物
        BallHitObstacle ball = collision.gameObject.GetComponent<BallHitObstacle>();

        if (ball != null && ball.hasHitObstacle)
        {

            Debug.Log("小球碰撞过障碍物，本次命中不计分！");
            return;
        }

        // 获取碰撞点
        Vector3 hitPoint = collision.GetContact(0).point;

        // 获取靶心位置
        Transform center = hitCenter != null ? hitCenter : transform;

        // 将碰撞点转换为靶心局部坐标
        Vector3 localPoint = center.InverseTransformPoint(hitPoint);

        // 计算距离靶心的平面距离
        float distance = new Vector2(
            localPoint.x,
            localPoint.y
        ).magnitude;

        // 黄色区域
        if (distance <= yellowRadius)
        {
            if (yellowScored)
            {
                ShowRepeatHitFeedback("你已击中过黄色区域！");
                Debug.Log("黄色区域已经得分，不能重复计分！");
                return;
            }

            yellowScored = true;
            GameManager.Instance.AddScore(yellowScore);
            hitFeedback.ShowFeedback("优秀！", Color.yellow);
            Debug.Log("命中黄色靶心，获得 " + yellowScore + " 分！");
        }
        // 红色区域
        else if (distance <= redRadius)
        {
            if (redScored)
            {
                ShowRepeatHitFeedback("你已击中过红色区域！");
                Debug.Log("红色区域已经得分，不能重复计分！");
                return;
            }

            redScored = true;
            GameManager.Instance.AddScore(redScore);
            hitFeedback.ShowFeedback("良好！", Color.red);
           
            Debug.Log("命中红色区域，获得 " + redScore + " 分！");
        }
        // 蓝色区域
        else if (distance <= blueRadius)
        {
            if (blueScored)
            {
                ShowRepeatHitFeedback("你已击中过蓝色区域！");
                Debug.Log("蓝色区域已经得分，不能重复计分！");
                return;
            }

            blueScored = true;
            GameManager.Instance.AddScore(blueScore);
            hitFeedback.ShowFeedback("不错！", Color.cyan);
            Debug.Log("命中蓝色区域，获得 " + blueScore + " 分！");
        }
        // 黑色区域
        else if (distance <= outerRadius)
        {
            if (blackScored)
            {
                ShowRepeatHitFeedback("你已击中过黑色区域！");
                Debug.Log("黑色区域已经得分，不能重复计分！");
                return;
            }

            blackScored = true;
            GameManager.Instance.AddScore(blackScore);
            hitFeedback.ShowFeedback("加油！", Color.white);
            Debug.Log("命中黑色外围，获得 " + blackScore + " 分！");
        }
        else
        {
            ShowRepeatHitFeedback("未命中有效靶区！");
            hitFeedback.ShowFeedback("未命中有效靶区！", Color.black);
            Debug.Log("未命中有效靶区！");
        }
    }

    private void ShowRepeatHitFeedback(string message)
    {
        if (hitFeedback != null)
        {
            hitFeedback.ShowFeedback(message, new Color(1f, 0.65f, 0f));
        }
        else
        {
            Debug.LogWarning("HitFeedback 尚未关联！");
        }
    }
    // 重置靶心，供新一轮游戏使用
    public void ResetTarget()
    {
        yellowScored = false;
        redScored = false;
        blueScored = false;
        blackScored = false;

        Debug.Log("靶心各区域计分状态已重置！");
    }
}
