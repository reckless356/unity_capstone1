using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class RelicController : MonoBehaviour
{
    private VisualElement[] relicElement = new VisualElement[10];
    private VisualElement[] eventElement = new VisualElement[20];
    private VisualElement[] relicDetail = new VisualElement[10];
    private VisualElement[] eventDetail = new VisualElement[20];
    private Label[] labelDetail = new Label[10];
    private Label[] labelEventDetail = new Label[20];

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

        for (int i = 0; i < 20; i++)
        {
            eventElement[i] = root.Q<VisualElement>("event" + i);
            eventDetail[i] = root.Q<VisualElement>("eventDetail" + i);
            labelEventDetail[i] = root.Q<Label>("labelEventDetail" + i);

            // Set up the initial state of the detail elements.
            eventDetail[i].style.display = DisplayStyle.None;

            // Register callback for mouse enter and leave events.
            int index = i; // Copy to local variable to avoid closure issue.
            eventElement[i].RegisterCallback<PointerEnterEvent>(ev => OnPointerOverEvent(index));
            eventElement[i].RegisterCallback<PointerLeaveEvent>(ev => OnPointerOutEvent(index));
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

    private void OnPointerOverEvent(int id)
    {
        // Display the detail view when mouse pointer is over the element.
        eventDetail[id].BringToFront();
        eventDetail[id].style.display = DisplayStyle.Flex;
        labelEventDetail[id].text = $"Detail for event {id}";
        // You can add more detail view customization here.
        Debug.Log($"Mouse over event {id}");
    }

    private void OnPointerOutEvent(int id)
    {
        // Hide the detail view when mouse pointer leaves the element.
        eventDetail[id].style.display = DisplayStyle.None;
        Debug.Log($"Mouse out of event {id}");
    }
}