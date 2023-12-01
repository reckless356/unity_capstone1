using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NumberEffect : MonoBehaviour
{
    [SerializeField]
    TextMeshPro tmp;
    [SerializeField]
    Animator anim;

    int defaultSize = 30;

    public void Initiate(float number, Color color, float size = 1)
    {
        Initiate(number.ToString(), color, size);
    }

    public void Initiate(int number, Color color, float size = 1)
    {
        Initiate(number.ToString(), color, size);
    }

    public void Initiate(string str, Color color, float size = 1)
    {
        tmp.text = str;
        tmp.color = color;
        tmp.fontSize = defaultSize * size;
    }

    void EndAnimation()
    {
        gameObject.SetActive(false);
    }

    public void RestartAnim()
    {
        anim.Play("TextEffect", -1, 0);
    }

    [ContextMenu("Sorting")]
    void SetSortingLayer()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();
        mesh.sortingLayerName = "Text";
        mesh.sortingOrder = 0;
    }
}
