using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFlash : MonoBehaviour
{
    [SerializeField] private Image flashImage;
    [SerializeField] private float flashDuration = 0.3f;

    private Coroutine coroutine;

    private void Awake()
    {
        Color color = flashImage.color;
        color.a = 0f;
        flashImage.color = color;
    }

    public void PlayFlash()
    {
        if(coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        coroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        Color color = flashImage.color;
        color.a = 1f;
        flashImage.color = color;

        float elapsedTime = 0f;

        while (elapsedTime < flashDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            color.a = 1f - Mathf.Clamp01(elapsedTime / flashDuration);
            flashImage.color = color;

            yield return null;
        }

        color.a = 0f;
        flashImage.color = color;
    }
}
