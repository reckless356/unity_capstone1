using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MaterialManager : MonoBehaviour
{
    public MaterialPropertyBlock[,] MPBs = new MaterialPropertyBlock[21, 3];
    public bool[,] MPBSetting = new bool[21, 3];

    [ColorUsage(true, true)]
    public Color[] starColor = new Color[3];

    private void Start()
    {
        for (int i = 0; i < 21; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                MPBs[i, j] = new MaterialPropertyBlock();
            }
        }
    }
}
