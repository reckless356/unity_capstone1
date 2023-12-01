using System.Collections;
using System.Collections.Generic;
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
        relicEffects.Remove(relicEffect);
        GM.relicManager.ownedEffect[(int)relicEffect.myIndex].Remove(relicEffect);
        Destroy(relicEffect.gameObject);
    }
}
