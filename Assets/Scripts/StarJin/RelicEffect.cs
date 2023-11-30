using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RelicEffect : MonoBehaviour
{
    [SerializeField]
    Animator anim;
    [SerializeField]
    TextMeshProUGUI timeText;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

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
