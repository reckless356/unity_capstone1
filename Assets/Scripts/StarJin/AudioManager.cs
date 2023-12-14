using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("#BGM")]
    public AudioClip[] bgmClip;
    public float bgmVolume;
    AudioSource bgmPlayer;
    AudioHighPassFilter bgmFilter;

    [Header("#SFX")]
    public AudioClip[] sfxClip;
    public float sfxVolume;
    public int channels;
    AudioSource[] sfxPlayers;
    int channelIndex;

    public enum BGM
    {
        ingameBGM, mainScreenBGM, endingScreenBGM, eliteBGM,
        bossSwordmaster, bossMutantSkeleton, bossLightningGod
    }

    public enum Sfx
    {
        enemyHit, coinCollect, purchaseSummon, sellSummon, upgradeSummon,
        rerollShop, levelupShop, failToBuyReroll, relicDrop
    }

    void Awake()
    {
        Initiate();
    }

    void Initiate()
    {
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.SetParent(this.transform);
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmPlayer.volume = bgmVolume;
        //bgmPlayer.clip = bgmClip[0];
        bgmFilter = Camera.main.GetComponent<AudioHighPassFilter>();

        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.SetParent(this.transform);
        sfxPlayers = new AudioSource[channels];

        for (int i = 0; i < channels; i++)
        {
            sfxPlayers[i] = sfxObject.AddComponent<AudioSource>();
            sfxPlayers[i].playOnAwake = false;
            sfxPlayers[i].bypassListenerEffects = true;
            sfxPlayers[i].volume = sfxVolume;
        }
    }

    // 0 ~ 1 사이의 volume 필요
    public void SetBGMVolume(float volume)
    {
        float adjust = volume * 0.1f;
        bgmPlayer.volume = adjust;
    }

    // 0 ~ 1 사이의 volume 필요
    public void SetSFXVolume(float volume)
    {
        float adjust = volume * 0.1f;
        for (int i = 0; i < channels; i++)
        {
            sfxPlayers[i].volume = adjust;
        }
    }

    public void PlayBgm(bool isPlay)
    {
        if (isPlay)
            bgmPlayer.Play();
        else
            bgmPlayer.Stop();
    }

    public void FilterBgm(bool isFilter)
    {
        bgmFilter.enabled = isFilter;
    }

    public void PlaySfx(Sfx sfx)
    {
        for (int i = 1; i <= channels; i++)
        {
            int loopIndex = (i + channelIndex) % channels;

            if (sfxPlayers[loopIndex].isPlaying)
                continue;

            channelIndex = loopIndex;
            sfxPlayers[loopIndex].clip = sfxClip[(int)sfx];
            sfxPlayers[loopIndex].Play();
            break;
        }

    }
}
