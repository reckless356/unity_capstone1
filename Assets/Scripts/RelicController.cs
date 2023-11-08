using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class RelicController : MonoBehaviour
{
    private VisualElement[] relicElement = new VisualElement[10];
    private VisualElement[] relicDetail = new VisualElement[10];
    private Label[] labelDetail = new Label[10];

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        for (int i = 0; i < 10; i++)
        {
            relicElement[i] = root.Q<VisualElement>("relic" + i);
            relicDetail[i] = root.Q<VisualElement>("relicDetail" + i);
            labelDetail[i] = root.Q<Label>("labelDetail" + i);

            // Set up the initial state of the detail elements.
            relicDetail[i].style.display = DisplayStyle.None;

            // Register callback for mouse enter and leave events.
            int index = i; // Copy to local variable to avoid closure issue.
            relicElement[i].RegisterCallback<PointerEnterEvent>(ev => OnPointerOver(index));
            relicElement[i].RegisterCallback<PointerLeaveEvent>(ev => OnPointerOut(index));
        }
    }

    private void OnPointerOver(int id)
    {
        // Display the detail view when mouse pointer is over the element.
        relicDetail[id].BringToFront();
        relicDetail[id].style.display = DisplayStyle.Flex;
        labelDetail[id].text = $"Detail for relic {id}";
        // You can add more detail view customization here.
        Debug.Log($"Mouse over relic {id}");
    }

    private void OnPointerOut(int id)
    {
        // Hide the detail view when mouse pointer leaves the element.
        relicDetail[id].style.display = DisplayStyle.None;
        Debug.Log($"Mouse out of relic {id}");
    }
}