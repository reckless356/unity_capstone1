using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MaterialManager : MonoBehaviour
{
    const int stars = 3;
    const int specials = 4;

    public MaterialPropertyBlock[,] summonMPBs = new MaterialPropertyBlock[Data.summonIndexCount, stars];
    public MaterialPropertyBlock[,] enemyMPBs = new MaterialPropertyBlock[Data.normalEnemyCount, specials];
    public bool[,] summonMPBset = new bool[Data.summonIndexCount, stars];
    public bool[,] enemyMPBset = new bool[Data.normalEnemyCount, specials];

    [ColorUsage(true, true)]
    public Color[] starColor = new Color[stars];

    [ColorUsage(true, true)]
    public Color[] specialColor = new Color[specials];

    [ColorUsage(true, true)]
    public Color[] godColor = new Color[1];

    private void Start()
    {
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            for (int j = 0; j < stars; j++)
            {
                summonMPBs[i, j] = new MaterialPropertyBlock();
            }
        }

        for (int i = 0; i < Data.normalEnemyCount; i++)
        {
            for (int j = 0; j < specials; j++)
            {
                enemyMPBs[i, j] = new MaterialPropertyBlock();
            }
        }
    }

    public void ChangeToGod(Data.SummonIndex summonIndex, int _star)
    {
        var MPBmanager = GameManager.instance.materialManager;
        var MPB = MPBmanager.summonMPBs[(int)summonIndex, _star];

        MPB.SetColor("_Color", MPBmanager.godColor[0]);
    }

    public void RevertFromGod(Data.SummonIndex summonIndex, int _star)
    {
        var MPBmanager = GameManager.instance.materialManager;
        var MPB = MPBmanager.summonMPBs[(int)summonIndex, _star];

        MPB.SetColor("_Color", MPBmanager.starColor[_star]);
    }
}
