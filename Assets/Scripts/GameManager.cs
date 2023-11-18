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
    public NumberEffectSizing numberEffectSizing;
    public MaterialManager materialManager;

    public ShopController shop_Controller;
    public UnitList unitList;

    public Data data;

    public Level level;
    public LevelUpEvent levelUpEvent;

    public Color normal, critical, attacked, defensed;

    public Camera cam;

    // Transform.position은 성능에 영향을 끼친다. 따라서 이 변수를 사용
    public Vector3 playerPos;
    public bool isDisplayDamage = true;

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
        playerPos = player.transform.position;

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

        if (Input.GetKeyDown(KeyCode.C))
        {
            Vector2 mousePosition = Input.mousePosition;
            Vector2 worldMousePosition = cam.ScreenToWorldPoint(mousePosition);
            pool.Get(PoolManager.PoolIndex.coin, worldMousePosition);
        }
    }
}
