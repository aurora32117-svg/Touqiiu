using UnityEngine;

public class MoveBlock : MonoBehaviour
{
    [Header("左右移动参数（只改X！Y、Z和物体保持一致）")]
    public float startX;  // 左起点X
    public float endX;    // 右终点X
    [Header("移动速度")]
    public float moveSpeed = 2f;
    private bool hasDamaged = false;

    private Vector3 startPos;
    private Vector3 endPos;
    private Vector3 targetPos;

    void Start()
    {
        // 根据你填的startX endX，自动构造完整位置（Y,Z使用挡板自身的Y,Z，保证只左右移动）
        startPos = new Vector3(startX, transform.position.y, transform.position.z);
        endPos = new Vector3(endX, transform.position.y, transform.position.z);
        targetPos = endPos;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            targetPos = targetPos == endPos ? startPos : endPos;
        }

        // R键复位挡板回到自己左起点
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = startPos;
            targetPos = endPos;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage(1);
        }
    }

}
