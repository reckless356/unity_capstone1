using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapColorManager : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    Tilemap[] grasses = new Tilemap[4];

    // 2분 시점 위치 1개, 엘리트 위치 5개 (2,4,6,8,10)
    public Color[] mapColors = new Color[6];
    //public Vector2[] mapPoses = new Vector2[6];
    public Vector2 curPos, nextPos;

    public int nextMap = 0;

    void Start()
    {
        GM = GameManager.instance;
    }

    void Update()
    {
        if (nextMap != 0) ChangeGrassColor();
    }

    float nextDistMax;
    public void SetNextMapPos(Vector2 cur, Vector2 next)
    {
        curPos = cur;
        nextPos = next;
        nextMap++;
        nextDistMax = Vector2.Distance(curPos, nextPos);
        f = 1;
        isFinished = false;
    }

    bool isFinished = false;
    public void FinishCurMap()
    {
        isFinished = true;
    }

    public float f = 1;
    const float slowToZero = 0.9999f;
    void ChangeGrassColor()
    {
        float curDist = Vector2.Distance(curPos, GM.playerPos);
        float nextDist = Vector2.Distance(nextPos, GM.playerPos);

        // 충분히 next 위치에 도달했다면 next 맵의 색을 유지하자
        // 그리고 남은 f값도 천천히 줄이자
        if (isFinished || (curDist > nextDistMax && curDist > nextDist)) 
        {
            f *= slowToZero;
        }

        float newF = nextDist / (curDist + nextDist);
        
        // f는 점점 작아지기만 하자
        if(newF < f) f = newF;
        else return;

        Color lerpColor = Color.Lerp(mapColors[nextMap], mapColors[nextMap - 1], f);
        for (int i = 0; i < 4; i++)
        {
            grasses[i].color = lerpColor;
        }
    }
}
