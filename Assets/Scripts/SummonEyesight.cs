using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditorInternal;
using UnityEngine;

public class SummonEyesight : MonoBehaviour
{
    public Summon summon;
    /// <summary> 시야 안에 존재하는 적 리스트 </summary>
    public List<Enemy> InMySight = new List<Enemy>();
    Enemy closestEnemy = null;

    // Start is called before the first frame update
    void Start()
    {
        summon = GetComponentInParent<Summon>();
        // 적 사망 이벤트 구독
        Enemy.EnemyDied += DeleteInMySight;

    }

    private void OnDestroy()
    {
        Enemy.EnemyDied -= DeleteInMySight;
    }

    // Update is called once per frame
    void Update()
    {
        FindClosestAndChasing();
    }

    /// <summary>
    /// 가장 가까운 적을 추격 
    /// </summary>
    void FindClosestAndChasing()
    {
        // 지금 추격이 끝날 때까지 기다리자
        if(summon.state == Summon.State.chasing) return;

        if (InMySight.Count > 0)
        {
            // 시야 안의 적들을 플레이어에 가장 가까운 순서대로 정렬
            InMySight = InMySight.OrderBy(enemy => (enemy.transform.position - Player.instance.transform.position).sqrMagnitude).ToList();

            // 가장 가까운 적부터 추격 가능한지 확인
            for (int i = 0; i < InMySight.Count; i++)
            {
                closestEnemy = InMySight[i];

                // 복귀 중에는 추격하지 않는다
                if (summon.state == Summon.State.comeback) continue;

                // 소환수 분포 범위를 벗어나서 무적중인 적은 추격하지 않는다
                if (closestEnemy.isImmune && 
                (closestEnemy.transform.position - Player.instance.transform.position).sqrMagnitude 
                > summon.originRadius * summon.originRadius) continue;

                // 이미 적을 추격 중인 소환수가 많이 있는지
                if (closestEnemy.CanTargeted())
                {
                    summon.StartChasing(closestEnemy);
                    return;
                }
                else // 많이 있다고 해도
                {
                    List<Summon> targetList = closestEnemy.GetTargetList();
                    // 추격중인 소환수들을 플레이어에 먼 순서대로 정렬
                    targetList.OrderByDescending(summon => (summon.transform.position - Player.instance.transform.position).sqrMagnitude);

                    for (int j = 0; j < targetList.Count; j++)
                    {
                        // 추격중인 소환수가 공격 쿨타임이고, 추격중인 소환수와 적의 거리가 나와 적의 거리보다 크다면 대신 추격
                        if (targetList[j].IsAttackCooldown()
                         && (targetList[j].transform.position - closestEnemy.transform.position).sqrMagnitude
                         > (transform.position - Player.instance.transform.position).sqrMagnitude * 1.2f)
                        {
                            targetList[j].StartIdle();
                            summon.StartChasing(closestEnemy);
                            return;
                        }
                    }
                }
            }
        }
        // 시야 안에 적이 없다면 위치 사수
        else summon.StartIdle();
    }

    // 시야 안에 적이 들어오면 리스트에 추가
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            AddInMySight(other.GetComponent<Enemy>());
        }
    }

    // 시야 밖으로 나가면 리스트에서 제거
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            DeleteInMySight(other.GetComponent<Enemy>());
        }
    }

    // 외부 클래스 호출용
    public void AddInMySight(Enemy enemy)
    {
        InMySight.Add(enemy);
    }

    /// <summary>
    /// 리스트에서 적 제거 (시야에서 사라짐)
    /// </summary>
    public void DeleteInMySight(Enemy enemy)
    {
        // 시야 안의 적이 죽었을 때에만 리스트에서 제거
        if (InMySight.Contains(enemy))
            InMySight.Remove(enemy);
        closestEnemy = null;
    }
}

