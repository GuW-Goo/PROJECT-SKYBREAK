using TMPro;
using UnityEngine;
using System.Collections;
public class Warning_Text_Corutine : MonoBehaviour
{
    private TextMeshProUGUI warningText;
    float fadeSpeed = 3f;

    void OnEnable()
    {
        warningText = GetComponent<TextMeshProUGUI>();
        StartCoroutine(FadeRoutine());
    }
    private void OnDisable()
    {
        StopCoroutine(FadeRoutine());
    }
    private IEnumerator FadeRoutine()
    {
        while (true)
        {
            // Alpha 감소 (1 → 0)
            while (warningText.alpha > 0f)
            {
                warningText.alpha -= Time.deltaTime * fadeSpeed;
                yield return null;
            }

            warningText.alpha = 0f;

            // Alpha 증가 (0 → 1)
            while (warningText.alpha < 1f)
            {
                warningText.alpha += Time.deltaTime * fadeSpeed;
                yield return null;
            }

            warningText.alpha = 1f;
        }
    }
}
