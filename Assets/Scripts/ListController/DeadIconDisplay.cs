using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeadIconDisplay : MonoBehaviour
{
    const float startAlpha = 1;
    const float fadeTick = 0.04f;
    public const float displayDuration = 0.1f;
    public const float fadeDuration = 0.9f;
    public bool isDisplaying = false;
    public Image deadIcon;
    public IEnumerator DisplayDeadIcon(Transform listPos)
    {
        isDisplaying = true;

        Color fadeColor = Color.white;
        fadeColor.a = startAlpha;

        // 1초동안 보여줬다가 1초동안 사라지기
        deadIcon.color = fadeColor;
        transform.position = listPos.position;

        yield return new WaitForSecondsRealtime(displayDuration);
        for (float f = startAlpha; f > 0; f -= fadeTick)
        {
            transform.position = listPos.position;

            fadeColor.a = f;
            deadIcon.color = fadeColor;
            yield return new WaitForSecondsRealtime(fadeTick * fadeDuration);
        }
        fadeColor.a = 0;
        deadIcon.color = fadeColor;
        isDisplaying = false;
    }
}
