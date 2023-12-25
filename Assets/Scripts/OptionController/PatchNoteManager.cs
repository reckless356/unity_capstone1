using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatchNoteManager : MonoBehaviour
{
    public float patchVersion;

    private void Start()
    {
        if (!PlayerPrefs.HasKey("PatchVersion")) PlayerPrefs.SetFloat("PatchVersion", 0);

        StartCoroutine(CheckPatch());
    }

    IEnumerator CheckPatch()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        // 패치 노트는 첫 실행시에만 켜지게
        var currentVersion = PlayerPrefs.GetFloat("PatchVersion");
        if (currentVersion == patchVersion) gameObject.SetActive(false);
        else
        {
            PlayerPrefs.SetFloat("PatchVersion", patchVersion);
        }
    }

    public void Exit()
    {
        gameObject.SetActive(false);
    }
}
