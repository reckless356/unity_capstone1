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
        string statValue1, statValue2;

        // 미노타우르스는 소수점 허용
        if ((Data.SummonIndex)summonIndex == Data.SummonIndex.minotaur)
            statValue1 = ParamToFloatString(summonData.param[0], _starNum);
        // 아라크네는 곱연산 공식 필요
        else if ((Data.SummonIndex)summonIndex == Data.SummonIndex.arachne)
            statValue1 = ParamToDiscountString(summonData.param[0], _starNum);
        else
            statValue1 = ParamToString(summonData.param[0], _starNum);

        var bonusTemp = summonData.starBonus2.Replace("{n}", statValue1);
        if (summonData.param.Count == 2)
        {
            if ((Data.SummonIndex)summonIndex == Data.SummonIndex.arachne)
                statValue2 = ParamToFloatString(summonData.param[1], _starNum);
            else
                statValue2 = ParamToString(summonData.param[1], _starNum);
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

    string ParamToFloatString(float value, int _starNum)
    {
        int intValue = Mathf.RoundToInt(value * 100); // 0.6이 60으로
        intValue *= _starNum; // 60 5마리가 300으로
        intValue += 100; // 300% 증가했으니 400%로
        float floatValue = intValue / 100f; // 400%는 4배

        string statValue = "<color=yellow>" + floatValue.ToString("F1") + "</color>";
        return statValue;
    }

    string ParamToString(float value, int _starNum)
    {
        float intValue = value < 1 ? value * 100 : value;
        intValue *= _starNum;
        intValue = Mathf.RoundToInt(intValue);
        string statValue = "<color=yellow>" + intValue.ToString() + "</color>";
        return statValue;
    }

    string ParamToDiscountString(float value, int _starNum)
    {
        float minusValue = 1 - value; // 1 - 0.08 = 0.92
        minusValue = Mathf.Pow(minusValue, _starNum); // 0.92의 제곱 -> ex 0.8464
        minusValue = 1 - minusValue; // ex 0.1546
        minusValue *= 100; // ex 15.46
        string statValue = "<color=yellow>" + minusValue.ToString("0.#") + "</color>";
        return statValue;
    }
}
