using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;

[CustomEditor(typeof(ContextTester))]
public class RelicButton : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        ContextTester contextTester = (ContextTester)target;

        int buttonsPerRow = 5;
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 10; // Set the desired font size here
        GUILayout.BeginHorizontal();
        
        for (int i = 3; i < Data.relicIndexCount; i++)
        {

            // Start a new row after every 'buttonsPerRow' buttons
            if (i % buttonsPerRow == 0)
            {
                if (i != 0) // Avoid calling EndHorizontal at the very beginning
                {
                    GUILayout.EndHorizontal();
                }
                GUILayout.BeginHorizontal();
            }

            char[] c = Enum.GetName(typeof(Data.RelicIndex), i).ToCharArray();
            c[0] = char.ToUpper(c[0]);
            string name = new string(c);

            if (GUILayout.Button(name, buttonStyle, GUILayout.Width(100)))
            {
                contextTester.relicIndex = (Data.RelicIndex)i;
                contextTester.GetRelic();
            }
        }

        // Close the last row if it was opened
        if (Data.summonIndexCount % buttonsPerRow != 0)
        {
            GUILayout.EndHorizontal();
        }
    }
}

