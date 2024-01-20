using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SummonRanger : Summon
{
    public enum ShootType
    {
        single, spread, sector
    }
    [SerializeField]
    Projectile.ProjIndex projIndex;
    // 총구, 발사 위치
    [SerializeField]
    Transform muzzle;
    [SerializeField]
    ShootType shootType;

    public Vector3 attackDir;

    protected override void Awake()
    {
        base.Awake();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        // 쫒던 적이 살아있다면 공격
        if (state != State.idle && chasingEnemy)
        {
            if (!(!chasingEnemy.gameObject.activeSelf || chasingEnemy.isDied))
                CheckingDistanceAndShooting();
            else
            {
                chasingEnemy = null;
                StartIdle();
            }
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        StartCoroutine(FindCorutine());
        if (!bodyCollider.isTrigger) bodyCollider.isTrigger = true;
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        // 적과의 충돌만 감지
        if (!other.gameObject.CompareTag("Enemy")) return;

        Enemy enemy = Dictionaries.colliderEnemyDict[other.collider as CircleCollider2D];
        enemy.StartAttack();
    }

    /// <summary> 사거리 내에 있다면 발사 </summary>
    void CheckingDistanceAndShooting()
    {
        float distance = (chasingEnemy.transform.position - transform.position).sqrMagnitude;

        // 거리가 멀다면 발사 대신에 추격을 이어가자
        if (state == State.chasing && distance > stat.range * stat.range * 0.8f) return;

        // 공격 거리에 들어왔다면
        if (distance < stat.range * stat.range)
        {
            // 공격 쿨타임이 끝났다면
            if (!Util.Cooldown(stat.attackSpeed, ref endAttackCooltime))
            {
                Vector3 lookDir = (chasingEnemy.transform.position - transform.position).normalized;
                if (isLeft && lookDir.x > 0.1f)
                {
                    FlipSprite(false);
                }
                else if (!isLeft && lookDir.x < -0.1f)
                {
                    FlipSprite(true);
                }
                attackDir = (chasingEnemy.transform.position - muzzle.position).normalized;
                StartCoroutine(Shooting());
            }
            else if (state != State.shooting && state != State.comeback)
            {
                State temp = state;
                StartShooting();
            }
            return;
        }

        if (state != State.comeback) StartChasing(chasingEnemy);
    }

    /// <summary> 투사체 생성 후 초기화 </summary>
    IEnumerator Shooting()
    {
        if (!isEnemy)
        {
            // 아직 AnimSpeed에 반영이 안되었다면
            if (stat.statBonus.attackSpeedM != prevAttackSpeedM)
            {
                anim.SetFloat("AttackAnimSpeed", stat.statBonus.attackSpeedM);
                animShadow.SetFloat("AttackAnimSpeed", stat.statBonus.attackSpeedM);
                prevAttackSpeedM = stat.statBonus.attackSpeedM;
                animTimeM = 1 / stat.statBonus.attackSpeedM;
            }
        }
        float attackFinish = attackEndTime * animTimeM;

        isAttacking = true;
        anim.SetTrigger("Attack");
        animShadow.SetTrigger("Attack");
        if (bodyCollider.isTrigger) bodyCollider.isTrigger = false;

        yield return new WaitForSeconds(attackAnimTime[0] * animTimeM);
        attackFinish -= attackAnimTime[0] * animTimeM;

        GameObject projectile;
        switch (shootType)
        {
            case ShootType.single:
                projectile = GameManager.instance.pool.Get(projIndex, muzzle.position);
                if (stat.projectileExplosion == 0)
                    projectile.GetComponent<Projectile>().InitiateNormal(attackDir, stat.projectileSpeed, stat.damage, stat.power, stat.index, this, stat.crit, stat.critDamage);
                else
                    projectile.GetComponent<Projectile>().InitiateExplosion(attackDir, stat.projectileSpeed, stat.damage, stat.power, stat.projectileExplosion, stat.multi, stat.index, this, stat.crit, stat.critDamage);
                break;
            case ShootType.spread:
                var pNum = stat.projectileNum + stat.statBonus.projectileA;
                float angle = (float)360 / pNum;

                int a = 0;
                Projectile.ProjIndex colorIndex = projIndex + a;
                for (int i = 0; i < pNum; i++)
                {
                    Quaternion rotation = Quaternion.Euler(0, 0, angle * i);
                    Vector3 rotatedAttackDir = rotation * attackDir;

                    if (stat.index == Data.SummonIndex.mage)
                    {
                        colorIndex = projIndex + a;
                        a = 1 - a;
                    }
                    projectile = GameManager.instance.pool.Get(colorIndex, muzzle.position);
                    if (stat.projectileExplosion == 0)
                        projectile.GetComponent<Projectile>().InitiateNormal(rotatedAttackDir, stat.projectileSpeed, stat.damage, stat.power, stat.index, this, stat.crit, stat.critDamage);
                    else
                        projectile.GetComponent<Projectile>().InitiateExplosion(rotatedAttackDir, stat.projectileSpeed, stat.damage, stat.power, stat.projectileExplosion, stat.multi, stat.index, this, stat.crit, stat.critDamage);
                }
                break;
            case ShootType.sector:
                pNum = stat.projectileNum + stat.statBonus.projectileA;
                float spreadAngle = 60f;
                float startAngle = -spreadAngle / 2;
                float angleIncrement = spreadAngle / (pNum - 1);

                for (int i = 0; i < pNum; i++)
                {
                    Quaternion rotation = Quaternion.Euler(0, 0, startAngle + angleIncrement * i);
                    Vector3 rotatedAttackDir = rotation * attackDir;

                    projectile = GameManager.instance.pool.Get(projIndex, muzzle.position);
                    if (stat.projectileExplosion == 0)
                        projectile.GetComponent<Projectile>().InitiateNormal(rotatedAttackDir, stat.projectileSpeed, stat.damage, stat.power, stat.index, this, stat.crit, stat.critDamage);
                    else
                        projectile.GetComponent<Projectile>().InitiateExplosion(rotatedAttackDir, stat.projectileSpeed, stat.damage, stat.power, stat.projectileExplosion, stat.multi, stat.index, this, stat.crit, stat.critDamage);
                }
                break;
        }

        yield return new WaitForSeconds(attackFinish);

        if (!bodyCollider.isTrigger) bodyCollider.isTrigger = true;
        //StartIdle();
        isAttacking = false;
    }

    IEnumerator FindCorutine()
    {
        while (!isDied)
        {
            yield return new WaitForSeconds(0.2f);

            if (state == State.idle || state == State.comeback)
                FindEnemy();
        }
    }

    Collider2D[] hitColliders;
    /// <summary> 가장 가까운 적을 추격 (Idle, comeback 상태에서만 호출) </summary>
    protected override bool FindEnemy()
    {
        hitColliders = Physics2D.OverlapCircleAll(transform.position, stat.sight * sightUse, enemyLayer);

        Util.SightTuning(hitColliders.Length, ref sightUse, 2, 8);

        // 시야 안에 아무도 없으면 가만히
        if (hitColliders.Length == 0) return false;

        // 원거리도 플레이어와 가까운 적을 우선
        float closestDistanceSqr = float.MaxValue;
        Collider2D closestCollider = null;

        foreach (var collider in hitColliders)
        {
            float distanceSqr = (collider.transform.position - GameManager.instance.playerPos).sqrMagnitude;
            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                closestCollider = collider;
            }
        }

        // 가장 가까운 적을 추격
        Enemy closestEnemy = Dictionaries.colliderEnemyDict[closestCollider as CircleCollider2D];

        // 복귀중에 발견한 적은 기억만 해두고 추격은 아직
        if (state == State.comeback)
        {
            chasingEnemy = closestEnemy;
        }
        else StartChasing(closestEnemy);
        return true;
    }

    void StartShooting()
    {
        state = State.shooting;
    }

    // 추격
    public override void StartChasing(Enemy chasing)
    {
        // 현재 추격중인 적이 아닌 새로운 적이라면
        if (chasingEnemy != chasing)
        {
            chasingEnemy = chasing;
        }
        state = State.chasing;
    }

    // 강제 복귀
    public override void StartComeback()
    {
        state = State.comeback;
    }
}
