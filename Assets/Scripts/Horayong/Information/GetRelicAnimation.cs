using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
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
        RegisterClickEvent();
    }

    private void RegisterClickEvent()
    {
        EventTrigger trigger = gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry clickEntry = new EventTrigger.Entry();
        clickEntry.eventID = EventTriggerType.PointerClick;
        clickEntry.callback.AddListener((data) => { OnClick((PointerEventData)data); });

        trigger.triggers.Add(clickEntry);
    }

    public void OnClick(PointerEventData data)
    {
        GM.getRelicEffect.destroyFlag = true;
    }

    

    const int tick = 2;
    public IEnumerator Animation()
    {
        int flag = 0;
        int flag2 = 0;


        while (flag < 200 / tick)
        {
            yield return new WaitForSeconds(0.01f * tick);

            if (flag < 100 / tick)
            {
                // 왼쪽으로 이동
                curImage.anchoredPosition -= new Vector2(3.2f * tick, 0f);
            }
            else if (flag == 100 / tick)
            {   
                GM.getRelicEffect.destroyFlag = false;
                while (flag2 < time)
                {
                    if(GM.getRelicEffect.destroyFlag == true){
                        GM.getRelicEffect.destroyFlag = false;
                        break;
                    }
                    yield return new WaitForSeconds(0.5f);
                    flag2++;
                }
            }
            else if (flag < 200 / tick)
            {
                // 오른쪽으로 이동
                curImage.anchoredPosition += new Vector2(3.2f * tick, 0f);
            }
            flag++;
        }

        Destroy(gameObject);
        GM.getRelicEffect.DequeueItem();
        GM.getRelicEffect.StartFirstAnimation();
    }
}