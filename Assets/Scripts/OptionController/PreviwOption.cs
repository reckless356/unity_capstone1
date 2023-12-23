using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Dynamic;
using UnityEngine.UI;

public class PreviwOption : MonoBehaviour
{
    public Slider scaleSliderShop, scaleSliderList;
    public Slider alphaSliderShop, alphaSliderList;
    public Transform shopTransform;
    public Transform listTransform;
    public Transform[] listTranform2;
    public CanvasGroup shopCanvas, listCanvas;

    // Update is called once per frame
    void Update()
    {
        shopTransform.localScale = new Vector3(scaleSliderShop.value, scaleSliderShop.value, 1);

        listTransform.localScale = new Vector3(scaleSliderList.value, 1, 1);
        foreach (var tf in listTranform2)
            tf.localScale = new Vector3(1, scaleSliderList.value, 1);

        shopCanvas.alpha = alphaSliderShop.value;

        listCanvas.alpha = alphaSliderList.value;
    }
}
