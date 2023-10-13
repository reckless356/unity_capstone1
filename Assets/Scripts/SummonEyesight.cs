using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SummonEyesight : MonoBehaviour
{
    public Summon summon;
    /// <summary> 시야 안에 존재하는 적 리스트 </summary>
    List<Enemy> InMySight = new List<Enemy>();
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
        SetClosestEnemy();
        // 적이 시야 내에 없다면
        if (closestEnemy == null)
        {
            summon.StartIdle();
        }
    }

    /// <summary>
    /// 가장 가까운 적을 추격 (매 프레임 검사)
    /// </summary>
    void SetClosestEnemy()
    {
        if (InMySight.Count > 0)
        {
            Enemy closest = InMySight.OrderBy(enemy => 
            (enemy.transform.position - Player.instance.transform.position).sqrMagnitude).FirstOrDefault();
            closestEnemy = closest;

            // 복귀 중에는 추격하지 않는다, 스턴 중인 적은 추격하지 않는다
            if (summon.state != Summon.State.comeback && !closestEnemy.isStun){
                summon.StartChasing(closestEnemy);
            }
        }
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

