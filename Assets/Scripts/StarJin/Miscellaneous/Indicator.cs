using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Indicator : MonoBehaviour
{
    GameManager GM;
    public GameObject indicator;
    public TextMeshPro distanceText;

    void Start()
    {
        GM = GameManager.instance;

        // Indicator를 몸에서 떼어내서 Flip 방지
        indicator.transform.SetParent(null);
    }

    const float offsetLR = 0.08f;
    const float offsetUD = 0.125f;
    void Update()
    {
        if (indicator)
        {
            Vector3 targetViewportPosition = GM.cam.WorldToViewportPoint(transform.position);
            if (targetViewportPosition.x > 0 && targetViewportPosition.x < 1 && targetViewportPosition.y > 0 && targetViewportPosition.y < 1)
            {
                indicator.SetActive(false);
            }
            else
            {
                indicator.SetActive(true);
                Vector3 screenEgde = GM.cam.ViewportToWorldPoint(new Vector3(Mathf.Clamp(targetViewportPosition.x, offsetLR, 1 - offsetLR), Mathf.Clamp(targetViewportPosition.y, offsetUD, 1 - offsetUD), targetViewportPosition.z));
                indicator.transform.position = new Vector2(screenEgde.x, screenEgde.y);

                float distance = Vector2.Distance(transform.position, GM.playerPos);
                distanceText.text = $"{(int)distance}m";

                // 10일때 원래 크기, 0일때 4/3 크기, 50일때 1/2 크기
                float distanceScale = 40f / (distance + 30f);
                Vector3 scale = Vector3.one * GM.camMultiplier * distanceScale;
                if (indicator.transform.localScale != scale)
                    indicator.transform.localScale = scale;
            }
        }
    }
}
