using System;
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
    public TimeDataManager timeDataManager;
    public SpawnSeedManager spawnSeedManager;
    public BossSpawner bossSpawner;
    public MapColorManager mapColorManager;
    public PoolManager pool;
    public NumberEffectSizing numberEffectSizing;
    public MaterialManager materialManager;
    public RelicManager relicManager;
    public RelicDropsSpawner relicDropsSpawner;
    public RelicEffectManager relicEffectManager;
    public RelicCombiner relicCombiner;
    public StarBonusManager starBonusManager;
    public ValueTester valueTester;
    public AnalysticManager analysticManager;
    public GoogleSheetPlayLog googleSheetPlayLog;
    public LoginManager loginManager;

    public ShopManager shopManager;
    public ListControl listControl;
    public ButtonOver buttonOver;
    public ButtonClicked buttonClicked;
    public OptionControl optionControl;
    public OptionSoundControl optionSControl;
    public TimerManager timerManager;
    public EndingControl endingControl;
    public MainScreen mainScreen;
    public GameStopManager gameStopManager;
    public AudioManager audioManager;

    public Data data;

    public Level level;
    public LVEvent lvEvent;
    public PopUp popUp;
    public ShopPopUp shopPopUp;
    public GetRelicEffect getRelicEffect;
    public InfoManager infoManager;

    public Color normalColor, criticalColor, attackedColor, defensedColor, enemyDefensedColor, healedColor, goldColor, bloodyColor, victoryAttackColor;

    public Camera cam;
    public float camOriginZ = -6f;
    public float camMultiplier = 1;

    // Transform.position은 성능에 영향을 끼친다. 따라서 이 변수를 사용
    public Vector3 playerPos, playerPosPredict = Vector3.zero;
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
        //DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // static 사전 초기화
        Dictionaries.ClearDicts();
    }

    private void Update() {
        playerPos = player.transform.position;

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            Time.timeScale *= 2;
            print(Time.timeScale);
        }

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            Time.timeScale = 1f;
            print(Time.timeScale);
        }

        if(Input.GetKeyDown(KeyCode.P))
        {
            print(Dictionaries.colliderEnemyDict.Count);
        }
#endif

        // if (Input.GetKeyDown(KeyCode.C))
        // {
        //     Vector2 mousePosition = Input.mousePosition;
        //     Vector2 worldMousePosition = cam.ScreenToWorldPoint(mousePosition);
        //     pool.Get(PoolManager.PoolIndex.coin, worldMousePosition);
        // }
    }
}
