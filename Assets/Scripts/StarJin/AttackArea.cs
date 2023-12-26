using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class AttackArea : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    SpriteRenderer sr;
    [SerializeField]
    Transform parentTF;

    public float radius = 0.5f;
    public int maxColliders;

    Collider2D[] hitColliders;
    SortedList<float, Entity> nearestEntities = new SortedList<float, Entity>();
    List<Entity> sameDistances = new List<Entity>();

    private void Awake()
    {
        radius = GetComponent<CircleCollider2D>().radius;
        transform.localScale = Vector3.one * radius * 2;
        scaleOrigin = transform.localScale;

        float areaSize = radius * radius * 3.14f;
        // radius = 1을 기준으로 areaSize = 3.14, 이 때 최대 감지 개수를 40 으로 정하자

        maxColliders = (int)(areaSize * 40 / 3.14f);
        hitColliders = new Collider2D[maxColliders];
    }

    private void Start()
    {
        GM = GameManager.instance;
    }

    Vector3 scaleOrigin;
    const float maxAlpha = 0.8f;
    public IEnumerator AreaWarning(float duration, float attackAreaM = 1)
    {
        float currentTime = 0f;
        Color currentColor = sr.color;
        Color newColor = currentColor;
        transform.localScale = scaleOrigin * attackAreaM;

        while (currentTime < duration)
        {
            float alpha = currentTime / duration;
            newColor.a = alpha * maxAlpha;
            sr.color = newColor;
            currentTime += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        // 다시 투명해지기
        sr.color = currentColor;
    }

    List<Entity> attackedEntities = new List<Entity>();
    /// <summary>
    /// 공격당할 적들의 배열을 반환
    /// </summary>
    public List<Entity> AttackedEntities(Transform attacker, int multi, LayerMask opponentLayer, float attackAreaM)
    {
        float _radius = parentTF == null ? radius : radius * Mathf.Abs(parentTF.localScale.x);
        _radius *= attackAreaM;
        int numColliders = Physics2D.OverlapCircleNonAlloc(transform.position, _radius, hitColliders, opponentLayer);
        nearestEntities.Clear();
        sameDistances.Clear();

        for (int i = 0; i < numColliders; i++)
        {
            Collider2D collider = hitColliders[i];
            float distance = (attacker.position - collider.transform.position).sqrMagnitude;

            Entity entity = null;
            Summon summon;

            if ((opponentLayer & (1 << LayerMask.NameToLayer("Enemy"))) != 0)
                entity = Dictionaries.colliderEnemyDict[collider as CircleCollider2D];
            else if ((opponentLayer & (1 << LayerMask.NameToLayer("Summon"))) != 0)
                if (Dictionaries.colliderSummonDict.TryGetValue(collider as CircleCollider2D, out summon))
                    entity = summon;
                else entity = GM.player;

            // 일반 적은 항상 플레이어를 우선적으로 공격한다.
            if (multi == 1 && entity == GM.player)
            {
                attackedEntities.Clear();
                attackedEntities.Add(entity);
                return attackedEntities;
            }

            if (entity != null)
            {
                // 'multi'개를 유지하면서 새로운 요소를 추가
                if (nearestEntities.Count < multi)
                {
                    if (nearestEntities.ContainsKey(distance))
                        sameDistances.Add(entity);
                    else nearestEntities.Add(distance, entity);
                }
                else if (distance < nearestEntities.Keys[multi - 1])
                {
                    // 더 가까운 Entity가 있다면, 가장 멀리 있는 Entity를 제거하고 새 Entity 추가
                    nearestEntities.RemoveAt(multi - 1);
                    if (nearestEntities.ContainsKey(distance))
                        sameDistances.Add(entity);
                    else nearestEntities.Add(distance, entity);
                }
            }
        }

        attackedEntities.Clear();
        attackedEntities.AddRange(nearestEntities.Values);
        attackedEntities.AddRange(sameDistances);
        return attackedEntities;
    }
}
