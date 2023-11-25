using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UIElements;

public class UpgradeSoul : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    Rigidbody2D rb;

    public Vector2 start;
    public Transform target;
    public float speed = 5f;
    public float startSpeed = 2f;

    bool isMoving = false;

    // Start is called before the first frame update
    void Start()
    {
        GM = GameManager.instance;
    }

    private void OnEnable()
    {

    }

    float moveTime = 0;
    float arrivalTime = 0.5f;   // Desired arrival time (adjust as needed)
    float maxSpeed;              // Maximum speed to be calculated
    float acceleration;
    void Update()
    {
        if (isMoving)
        {
            moveTime += Time.deltaTime;
            float currentSpeed = Mathf.Clamp(acceleration * moveTime, 0, maxSpeed);
            float t = currentSpeed * moveTime / Vector2.Distance(start, target.position);

            transform.position = Vector2.Lerp(start, target.position, t);

            if (moveTime >= arrivalTime || (target.position - transform.position).sqrMagnitude < 0.1f)
            {
                transform.position = target.position;
                isMoving = false;
                gameObject.SetActive(false);
            }
        }
    }

    public void SetTarget(Transform _target)
    {
        if (!GM) GM = GameManager.instance;

        start = transform.position;
        target = _target;
        // Vector2 targetDir = (target.position - transform.position).normalized;
        // rb.AddForce(-targetDir * GM.vTester.soulSpeed * GM.vTester.startSoulSpeed, ForceMode2D.Impulse);
        isMoving = true;
        moveTime = 0;

        maxSpeed = Vector2.Distance(start, target.position) / arrivalTime;
        acceleration = maxSpeed / arrivalTime;
    }
}
