
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 单例
    public static GameManager Instance;

    [Header("游戏数据")]
    public int score = 0;
    public int maxHealth = 6;
    public int currentHealth;

    [Header("通关设置")]
    public int targetScore = 25;

    [Header("倒计时设置")]
    public float gameDuration = 90f;
    public float remainingTime;

    [Header("游戏状态")]
    public bool isGameOver = false;
    public bool isVictory = false;

    [Header("UI管理")]
    public UIManager uiManager;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 初始化游戏数据
        currentHealth = maxHealth;
        remainingTime = gameDuration;

        // 获取 UIManager
        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        Debug.Log("游戏开始，倒计时：" + gameDuration + "秒");
    }

    private void Update()
    {
        // 游戏结束或胜利后不再计时
        if (isGameOver || isVictory)
            return;

        // 倒计时
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            remainingTime = Mathf.Max(0, remainingTime);
        }

        // 时间归零，游戏失败
        if (remainingTime <= 0)
        {
            Debug.Log("时间到！挑战失败！");
            GameOver();
        }
    }

    // 增加分数
    public void AddScore(int amount)
    {
        if (isGameOver || isVictory)
            return;

        score += amount;

        Debug.Log("当前分数：" + score);

        if (score >= targetScore)
        {
            Victory();
        }
    }

    // 扣除生命
    public void TakeDamage(int amount)
    {
        if (isGameOver || isVictory)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("受到伤害！剩余生命：" + currentHealth);

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    // 游戏失败
    public void GameOver()
    {
        if (isGameOver || isVictory)
            return;

        isGameOver = true;

        Debug.Log("Game Over！");

        Time.timeScale = 0f;

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }

    // 游戏胜利
    public void Victory()
    {
        if (isVictory || isGameOver)
            return;

        isVictory = true;

        Debug.Log("恭喜通关！");

        Time.timeScale = 0f;

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        if (uiManager != null)
        {
            uiManager.ShowVictory();
        }
    }

    // 重新开始
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
