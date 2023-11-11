using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NumberEffect : MonoBehaviour
{
    [SerializeField]
    TextMeshPro tmp;

    public void Initiate(float number, Color color)
    {
        Initiate(number.ToString(), color);
    }

    public void Initiate(int number, Color color)
    {
        Initiate(number.ToString(), color);
    }

    public void Initiate(string str, Color color)
    {
        tmp.text = str;
        tmp.color = color;
    }

    void EndAnimation()
    {
        gameObject.SetActive(false);
    }

    [ContextMenu("Sorting")]
    void SetSortingLayer()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();
        mesh.sortingLayerName = "Text";
        mesh.sortingOrder = 0;
    }
}
