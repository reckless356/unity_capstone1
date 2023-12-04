using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GetRelicAnimation : MonoBehaviour
{
    public RectTransform curImage;
    public float moveSpeed = 100f; // 조절 가능한 이동 속도
    GameManager GM;

    void Start()
    {   
        GM = GameManager.instance;
        StartCoroutine(Animation());
    }

    IEnumerator Animation()
    {
        int flag = 300;
        flag -= GM.getRelicEffect.stack * 100;

        while (flag < 300)
        {
            yield return new WaitForSeconds(0.01f);
            
            if(flag < 0){

            }
            else if (flag < 100)
            {
                // 왼쪽으로 이동
                curImage.anchoredPosition -= new Vector2(3.2f, 0f);
            }
            else if (flag < 200)
            {
                
            }
            else if(flag < 300)
            {
                // 오른쪽으로 이동
                curImage.anchoredPosition += new Vector2(3.2f, 0f);
            }

            if(flag == 100){
                GM.getRelicEffect.stack--;
            }else if(flag == 200){
                GM.getRelicEffect.stack--;
            }
            flag++;
        }
        GM.getRelicEffect.stack--;
        Destroy(gameObject);
        
    }
}