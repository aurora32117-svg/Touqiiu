
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("左右移动")]
    public float moveSpeed = 10f;

    [Header("发射力度")]
    public float thrustForce = 250f;

    [Header("发射位置")]
    public Transform firePoint;

    private Rigidbody rb;

    // 初始位置和旋转
    private Vector3 spawnPos;
    private Quaternion spawnRot;

    // 固定发射方向
    private Vector3 launchDirection;

    // 是否已经发射
    private bool isLaunched = false;
    public int currentHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 保存初始位置
        spawnPos = transform.position;
        spawnRot = transform.rotation;

        // 保存FirePoint最开始的方向
        launchDirection = firePoint.forward;
    }

    void FixedUpdate()
    {
        // 没有发射时，允许左右移动
        if (!isLaunched)
        {
            float h = Input.GetAxisRaw("Horizontal");

            // 只控制X方向
            rb.velocity = new Vector3(
                h * moveSpeed,
                rb.velocity.y,
                rb.velocity.z
            );
        }
    }

    void Update()
    {
        // =========================
        // Space：发射
        // =========================
        if (Input.GetKeyDown(KeyCode.Space) && !isLaunched)
        {
            Launch();
        }

        // =========================
        // R：复位
        // =========================
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetPlayer();
        }
    }

    void Launch()
    {
        // 先清除左右移动产生的速度
        rb.velocity = Vector3.zero;

        // 清除旋转速度
        rb.angularVelocity = Vector3.zero;

        // 锁定左右移动
        isLaunched = true;

        // 使用游戏开始时记录的固定方向发射
        rb.AddForce(
            launchDirection * thrustForce,
            ForceMode.Impulse
        );

        Debug.Log("玩家发射");
    }

    void ResetPlayer()
    {
        // 回到初始位置
        transform.position = spawnPos;
        transform.rotation = spawnRot;

        // 清除速度
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // 解除发射锁定
        isLaunched = false;

        // 恢复初始发射方向
        launchDirection = firePoint.forward;
        // 重置障碍物碰撞记录
        BallHitObstacle ballHitObstacle = GetComponent<BallHitObstacle>();
        if (ballHitObstacle != null)
        {
            ballHitObstacle.ResetShot();
        }

        Debug.Log("小球已复位，新一轮射击开始！");
    }


    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        Debug.Log("受到伤害！当前生命：" + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("玩家死亡！");
        }
    }
}

