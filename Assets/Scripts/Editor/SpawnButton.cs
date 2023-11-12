using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;

[CustomEditor(typeof(PlayerSummon))]
public class SpawnButton : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        PlayerSummon playerSummon = (PlayerSummon)target;

        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            char[] c = Enum.GetName(typeof(Data.SummonIndex), i).ToCharArray();
            c[0] = char.ToUpper(c[0]);
            string name = new string(c);

            if (GUILayout.Button(name))
            {
                playerSummon.AddSummon((Data.SummonIndex)i, 0);
                playerSummon.spawnIndex = i;
            }

        }
    }
}
