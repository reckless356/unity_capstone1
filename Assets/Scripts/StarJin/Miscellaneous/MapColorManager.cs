using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapColorManager : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    Tilemap[] grasses = new Tilemap[4];

    // 2분 시점 위치 1개, 엘리트 위치 11개
    public Color[] mapColors = new Color[12];
    public Vector2[] mapPoses = new Vector2[12];

    void Start()
    {
        GM = GameManager.instance;
    }

    void Update()
    {
        
    }

    public void SetNextMapPos(int index, Vector2 nextPos)
    {
        mapPoses[index] = nextPos;
    }

    void ChangeGrassColor(int next, Vector2 nextPos)
    {
        int cur = next - 1;

    }
}
