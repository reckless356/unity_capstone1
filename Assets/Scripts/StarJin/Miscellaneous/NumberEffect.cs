using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Dynamic;

public class NumberEffect : MonoBehaviour
{
    [SerializeField]
    TextMeshPro tmp;
    [SerializeField]
    Animator anim;
    [SerializeField]
    TMP_FontAsset numberFont, stringFont;

    int defaultSize = 30;

    public void Initiate(float number, Color color, float size = 1)
    {
        Initiate(number.ToString(), color, size);
    }

    public void Initiate(int number, Color color, float size = 1)
    {
        Initiate(number.ToString(), color, size);
    }

    const float victoryAttackSize = 1.2f;
    public void Initiate(string str, Color color, float size = 1, bool isNumber = true)
    {
        tmp.text = str;
        tmp.color = color;
        if (color == GameManager.instance.victoryAttackColor) size *= victoryAttackSize;

        tmp.fontSize = defaultSize * size;
        if (!isNumber)
            tmp.font = stringFont;
        else if (tmp.font != numberFont)
            tmp.font = numberFont;
    }

    void EndAnimation()
    {
        if (isCustom)
        {
            isCustom = false;
            anim.SetFloat("SpeedM", 1);
        }
        gameObject.SetActive(false);
    }

    public void RestartAnim()
    {
        anim.Play("TextEffect", -1, 0);
    }

    bool isCustom = false;
    public void StartCustomAnim(float speed)
    {
        anim.SetFloat("SpeedM", speed);
        anim.Play("TextEffect", -1, 0);

        isCustom = true;
    }

    [ContextMenu("Sorting")]
    void SetSortingLayer()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();
        mesh.sortingLayerName = "Text";
        mesh.sortingOrder = 0;
    }
}
