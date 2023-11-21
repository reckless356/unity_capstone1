using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BabyDragon : SummonFlight
{
    public Transform breath;
    public Transform breathStart;
    public SpriteRenderer breathSR;
    Vector3 breathEnd;

    protected override void Awake()
    {
        base.Awake();
        breathEnd = breath.localPosition;
        breath.gameObject.SetActive(false);
    }

    protected override void OnTriggerStay2D(Collider2D other)
    {
        // 추격 중인 적만 공격 가능
        if (other.gameObject.CompareTag("Enemy") && chasingEnemy == Dictionaries.colliderEnemyDict[other as CircleCollider2D])
        {
            // 공격 쿨타임이 끝났다면
            if (!Util.Cooldown(stat.attackSpeed, ref endAttackCooltime))
            {
                StartCoroutine(Attack(stat.damage, stat.power, stat.multi, enemyLayer, stat.crit, stat.critDamage));
                StartCoroutine(FireBreath());
                // 공격 후에는 잠시 정지
                StartStop();
            }
        }
    }

    IEnumerator FireBreath()
    {
        breath.transform.localPosition = breathStart.localPosition;

        yield return new WaitForSeconds(attackAnimTime[0]);
        breath.gameObject.SetActive(true);
        breathSR.color = new Color(1, 1, 1, 1);

        for (float f = 0.01f; f <= 0.1f; f += 0.01f)
        {
            float s = f * 10;
            breath.transform.localScale = new Vector3(s, s, s);
            Vector3 pos = Vector3.Lerp(breathStart.localPosition, breathEnd, s);
            breath.transform.localPosition = pos;

            yield return new WaitForSeconds(0.01f);
        }

        for (float f = 0.01f; f <= 0.1f; f += 0.01f)
        {
            float s = f * 10;
            breathSR.color = new Color(1, 1, 1, 1 - s);

            yield return new WaitForSeconds(0.01f);
        }


        breath.gameObject.SetActive(false);
    }
}
