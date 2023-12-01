using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class RelicEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    Animator anim;
    [SerializeField]
    TextMeshProUGUI timeText;
    [SerializeField]
    GameObject infoPanel;
    [SerializeField]
    TextMeshProUGUI infoText;

    void Start()
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        infoPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        infoPanel.SetActive(false);
    }

    [ContextMenu("PlayAnim")]
    void PlayAnim()
    {
        StartCoroutine(LoopRelic(5));
    }


    public IEnumerator LoopRelic(int delay)
    {
        int sec = delay;

        while (gameObject.activeSelf)
        {
            if (sec == 0) anim.SetTrigger("Activate");
            else if (sec < 0) sec = delay;

            timeText.text = sec.ToString();

            yield return Util.wait1sec;
            sec--;
        }
    }

    public IEnumerator TimeLimitRelic(int limit)
    {
        int sec = limit;
        anim.SetTrigger("Activate");

        while (gameObject.activeSelf)
        {
            if (sec < 0) break;

            timeText.text = sec.ToString();

            yield return Util.wait1sec;
            sec--;
        }
    }
}
