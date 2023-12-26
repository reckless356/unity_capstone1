using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RelicEffectButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public RelicEffect relicEffect;

    public void OnPointerEnter(PointerEventData eventData)
    {
        relicEffect.DisplayRelicInfo();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        relicEffect.HideRelicInfo();
    }
}
