
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("分数 UI")]
    public Text scoreText;

    [Header("时间 UI")]
    public Text timeText;

    [Header("生命值 UI")]
    public Text healthText;
    public Image healthFill;
    public Image[] hearts;

    [Header("游戏面板")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        // =========================
        // 更新分数
        // =========================
        if (scoreText != null)
        {
            scoreText.text =
                GameManager.Instance.score.ToString("D2")
                + " / "
                + GameManager.Instance.targetScore.ToString("D2");
        }

        // =========================
        // 更新生命值
        // =========================
        int currentHealth = GameManager.Instance.currentHealth;
        int maxHealth = GameManager.Instance.maxHealth;

        if (healthText != null)
            healthText.text = currentHealth.ToString();

        // 更新生命进度条
        if (healthFill != null)
        {
            healthFill.fillAmount = maxHealth > 0
                ? Mathf.Clamp01((float)currentHealth / maxHealth)
                : 0;
        }

        // 更新爱心颜色
        if (hearts != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] == null)
                    continue;

                if (i < currentHealth)
                {
                    hearts[i].color =
                        new Color32(255, 69, 69, 255);
                }
                else
                {
                    hearts[i].color =
                        new Color32(75, 85, 105, 255);
                }
            }
        }

        // =========================
        // 更新倒计时显示
        // =========================
        if (timeText != null)
        {
            float time = GameManager.Instance.remainingTime;

            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);

            timeText.text =
                minutes.ToString("D2")
                + ":"
                + seconds.ToString("D2");
        }
    }

    // 显示游戏失败面板
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    // 显示游戏胜利面板
    public void ShowVictory()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }
}
