using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileAnim : MonoBehaviour
{
    public GameObject parent;

    public void Explode()
    {
        parent.SetActive(false);
    }
}
