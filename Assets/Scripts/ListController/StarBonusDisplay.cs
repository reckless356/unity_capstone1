using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StarBonusDisplay : MonoBehaviour
{
    GameManager GM;
    public TextMeshProUGUI numText, bonusText;
    public CanvasGroup canvasGroup;

    void Start()
    {
        GM = GameManager.instance;
    }

    const float startAlpha = 1;
    const float fadeTick = 0.04f;
    const float displayDuration = 2;
    const float fadeDuration = 1;
    public bool isDisplaying = false;
    public IEnumerator DisplayStarBonus(Vector3 listPos, int summonIndex, int _starNum)
    {
        isDisplaying = true;
        var summonData = GM.data.summonDatas[summonIndex].star[0];
        string statValue1 = ParamToString(summonData.param[0], _starNum);
        var bonusTemp = summonData.starBonus2.Replace("{n}", statValue1);
        if (summonData.param.Count == 2)
        {
            string statValue2 = ParamToString(summonData.param[1], _starNum);
            bonusTemp = bonusTemp.Replace("{m}", statValue2);
        }
        bonusText.text = bonusTemp;

        transform.position = listPos;
        numText.text = "보유  <color=yellow>" + _starNum.ToString() + "</color> 마리!";

        // 1초동안 보여줬다가 1초동안 사라지기
        canvasGroup.alpha = startAlpha;
        yield return new WaitForSecondsRealtime(displayDuration);
        for (float f = startAlpha; f > 0; f -= fadeTick)
        {
            canvasGroup.alpha = f;
            yield return new WaitForSecondsRealtime(fadeTick * fadeDuration);
        }
        canvasGroup.alpha = 0;
        isDisplaying = false;
    }

    string ParamToString(float value, int _starNum)
    {
        float intValue = value < 1 ? value * 100 : value;
        intValue *= _starNum;
        Mathf.RoundToInt(intValue);
        string statValue = "<color=yellow>" + intValue.ToString() + "</color>";
        return statValue;
    }
}
