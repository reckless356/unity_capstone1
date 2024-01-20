using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BloodEffect : MonoBehaviour
{
    public Image bloodImage;

    public float maxAlpha = 0.5f;
    public float startRatio = 0.4f;
    float minusPow = 0.36f;

    private void Start()
    {
        minusPow = Mathf.Pow(1 - startRatio, 2);
    }

    bool isClean = true;
    public void SetBloodEffect(float hpRatio)
    {
        if (hpRatio > startRatio)
        {
            if (!isClean)
            {
                bloodImage.color = Color.clear;
                isClean = true;
            }
            return;
        }
        isClean = false;

        float minus = 1 - hpRatio; // 1 ~ 0.6

        float alpha = Mathf.Pow(minus, 2) - minusPow; // 0.64 ~ 0.0

        alpha *= maxAlpha / (1 - minusPow);

        // 사망시 1.2배 더 빨개지게
        if (hpRatio == 0) alpha *= 1.2f;

        Color color = Color.white;
        color.a = alpha;
        bloodImage.color = color;
    }
}
