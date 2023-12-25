using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RelicEffectManager : MonoBehaviour
{
    GameManager GM;

    [SerializeField]
    GameObject effectPrefab;

    public List<RelicEffect> relicEffects = new List<RelicEffect>();

    void Start()
    {
        GM = GameManager.instance;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public RelicEffect AddRelicEffect(Data.RelicIndex relicIndex, ref List<RelicEffect>[] owned)
    {
        var prefab = Instantiate(effectPrefab, transform);
        var script = prefab.GetComponent<RelicEffect>();
        owned[(int)relicIndex].Add(script);

        script.InitiateRelicEffect(relicIndex);

        return script;
    }

    public void RemoveRelicEffect(RelicEffect relicEffect)
    {
        if (!relicEffect) return;
        relicEffects.Remove(relicEffect);
        GM.relicManager.ownedEffect[(int)relicEffect.myIndex].Remove(relicEffect);
        Destroy(relicEffect.gameObject);
    }

    public void ActivateRelicEffect(Data.RelicIndex relicIndex, int limit)
    {
        var relicEffect = GM.relicManager.ownedEffect[(int)relicIndex].FirstOrDefault();

        if (relicEffect)
        {
            relicEffect.gameObject.SetActive(true);
            relicEffect.StartCoroutine(relicEffect.TimeLimitRelic(limit));
        }
    }

    public void ReActivateRelicEffect(Data.RelicIndex relicIndex, int limit)
    {
        var relicEffect = GM.relicManager.ownedEffect[(int)relicIndex].FirstOrDefault();

        if (relicEffect)
        {
            relicEffect.gameObject.SetActive(true);
            relicEffect.StopAllCoroutines();
            relicEffect.StartCoroutine(relicEffect.TimeLimitRelic(limit));
        }
    }
}
