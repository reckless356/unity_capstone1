using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberEffectSizing : MonoBehaviour
{
    public int bestDamage = 0;
    public float minSize = 0.6f;

    public float GetDamageSize(int damage, bool checkMax = true)
    {
        // 0 나누기 방지
        if (damage == 0) return minSize * GameManager.instance.camMultiplier;

        if (damage > bestDamage)
        {
            if (checkMax)
                bestDamage = damage;
            else damage = bestDamage - 1;
        }

        float size = Mathf.Lerp(minSize, 1f, Mathf.Sqrt((float)damage) / Mathf.Sqrt((float)bestDamage));
        if (size == 1) size = 1.1f;

        // 카메라 크기에 비례해서 사이즈 증가
        size *= GameManager.instance.camMultiplier;

        return size;
    }
}
