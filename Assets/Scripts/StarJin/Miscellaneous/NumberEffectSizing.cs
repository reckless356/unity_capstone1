using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberEffectSizing : MonoBehaviour
{
    public int bestDamage = 0;
    public float minSize = 0.4f;

    public float GetDamageSize(int damage)
    {
        // 0 나누기 방지
        if (damage == 0) return minSize;
        // 제거 데미지 10000
        if (damage == 10000) return minSize;

        if (damage > bestDamage)
        {
            bestDamage = damage;
        }

        float size = Mathf.Lerp(minSize, 1f, Mathf.Sqrt((float)damage) / Mathf.Sqrt((float)bestDamage));
        if (size == 1) size = 1.1f;

        return size;
    }
}
