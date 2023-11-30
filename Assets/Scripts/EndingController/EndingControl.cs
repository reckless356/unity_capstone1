using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

public class EndingControl : MonoBehaviour
{
    public bool isWin = true;
    public int summonNum = 0;
    public int upgradeNum = 0;
    public int sellNum = 0;
    public int deadNum = 0;
    public int[] enemyNum = new int[6];
    public int[] eliteNum = new int[11];
    public int bossNum = 0;
    public int relicNum = 0;
    public int goldNum = 20;
    public int[,] summonList = new int[21, 8];
    public List<int> commonRelic;
    public List<int> uncommonRelic;
    public List<int> rearRelic;
    public List<int> epicRelic;
    public List<int> legendryRelic;
    public int[] relicList = new int[5];
    private Sprite[] summonPortrait = new Sprite[21];
    private Sprite[] enemyPortrait = new Sprite[20];
    public Material star1Material;
    public Material star2Material;
    public Material star3Material;
    public Material enemyMaterial;
    public Material eliteMaterial;
    public Material commonMaterial;
    public Material uncommonMaterial;
    public Material rearMaterial;
    public Material epicMaterial;
    public Material legendryMaterial;
    private GameObject enemyContent;
    private GameObject eliteContent;
    private GameObject bossContent;
    private GameObject summonContent;
    private GameObject relicContent;

    GameManager GM;
    public GameObject canvas;
    private GameObject canvasContent;

    void Start()
    {
        GM = GameManager.instance;

        int i, j;
        for (i = 0; i < 6; i++)
        {
            enemyNum[i] = 0;
        }
        for (i = 0; i < 11; i++)
        {
            eliteNum[i] = 0;
        }
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 7; j++)
            {
                summonList[i, j] = 0;
            }
            summonList[i, 7] = i;
        }
        for (i=0;i<5;i++) {
            relicList[0] = 0;
        }

        summonPortrait[0] = Resources.Load<Sprite>("UI/summon/Goblin");
        summonPortrait[1] = Resources.Load<Sprite>("UI/summon/Skeleton");
        summonPortrait[2] = Resources.Load<Sprite>("UI/summon/Slime");
        summonPortrait[3] = Resources.Load<Sprite>("UI/summon/Crab");
        summonPortrait[4] = Resources.Load<Sprite>("UI/summon/Mushroom");
        summonPortrait[5] = Resources.Load<Sprite>("UI/summon/Bat");
        summonPortrait[6] = Resources.Load<Sprite>("UI/summon/GhostWolf");
        summonPortrait[7] = Resources.Load<Sprite>("UI/summon/GroundFrog");
        summonPortrait[8] = Resources.Load<Sprite>("UI/summon/Golem");
        summonPortrait[9] = Resources.Load<Sprite>("UI/summon/FireWorm");
        summonPortrait[10] = Resources.Load<Sprite>("UI/summon/Huntress");
        summonPortrait[11] = Resources.Load<Sprite>("UI/summon/Demon");
        summonPortrait[12] = Resources.Load<Sprite>("UI/summon/Arachne");
        summonPortrait[13] = Resources.Load<Sprite>("UI/summon/DarkKnight");
        summonPortrait[14] = Resources.Load<Sprite>("UI/summon/Minotaur");
        summonPortrait[15] = Resources.Load<Sprite>("UI/summon/FireDemon");
        summonPortrait[16] = Resources.Load<Sprite>("UI/summon/DemonMage");
        summonPortrait[17] = Resources.Load<Sprite>("UI/summon/BabyDragon");
        summonPortrait[18] = Resources.Load<Sprite>("UI/summon/RhinoTroll");
        summonPortrait[19] = Resources.Load<Sprite>("UI/summon/Mage");
        summonPortrait[20] = Resources.Load<Sprite>("UI/summon/AncientWeapon");

        enemyPortrait[0] = Resources.Load<Sprite>("UI/enemy/Adventurer");
        enemyPortrait[1] = Resources.Load<Sprite>("UI/enemy/Hunter");
        enemyPortrait[2] = Resources.Load<Sprite>("UI/enemy/Knight");
        enemyPortrait[3] = Resources.Load<Sprite>("UI/enemy/Officer");
        enemyPortrait[4] = Resources.Load<Sprite>("UI/enemy/Samurai");
        enemyPortrait[5] = Resources.Load<Sprite>("UI/enemy/Soldier");
        enemyPortrait[6] = Resources.Load<Sprite>("UI/enemy/Knight");
        enemyPortrait[7] = Resources.Load<Sprite>("UI/summon/Skeleton");
        enemyPortrait[8] = Resources.Load<Sprite>("UI/enemy/Hunter");
        enemyPortrait[9] = Resources.Load<Sprite>("UI/summon/Golem");
        enemyPortrait[10] = Resources.Load<Sprite>("UI/enemy/Samurai");
        enemyPortrait[11] = Resources.Load<Sprite>("UI/summon/Arachne");
        enemyPortrait[12] = Resources.Load<Sprite>("UI/enemy/Officer");
        enemyPortrait[13] = Resources.Load<Sprite>("UI/summon/RhinoTroll");
        enemyPortrait[14] = Resources.Load<Sprite>("UI/summon/AncientWeapon");
        enemyPortrait[15] = Resources.Load<Sprite>("UI/enemy/SwordWarrior");
        enemyPortrait[16] = Resources.Load<Sprite>("UI/enemy/LampSkeleton");
        enemyPortrait[17] = Resources.Load<Sprite>("UI/enemy/SwordWarrior");
        enemyPortrait[18] = Resources.Load<Sprite>("UI/enemy/LampSkeleton");
        enemyPortrait[19] = Resources.Load<Sprite>("UI/enemy/LightningGod");

        commonRelic.Add(3);commonRelic.Add(4);commonRelic.Add(6);commonRelic.Add(10);
        commonRelic.Add(13);commonRelic.Add(16);commonRelic.Add(20);commonRelic.Add(21);
        commonRelic.Add(23);commonRelic.Add(31);commonRelic.Add(32);commonRelic.Add(38);
        commonRelic.Add(42);commonRelic.Add(45);commonRelic.Add(46);commonRelic.Add(49);
        commonRelic.Add(54);commonRelic.Add(59);commonRelic.Add(66);commonRelic.Add(70);
        commonRelic.Add(73);commonRelic.Add(82);commonRelic.Add(87);
        uncommonRelic.Add(7);uncommonRelic.Add(8);uncommonRelic.Add(11);
        uncommonRelic.Add(14);uncommonRelic.Add(17);uncommonRelic.Add(24);
        uncommonRelic.Add(27);uncommonRelic.Add(28);uncommonRelic.Add(30);
        uncommonRelic.Add(34);uncommonRelic.Add(35);uncommonRelic.Add(39);
        uncommonRelic.Add(41);uncommonRelic.Add(43);uncommonRelic.Add(50);
        uncommonRelic.Add(51);uncommonRelic.Add(55);uncommonRelic.Add(57);
        uncommonRelic.Add(60);uncommonRelic.Add(64);uncommonRelic.Add(71);
        uncommonRelic.Add(74);uncommonRelic.Add(75);uncommonRelic.Add(77);
        uncommonRelic.Add(78);uncommonRelic.Add(79);uncommonRelic.Add(85);
        rearRelic.Add(5);rearRelic.Add(22);rearRelic.Add(25);rearRelic.Add(26);
        rearRelic.Add(36);rearRelic.Add(40);rearRelic.Add(47);rearRelic.Add(56);
        rearRelic.Add(58);rearRelic.Add(61);rearRelic.Add(63);rearRelic.Add(67);
        rearRelic.Add(81);rearRelic.Add(84);rearRelic.Add(88);rearRelic.Add(89);
        epicRelic.Add(9);epicRelic.Add(12);epicRelic.Add(15);epicRelic.Add(18);
        epicRelic.Add(29);epicRelic.Add(33);epicRelic.Add(37);epicRelic.Add(44);
        epicRelic.Add(48);epicRelic.Add(52);epicRelic.Add(62);epicRelic.Add(65);
        epicRelic.Add(68);epicRelic.Add(72);epicRelic.Add(76);epicRelic.Add(80);
        epicRelic.Add(83);epicRelic.Add(86);
        legendryRelic.Add(19);legendryRelic.Add(53);legendryRelic.Add(69);
    }

    public void PrintEnding()
    {
        if (canvas != null)
        {
            canvas.SetActive(!canvas.activeSelf);
        }
        if (canvas.activeSelf == true)
        {
            Time.timeScale = 0.0f;
            SetEnding();
        }
        else
        {
            Time.timeScale = 1.0f;
        }
    }

    public void SetEnding()
    {
        canvasContent = GameObject.Find("WinningEnding");
        TextMeshProUGUI[] textInChild;
        textInChild = canvasContent.GetComponentsInChildren<TextMeshProUGUI>();
        textInChild[1].text = "LV" + GM.playerData.level;
        textInChild[2].text = GM.timerManager.minute.ToString("00") + ":" + GM.timerManager.second.ToString("00");
        if (summonNum > 999)
        {
            textInChild[4].text = (summonNum/1000).ToString() + "," + (summonNum%1000).ToString();
        }
        else
        {
            textInChild[4].text = summonNum.ToString();
        }
        if (upgradeNum > 999)
        {
            textInChild[6].text = (upgradeNum/1000).ToString() + "," + (upgradeNum%1000).ToString();
        }
        else
        {
            textInChild[6].text = upgradeNum.ToString();
        }
        if (sellNum > 999)
        {
            textInChild[8].text = (sellNum/1000).ToString() + "," + (sellNum%1000).ToString();
        }
        else
        {
            textInChild[8].text = sellNum.ToString();
        }
        if (deadNum > 999)
        {
            textInChild[10].text = (deadNum/1000).ToString() + "," + (deadNum%1000).ToString();
        }
        else
        {
            textInChild[10].text = deadNum.ToString();
        }
        textInChild[12].text = relicNum.ToString();
        if (goldNum > 999)
        {
            textInChild[14].text = (goldNum/1000).ToString() + "," + (goldNum%1000).ToString();
        }
        else
        {
            textInChild[14].text = goldNum.ToString();
        }

        int i;

        enemyContent = GameObject.Find("EnemyContent");
        eliteContent = GameObject.Find("EliteContent");
        bossContent = GameObject.Find("BossContent");
        summonContent = GameObject.Find("SummonContent");
        relicContent = GameObject.Find("RelicContent");
        foreach (Transform child in enemyContent.transform)
        {
            Destroy(child.gameObject);
        }

        GameObject enemyPrefab;
        GameObject enemyObj;
        Image objImage;
        TextMeshProUGUI txtInChild;
        enemyPrefab = Resources.Load<GameObject>("enemyButton");

        for(i=0;i<6;i++) {
            if (enemyNum[i] > 0) {
                enemyObj = Instantiate(enemyPrefab, enemyContent.transform);
                objImage = enemyObj.GetComponent<Image>();
                objImage.sprite = enemyPortrait[i];
                objImage.material = enemyMaterial;
                txtInChild = enemyObj.GetComponentInChildren<TextMeshProUGUI>();
                txtInChild.text = enemyNum[i].ToString();
            }
        }
        for (i=0;i<commonRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[commonRelic[i]] != 0) {
                relicList[0]++;
            }
        }
        for (i=0;i<uncommonRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[uncommonRelic[i]] != 0) {
                relicList[1]++;
            }
        }
        for (i=0;i<rearRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[rearRelic[i]] != 0) {
                relicList[2]++;
            }
        }
        for (i=0;i<epicRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[epicRelic[i]] != 0) {
                relicList[3]++;
            }
        }
        for (i=0;i<legendryRelic.Count;i++) {
            if (GM.relicManager.ownedRelic[legendryRelic[i]] != 0) {
                relicList[4]++;
            }
        }
        textInChild[16].text = "일반 " + relicList[0].ToString();
        textInChild[17].text = "고급 " + relicList[1].ToString();
        textInChild[18].text = "레어 " + relicList[2].ToString();
        textInChild[19].text = "영웅 " + relicList[3].ToString();
        textInChild[20].text = "전설 " + relicList[4].ToString();
        for(i=0;i<5;i++) {
            relicList[i] = 0;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            PrintEnding();
        }
    }
}