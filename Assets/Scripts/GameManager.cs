using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Player player;
    public PlayerData playerData;
    public PlayerSummon playerSummon;

    public EnemySpawner enemySpawner;
    public PoolManager pool;
    public ShopController shop_Controller;
    public UnitList unitList;

    public Data data;

    public Level level;
    public LevelUpEvent levelUpEvent;

    //public ItemData itemData;

    private void Awake()
    {
        // 싱글톤 적용
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    private void Update() {
        if(Input.GetKeyDown(KeyCode.UpArrow))
        {
            Time.timeScale += 0.1f;
            print(Time.timeScale);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Time.timeScale -= 0.1f;
            print(Time.timeScale);
        }
    }
}
