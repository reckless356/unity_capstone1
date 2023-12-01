using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaterialTester : MonoBehaviour
{
    Image image;
    Material material;

    Vector2 fixedOffset;

    void Start()
    {
        image = GetComponent<Image>();
        material = image.material;

        int textureWidth = image.mainTexture.width;
        int textureHeight = image.mainTexture.width;
        float offsetX = (float)1000 / textureWidth;
        float offsetY = (float)1000 / textureHeight;

        fixedOffset = new Vector2(offsetX, offsetY);
    }

    [ContextMenu("test1")]
    void test1()
    {
        Material newMaterial = Instantiate(material);

        newMaterial.SetVector("_FixedOffset", fixedOffset);
        newMaterial.SetColor("_Color", Color.red);

        image.material = newMaterial;
    }

    [ContextMenu("test2")]
    void test2()
    {
        Material newMaterial = Instantiate(material);

        newMaterial.SetVector("_FixedOffset", fixedOffset);
        newMaterial.SetColor("_Color", Color.yellow);

        image.material = newMaterial;
    }
}
