using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureOutline : MonoBehaviour
{
    [SerializeField]
    SpriteRenderer sr;
    Texture textureFromMaterial;
    Vector2 fixedOffset;

    void Awake()
    {
        textureFromMaterial = sr.sprite.texture;
    }

    public MaterialPropertyBlock SetMyMPB(Data.SummonIndex summonIndex, int _star)
    {
        var MPBmanager = GameManager.instance.materialManager;
        var MPB = MPBmanager.summonMPBs[(int)summonIndex, _star];

        // 이미 세팅된 MPB는 재 설정하지 않음
        if (MPBmanager.summonMPBset[(int)summonIndex, _star]) return MPB;
        MPBmanager.summonMPBset[(int)summonIndex, _star] = true;

        // 텍스처의 너비와 높이를 가져옵니다.
        int textureWidth = textureFromMaterial.width;
        int textureHeight = textureFromMaterial.height;
        float offsetX = (float)1000 / textureWidth;
        float offsetY = (float)1000 / textureHeight;

        // 가져온 너비와 높이를 Vector2로 변환합니다.
        fixedOffset = new Vector2(offsetX, offsetY);

        MPB.SetVector("_FixedOffset", fixedOffset);
        MPB.SetColor("_Color", MPBmanager.starColor[_star]);

        return MPB;
    }

    public MaterialPropertyBlock SetMyMPB(Data.EnemyIndex enemyIndex, int _special)
    {
        var MPBmanager = GameManager.instance.materialManager;
        var MPB = MPBmanager.enemyMPBs[(int)enemyIndex, _special];

        // 이미 세팅된 MPB는 재 설정하지 않음
        if (MPBmanager.enemyMPBset[(int)enemyIndex, _special]) return MPB;
        MPBmanager.enemyMPBset[(int)enemyIndex, _special] = true;

        // 텍스처의 너비와 높이를 가져옵니다.
        int textureWidth = textureFromMaterial.width;
        int textureHeight = textureFromMaterial.height;
        float offsetX = (float)1000 / textureWidth;
        float offsetY = (float)1000 / textureHeight;

        // 가져온 너비와 높이를 Vector2로 변환합니다.
        fixedOffset = new Vector2(offsetX, offsetY);

        MPB.SetVector("_FixedOffset", fixedOffset);
        MPB.SetColor("_Color", MPBmanager.specialColor[_special]);

        return MPB;
    }
}
