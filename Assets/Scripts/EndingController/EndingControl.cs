using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Linq;
using TMPro;
using UnityEngine.Analytics;

public class EndingControl : MonoBehaviour
{
    public bool isWin = false;
    public int summonNum = 0;
    public int upgradeNum = 0;
    public int sellNum = 0;
    public int deadNum = 0;
    public int enemyNum = 0;
    public int eliteNum = 0;
    public int bossNum = 0;
    public int relicNum = 0;
    public int goldNum = 0;
    public int[,] summonList = new int[21, 7];
    public List<int> commonRelic;
    public List<int> uncommonRelic;
    public List<int> rearRelic;
    public List<int> epicRelic;
    public List<int> legendryRelic;
    public int[] relicList = new int[5];
    public Sprite[] summonPortrait = new Sprite[21];
    private Sprite[] enemyPortrait = new Sprite[3];
    private Sprite[] endingPortrait = new Sprite[2];
    public Material commonMaterial;
    public Material uncommonMaterial;
    public Material rearMaterial;
    public Material epicMaterial;
    public Material legendryMaterial;
    private GameObject summonContent;
    private GameObject relicContent;
    public GameObject summonPrefab;
    public GameObject relicPrefab;

    GameManager GM;
    public GameObject blackPanel;
    public GameObject mainPanel;
    public GameObject subPanel;
    private GameObject centerContent;
    private GameObject leftContent;
    private GameObject rightContent;
    public CanvasGroup blackCanvas;
    public CanvasGroup mainCanvas;
    public CanvasGroup subCanvas;
    public Image endingScreenImage;
    float flag = 0;

    void Start()
    {
        GM = GameManager.instance;

        int i, j;
        for (i = 0; i < 21; i++)
        {
            for (j = 0; j < 7; j++)
            {
                summonList[i, j] = 0;
            }
        }
        for (i = 0; i < 5; i++)
        {
            relicList[0] = 0;
        }
        summonPrefab = Resources.Load<GameObject>("SummonListPanel");
        relicPrefab = Resources.Load<GameObject>("RelicPanel");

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

        enemyPortrait[0] = Resources.Load<Sprite>("UI/enemy/SwordWarrior");
        enemyPortrait[1] = Resources.Load<Sprite>("UI/enemy/LampSkeleton");
        enemyPortrait[2] = Resources.Load<Sprite>("UI/enemy/LightningGod");

        endingPortrait[0] = Resources.Load<Sprite>("UI/main/Victory");
        endingPortrait[1] = Resources.Load<Sprite>("UI/main/Defeat");

        /*commonRelic.Add(3); commonRelic.Add(4); commonRelic.Add(6); commonRelic.Add(10);
        commonRelic.Add(13); commonRelic.Add(16); commonRelic.Add(20); commonRelic.Add(21);
        commonRelic.Add(23); commonRelic.Add(31); commonRelic.Add(32); commonRelic.Add(38);
        commonRelic.Add(42); commonRelic.Add(45); commonRelic.Add(46); commonRelic.Add(49);
        commonRelic.Add(54); commonRelic.Add(59); commonRelic.Add(66); commonRelic.Add(70);
        commonRelic.Add(73); commonRelic.Add(82); commonRelic.Add(87);
        uncommonRelic.Add(7); uncommonRelic.Add(8); uncommonRelic.Add(11);
        uncommonRelic.Add(14); uncommonRelic.Add(17); uncommonRelic.Add(24);
        uncommonRelic.Add(27); uncommonRelic.Add(28); uncommonRelic.Add(30);
        uncommonRelic.Add(34); uncommonRelic.Add(35); uncommonRelic.Add(39);
        uncommonRelic.Add(41); uncommonRelic.Add(43); uncommonRelic.Add(50);
        uncommonRelic.Add(51); uncommonRelic.Add(55); uncommonRelic.Add(57);
        uncommonRelic.Add(60); uncommonRelic.Add(64); uncommonRelic.Add(71);
        uncommonRelic.Add(74); uncommonRelic.Add(75); uncommonRelic.Add(77);
        uncommonRelic.Add(78); uncommonRelic.Add(79); uncommonRelic.Add(85);
        rearRelic.Add(5); rearRelic.Add(22); rearRelic.Add(25); rearRelic.Add(26);
        rearRelic.Add(36); rearRelic.Add(40); rearRelic.Add(47); rearRelic.Add(56);
        rearRelic.Add(58); rearRelic.Add(61); rearRelic.Add(63); rearRelic.Add(67);
        rearRelic.Add(81); rearRelic.Add(84); rearRelic.Add(88); rearRelic.Add(89);
        epicRelic.Add(9); epicRelic.Add(12); epicRelic.Add(15); epicRelic.Add(18);
        epicRelic.Add(29); epicRelic.Add(33); epicRelic.Add(37); epicRelic.Add(44);
        epicRelic.Add(48); epicRelic.Add(52); epicRelic.Add(62); epicRelic.Add(65);
        epicRelic.Add(68); epicRelic.Add(72); epicRelic.Add(76); epicRelic.Add(80);
        epicRelic.Add(83); epicRelic.Add(86);
        legendryRelic.Add(19); legendryRelic.Add(53); legendryRelic.Add(69);*/
        
        for (i=3;i<113;i++) {
            switch ((int)GM.data.relicDatas[i].grade)
            {
                case 0:
                    commonRelic.Add(i);
                    break;
                case 1:
                    uncommonRelic.Add(i);
                    break;
                case 2:
                    rearRelic.Add(i);
                    break;
                case 3:
                    epicRelic.Add(i);
                    break;
                case 4:
                    legendryRelic.Add(i);
                    break;
            }
        }
    }

    public void PrintEnding()
    {
        if (blackPanel != null)
        {
            blackPanel.SetActive(!blackPanel.activeSelf);
            mainPanel.SetActive(!mainPanel.activeSelf);
            subPanel.SetActive(!subPanel.activeSelf);
        }
        if (blackPanel.activeSelf == true)
        {
            //Time.timeScale = 0.0f;
            GM.gameStopManager.AddStopUI();
            if (isWin)
            {
                endingScreenImage.sprite = endingPortrait[0];
            }
            else
            {
                endingScreenImage.sprite = endingPortrait[1];
            }

            StartCoroutine(EndingScreenOpen());
            SetEnding();
        }
        else
        {
            GM.gameStopManager.MinusStopUI();
            //Time.timeScale = 1.0f;
        }
    }

    public IEnumerator EndingScreenOpen()
    {
        float mainAlpha = 0.0f;
        float subAlpha = 0.0f;

        while (flag < 4)
        {
            yield return new WaitForSecondsRealtime(0.01f);
            if (flag < 2)
            {
                mainAlpha += 0.005f;
                blackCanvas.alpha = mainAlpha;
            }
            else if (flag < 3)
            {

            }
            else
            {
                mainAlpha -= 0.007f;
                subAlpha += 0.01f;
                subCanvas.alpha = subAlpha;
            }
            mainCanvas.alpha = mainAlpha;
            flag += 0.01f;
        }
    }

    public void SetEnding()
    {
        int i, j; string s;
        Summon temp;

        if (GM.playerSummon.summons.Count != 0)
        {
            for (i = 0; i < GM.playerSummon.summons.Count; i++)
            {
                temp = GM.playerSummon.summons[i];
                summonList[(int)temp.curIndex, temp.stat.star + 3] += temp.totalDamage;
            }
        }

        centerContent = GameObject.Find("CenterPanel");
        leftContent = GameObject.Find("LeftPanel");
        rightContent = GameObject.Find("RightPanel");
        TextMeshProUGUI[] textInCenter;
        TextMeshProUGUI[] textInLeft;
        TextMeshProUGUI[] textInRight;
        textInCenter = centerContent.GetComponentsInChildren<TextMeshProUGUI>();
        textInLeft = leftContent.GetComponentsInChildren<TextMeshProUGUI>();
        textInRight = rightContent.GetComponentsInChildren<TextMeshProUGUI>();
        if (isWin)
        {
            textInCenter[0].text = "승리";
            GM.analysticManager.OnGameOver(-10, goldNum);
        }
        else
        {
            textInCenter[0].text = "패배";
            GM.analysticManager.OnGameOver(GM.timerManager.curTime, goldNum);
        }
        textInCenter[1].text = "LV" + GM.playerData.level;
        textInCenter[2].text = GM.timerManager.minute.ToString("00") + ":" + GM.timerManager.second.ToString("00");
        // if (summonNum > 999)
        // {
        //     textInLeft[1].text = (summonNum / 1000).ToString() + "," + (summonNum % 1000).ToString();
        // }
        // else
        // {
        //     textInLeft[1].text = summonNum.ToString();
        // }
        // if (upgradeNum > 999)
        // {
        //     textInLeft[3].text = (upgradeNum / 1000).ToString() + "," + (upgradeNum % 1000).ToString();
        // }
        // else
        // {
        //     textInLeft[3].text = upgradeNum.ToString();
        // }
        // if (sellNum > 999)
        // {
        //     textInLeft[5].text = (sellNum / 1000).ToString() + "," + (sellNum % 1000).ToString();
        // }
        // else
        // {
        //     textInLeft[5].text = sellNum.ToString();
        // }
        // if (deadNum > 999)
        // {
        //     textInLeft[7].text = (deadNum / 1000).ToString() + "," + (deadNum % 1000).ToString();
        // }
        // else
        // {
        //     textInLeft[7].text = deadNum.ToString();
        // }
        // if (enemyNum > 999)
        // {
        //     textInLeft[9].text = (enemyNum / 1000).ToString() + "," + (deadNum % 1000).ToString();
        // }
        // else
        // {
        //     textInLeft[9].text = enemyNum.ToString();
        // }
        textInLeft[1].text = summonNum.ToString("N0");
        textInLeft[3].text = upgradeNum.ToString("N0");
        textInLeft[5].text = sellNum.ToString("N0");
        textInLeft[7].text = deadNum.ToString("N0");
        textInLeft[9].text = enemyNum.ToString("N0");

        textInLeft[11].text = eliteNum.ToString();
        textInLeft[13].text = relicNum.ToString();
        // if (goldNum > 999)
        // {
        //     textInLeft[15].text = (goldNum/1000).ToString() + "," + (goldNum%1000).ToString();
        // }
        // else
        // {
        //     textInLeft[15].text = goldNum.ToString();
        // }
        textInLeft[15].text = goldNum.ToString("N0");

        summonContent = GameObject.Find("SummonContent");
        relicContent = GameObject.Find("RelicContent");

        GameObject bossImage;
        Image objImage;
        Color color = new Color(1, 1, 1, 1);
        Color origin = new Color(17f / 255f, 14f / 255f, 14f / 255f);

        for (i = 0; i < 3; i++)
        {
            s = "bossListImage" + i;
            bossImage = GameObject.Find(s);
            objImage = bossImage.GetComponent<Image>();
            if (bossNum > i)
            {
                objImage.color = color;
            }
            else
            {
                objImage.color = origin;
            }
        }

        GameObject summonObj;
        Image[] summonImage;
        TextMeshProUGUI[] textInChild;
        Color existColor = new Color(1, 1, 1, 0.2f);
        for (i = 0; i < 21; i++)
        {
            summonList[i, 6] = summonList[i, 3] + summonList[i, 4] + summonList[i, 5];
        }
        int max = summonList[0, 6];
        for (i = 1; i < 21; i++)
        {
            if (summonList[i, 6] > max)
            {
                max = summonList[i, 6];
            }
        }

        for (i = 0; i < 21; i++)
        {
            if (summonList[i, 0] + summonList[i, 1] + summonList[i, 2] != 0)
            {
                summonObj = Instantiate(summonPrefab, summonContent.transform);
                Transform tmpTransform = summonObj.transform.Find("Image");
                summonImage = tmpTransform.GetComponentsInChildren<Image>();
                textInChild = tmpTransform.GetComponentsInChildren<TextMeshProUGUI>();
                textInChild[0].text = GM.data.summonDatas[i].star[0].name;
                for (j = 0; j < 3; j++)
                {
                    summonImage[j * 2 + 2].sprite = summonPortrait[i];
                    if (summonList[i, j] > 0)
                    {
                        summonImage[j * 2 + 2].color = existColor;
                        textInChild[j + 1].text = summonList[i, j].ToString();
                    }
                }
                if (max != 0)
                {
                    summonImage[7].fillAmount = (float)summonList[i, 6] / (float)max;
                    summonImage[8].fillAmount = (float)(summonList[i, 6] - summonList[i, 5]) / (float)max;
                    summonImage[9].fillAmount = (float)summonList[i, 3] / (float)max;
                }

                // if (summonList[i, 6] > 1000000)
                // {
                //     textInChild[4].text = (summonList[i, 6] / 1000000).ToString() + "." + (summonList[i, 6] % 1000000).ToString() + "M";
                // }
                // else if (summonList[i, 6] > 1000)
                // {
                //     textInChild[4].text = (summonList[i, 6] / 1000).ToString() + "." + (summonList[i, 6] % 1000).ToString() + "K";
                // }
                // else
                // {
                //     textInChild[4].text = summonList[i, 6].ToString();

                if (summonList[i, 6] >= 1000000)
                    textInChild[4].text = (summonList[i, 6] / 1000000f).ToString("0.#") + "M";
                else if (summonList[i, 6] >= 1000)
                    textInChild[4].text = (summonList[i, 6] / 1000f).ToString("0.#") + "K";
                else
                    textInChild[4].text = summonList[i, 6].ToString();
            }
        }

        GameObject relicObj;
        Image[] relicImage;

        for (i = 3; i < 113; i++)
        {
            if (GM.relicManager.ownedRelic[i] != 0)
            {
                relicObj = Instantiate(relicPrefab, relicContent.transform);
                relicImage = relicObj.GetComponentsInChildren<Image>();
                relicImage[1].sprite = GM.relicDropsSpawner.sprites[i];
            }
        }

        for (i = 0; i < commonRelic.Count; i++)
        {
            if (GM.relicManager.ownedRelic[commonRelic[i]] != 0)
            {
                relicList[0]++;
            }
        }
        for (i = 0; i < uncommonRelic.Count; i++)
        {
            if (GM.relicManager.ownedRelic[uncommonRelic[i]] != 0)
            {
                relicList[1]++;
            }
        }
        for (i = 0; i < rearRelic.Count; i++)
        {
            if (GM.relicManager.ownedRelic[rearRelic[i]] != 0)
            {
                relicList[2]++;
            }
        }
        for (i = 0; i < epicRelic.Count; i++)
        {
            if (GM.relicManager.ownedRelic[epicRelic[i]] != 0)
            {
                relicList[3]++;
            }
        }
        for (i = 0; i < legendryRelic.Count; i++)
        {
            if (GM.relicManager.ownedRelic[legendryRelic[i]] != 0)
            {
                relicList[4]++;
            }
        }
        textInRight[1].text = "일반 " + relicList[0].ToString();
        textInRight[2].text = "고급 " + relicList[1].ToString();
        textInRight[3].text = "레어 " + relicList[2].ToString();
        textInRight[4].text = "영웅 " + relicList[3].ToString();
        textInRight[5].text = "전설 " + relicList[4].ToString();
        for (i = 0; i < 5; i++)
        {
            relicList[i] = 0;
        }
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.K))
        {
            PrintEnding();
        }
#endif

        if ((blackPanel.activeSelf == true) && Input.GetKeyDown(KeyCode.Escape))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
        }
    }
}