using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    Transform childSprite;

    public float damage = 1f;
    public float power = 1f;
    float speed = 10f;
    Vector3 direction;
    float initialTime;

    // 폭발 투사체
    public float explosionRadius = 1f;

    public enum ProjectileType { normal, explosion };
    ProjectileType projectileType;

    // Start is called before the first frame update
    void Awake()
    {
        childSprite = transform.Find("Sprite");
    }

    // Update is called once per frame
    void Update()
    {
        // 주어진 방향과 속도로 등속 운동
        transform.Translate(speed * Time.deltaTime * direction);

        // 10초 동안 유지되면 삭제
        if (Time.time - initialTime > 10f)
        {
            gameObject.SetActive(false);
        }
    }


    // 적에게 부딪혔을 때
    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (projectileType)
        {
            case ProjectileType.normal:
                if (!other.CompareTag("Enemy")) return;
                Entity enemy = Dictionaries.colliderEnemyDict[other as CircleCollider2D];
                enemy.Shooted(this);
                gameObject.SetActive(false);
                break;

            case ProjectileType.explosion:
                Explode();
                break;
        }
    }

    // 일반 투사체
    public void InitiateNormal(Vector3 _direction, float speed, float damage, float force)
    {
        float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        childSprite.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        this.direction = _direction;
        this.speed = speed;
        this.damage = damage;
        this.power = force;
        initialTime = Time.time;
        projectileType = ProjectileType.normal;
    }

    // 폭발 투사체
    public void InitiateExplosion(Vector3 dir, float speed, float damage, float force, float explosionRadius)
    {
        InitiateNormal(direction, speed, damage, force);
        this.explosionRadius = explosionRadius;
        projectileType = ProjectileType.explosion;
    }

    void Explode()
    {
        // 폭발 위치 주변에 있는 모든 콜라이더를 찾는다
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (var collider in colliders)
        {
            // Enemy 태그만 가져온다
            if (!collider.CompareTag("Enemy")) continue;
            Enemy enemy = collider.GetComponent<Enemy>();
            enemy.Shooted(this);
        }

        gameObject.SetActive(false);
    }

}
