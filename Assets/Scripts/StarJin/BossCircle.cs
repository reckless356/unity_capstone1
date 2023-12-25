using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCircle : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    SpriteRenderer sr;
    public Boss boss;

    public float radius = 15;
    public bool isBossDied = false;

    void Start()
    {
        GM = GameManager.instance;
        StartCoroutine(Appear(true, radius));
    }

    void Update()
    {
        float playerSqrD = (GM.playerPos - transform.position).sqrMagnitude;
        if (playerSqrD < radius * radius * 0.25f && !isBossDied)
        {
            // 이미 전투중인 적이 있다면 그 전투가 우선 && 범위에 더 들어와야 감지 시작
            if (!GM.playerSummon.combatBoss && playerSqrD < radius * radius * 0.25f * 0.2f)
            {
                GM.playerSummon.combatBoss = boss;
                boss.StartCoroutine(boss.StartBerserkTimer());

                if (!boss.bodyCollider.enabled)
                {
                    boss.bodyCollider.enabled = true;
                    boss.isTargetable = true;
                }
            }
        }
        else if (GM.playerSummon.combatBoss == boss)
        {
            GM.playerSummon.combatBoss = null;
            boss.bodyCollider.enabled = false;
            boss.isTargetable = false;
        }
    }

    float appearTime = 4f;
    float appearAlpha = 0.1f;
    public IEnumerator Appear(bool appear, float _radius = 15)
    {
        float startAlpha = appear ? 0 : appearAlpha;
        float endAlpha = appear ? appearAlpha : 0;
        float alpha;
        sr.color = new Color(0, 0, 0, startAlpha);

        if (!appear && GM.playerSummon.combatBoss == boss)
        {
            isBossDied = true;
            GM.playerSummon.combatBoss = null;
        }

        if (appear) radius = _radius;
        transform.localScale = Vector3.one * radius;

        for (float t = 0; t < appearTime; t += 0.01f)
        {
            float _t = t / appearTime;
            alpha = Mathf.Lerp(startAlpha, endAlpha, _t);
            sr.color = new Color(0, 0, 0, alpha);

            yield return new WaitForSeconds(0.01f);
        }
        if (!appear) Destroy(gameObject);
    }
}
