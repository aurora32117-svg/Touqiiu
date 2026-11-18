
using UnityEngine;

public class BallHitObstacle : MonoBehaviour
{
    // 是否碰撞过障碍物
    public bool hasHitObstacle = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            hasHitObstacle = true;

            Debug.Log("小球碰到障碍物，本次射击失去计分资格！");
        }
    }
    public void ResetShot()
    {
        hasHitObstacle = false;

        Debug.Log("新一轮射击开始，障碍物碰撞状态已重置！");
    }
}
