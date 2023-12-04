using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GetRelicAnimation : MonoBehaviour
{
    public RectTransform curImage;
    public float moveSpeed = 100f; // 조절 가능한 이동 속도
    public GetRelicAnimation myObject;
    public int time;
    GameManager GM;

    void Start()
    {   
        GM = GameManager.instance;    
    }

    public IEnumerator Animation()
    {
        int flag = 0;
        int flag2 = 0;
       

        while (flag < 200)
        {
            yield return new WaitForSeconds(0.01f);
            
            if (flag < 100)
            {
                // 왼쪽으로 이동
                curImage.anchoredPosition -= new Vector2(3.2f, 0f);
            }
            else if(flag == 100){
                while(flag2 < time){
                    yield return new WaitForSeconds(1.0f);
                    flag2++;
                }
            }
            else if(flag < 200)
            {
                // 오른쪽으로 이동
                curImage.anchoredPosition += new Vector2(3.2f, 0f);
            }
            flag++;
        }
       
        Destroy(gameObject);
        GM.getRelicEffect.DequeueItem();
        GM.getRelicEffect.StartFirstAnimation();       
    }
}