using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestingValue : MonoBehaviour
{
    /// <summary> 다양한 변수를 테스팅하는 클래스 </summary>
    public static TestingValue instance;

    public float knockbackTime = 2f;

    private void Awake()
    {
        // 싱글톤 적용
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Time.timeScale += 0.1f;
            print(Time.timeScale);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Time.timeScale -= 0.1f;
            print(Time.timeScale);
        }
    }
}
