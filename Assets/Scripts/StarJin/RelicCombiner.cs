using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RelicCombiner : MonoBehaviour
{
    [SerializeField]
    ParticleSystem particle;
    [SerializeField]
    Animator anim;
    [SerializeField]
    Color[] particleColor = new Color[5];

    public Image[] relicImages = new Image[4];

    GameManager GM;

    public bool isCombining = false;
    List<List<int>> listList = new List<List<int>>();

    void Start()
    {
        GM = GameManager.instance;
    }

    const int result = 3;
    List<int> formula;
    Data.RelicGrade grade;
    public void CombineRelics(List<int> indexes)
    {
        if (isCombining)
        {
            var copy = indexes.ToList();
            listList.Add(copy);
            return;
        }
        isCombining = true;

        for (int i = 0; i < indexes.Count - 1; i++)
        {
            relicImages[i].gameObject.SetActive(true);
            InitRelicImage(indexes[i], relicImages[i]);
        }
        relicImages[result].gameObject.SetActive(false);
        InitRelicImage(indexes[indexes.Count - 1], relicImages[result]);

        grade = GM.data.relicDatas[indexes[indexes.Count - 1]].grade;
        anim.SetTrigger("Combine");
        formula = indexes.ToList();

        // 조합 유물을 얻는다, 파편 조합시에는 패스
        if ((Data.RelicIndex)formula[formula.Count - 1] != Data.RelicIndex.CompletedRelic)
            GM.relicManager.GetRelic((Data.RelicIndex)formula[formula.Count - 1], true, true);
        else
            grade = GM.data.relicDatas[indexes[0]].grade;
    }

    void InitRelicImage(int relicIndex, Image image)
    {
        image.sprite = GM.relicDropsSpawner.sprites[(int)relicIndex];

        var relicData = GM.data.relicDatas[(int)relicIndex];
        var grade_ = relicData.grade;
        image.material = GM.relicDropsSpawner.gradeMaterials[(int)grade_];
    }

    float[] lifeTimes = { 1, 1, 1.2f, 1.8f, 3f };
    public void StartParticle()
    {
        particle.Clear();
        var main = particle.main;
        main.startColor = particleColor[(int)grade];
        main.startLifetime = 0.4f * lifeTimes[(int)grade];
        main.duration = 0.1f * lifeTimes[(int)grade];
        main.startSpeedMultiplier = lifeTimes[(int)grade];
        particle.Play();

        for (int i = 0; i < result; i++)
        {
            relicImages[i].gameObject.SetActive(false);
        }
        relicImages[result].gameObject.SetActive(true);
        relicImages[result].color = Color.white;

        StartCoroutine(FadeResult());
    }

    IEnumerator FadeResult()
    {
        if ((Data.RelicIndex)formula[formula.Count - 1] == Data.RelicIndex.CompletedRelic)
        {
            relicImages[result].color = Color.clear;
            yield return new WaitForSeconds(lifeTimes[(int)grade] * 0.5f);

            // 파편 조합시 6개 레벨업 이벤트 출력
            GM.lvEvent.ActiveCompletedRelicUI(grade);
        }
        else
        {
            Color color = relicImages[result].color;

            yield return new WaitForSeconds(lifeTimes[(int)grade] * 0.5f);

            float fadeDuration = lifeTimes[(int)grade] * 0.5f;
            float fadeTick = 0.02f / fadeDuration;
            for (float f = 1; f >= 0; f -= fadeTick)
            {
                color.a = f;
                relicImages[result].color = color;
                yield return new WaitForSeconds(0.02f);
            }
            color.a = 0;
            relicImages[result].color = color;
        }


        isCombining = false;
        if (listList.Count >= 1)
        {
            var next = listList[0].ToList();
            listList.RemoveAt(0);
            CombineRelics(next);
        }
    }
}
