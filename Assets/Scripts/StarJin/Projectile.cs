using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public enum ProjIndex
    {
        arrow, bubble, demonBall, fireBall, magic1, magic2, spore
    }

    GameManager GM;

    public AttackArea attackArea;
    public Animator anim;
    public Transform childSprite;
    public CircleCollider2D circleCollider2D;

    public Summon summon; // 이 투사체를 발사한 소환수
    public Data.SummonIndex summonIndex; // 이 투사체를 발사한 소환수 인덱스
    public int damage = 1;
    public float power = 1f;
    public int crit = 0;
    public int critDamage = 200;
    float speed = 10f;
    Vector3 direction;
    float initialTime;

    // 폭발 투사체
    int multi;
    LayerMask enemyLayer;

    public enum ProjectileType { normal, explosion };
    ProjectileType projectileType;

    // Start is called before the first frame update
    void Awake()
    {
        GM = GameManager.instance;
        enemyLayer = LayerMask.GetMask("Enemy");
    }

    const float deleteTime = 8;
    void Update()
    {
        // 주어진 방향과 속도로 등속 운동
        transform.Translate(speed * Time.deltaTime * direction);

        // 8초 동안 유지되면 삭제
        if (Time.time - initialTime > deleteTime)
        {
            gameObject.SetActive(false);
        }
    }

    bool animOptimized = false;
    private void OnEnable()
    {
        // 25분부터 투사체 애니메이션은 중지
        if (!animOptimized && GM.timerManager.curTime > 1500)
        {
            animOptimized = true;
            anim.enabled = false;
        }

        if (!animOptimized) anim.Play("Move");

        circleCollider2D.enabled = true;
    }

    // 적에게 부딪혔을 때
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        circleCollider2D.enabled = false;
        switch (projectileType)
        {
            case ProjectileType.normal:
                Entity enemy = Dictionaries.colliderEnemyDict[other as CircleCollider2D];
                enemy.Shooted(this);
                gameObject.SetActive(false);
                break;

            case ProjectileType.explosion:
                var attackAreaM = summon.stat.statBonus.attackAreaM;
                List<Entity> enemies = attackArea.AttackedEntities(this.transform, multi, enemyLayer, attackAreaM);
                foreach (var e in enemies)
                {
                    e.Shooted(this);
                }
                StartCoroutine(Explode());
                break;
        }
    }

    IEnumerator Explode()
    {
        direction = Vector3.zero;

        if (!animOptimized)
        {
            anim.SetTrigger("Explosion");
            while (!anim.GetCurrentAnimatorStateInfo(0).IsName("Explo")
                || (anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
                && anim.GetCurrentAnimatorStateInfo(0).IsName("Explo"))
                yield return null;
        }
        gameObject.SetActive(false);
    }

    // 일반 투사체
    public void InitiateNormal(Vector3 _direction, float speed, int damage, float force, Data.SummonIndex _summonIndex, Summon _summon, int crit = 0, int critDamage = 200)
    {
        float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        childSprite.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        this.direction = _direction;
        this.speed = speed;
        this.damage = damage;
        this.power = force;
        this.crit = crit;
        this.critDamage = critDamage;
        initialTime = Time.time;
        projectileType = ProjectileType.normal;
        summonIndex = _summonIndex;
        summon = _summon;
    }

    // 폭발 투사체
    public void InitiateExplosion(Vector3 _direction, float speed, int damage, float force, float explosionRadius, int multi, Data.SummonIndex _summonIndex, Summon _summon, int crit = 0, int critDamage = 200)
    {
        InitiateNormal(_direction, speed, damage, force, _summonIndex, _summon, crit, critDamage);
        this.multi = multi;
        projectileType = ProjectileType.explosion;
    }
}
