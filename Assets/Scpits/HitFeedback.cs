
using System.Collections;
using UnityEngine.UI;
using UnityEngine;

public class HitFeedback : MonoBehaviour
{
    public Text feedbackText;

    public float showDuration = 1f;
    public float fadeDuration = 0.5f;

    private Coroutine currentCoroutine;

    public void ShowFeedback(string message, Color color)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        currentCoroutine = StartCoroutine(
            ShowRoutine(message, color)
        );
    }

    private IEnumerator ShowRoutine(string message, Color color)
    {
        feedbackText.gameObject.SetActive(true);

        feedbackText.text = message;
        feedbackText.color = color;

        // 完全显示
        Color currentColor = color;
        currentColor.a = 1f;
        feedbackText.color = currentColor;

        yield return new WaitForSeconds(showDuration);

        // 逐渐淡出
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                1f, 0f, timer / fadeDuration
            );

            currentColor.a = alpha;
            feedbackText.color = currentColor;

            yield return null;
        }

        feedbackText.gameObject.SetActive(false);
        currentCoroutine = null;
    }
}
