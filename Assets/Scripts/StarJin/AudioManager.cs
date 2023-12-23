using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public int isPlaying = -1;
    public int optionSelect = 0;

    [Header("#BGM")]
    public AudioClip[] bgmClip;
    public float bgmVolume;
    public int bgmchannels;
    public AudioSource[] bgmPlayers;
    AudioHighPassFilter bgmFilter;

    [Header("#SFX")]
    public AudioClip[] sfxClip;
    public float sfxVolume;
    public int channels;
    public AudioSource[] sfxPlayers;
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
        int i;
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.SetParent(this.transform);
        bgmPlayers = new AudioSource[bgmchannels];
        for (i = 0; i < bgmchannels; i++)
        {
            bgmPlayers[i] = bgmObject.AddComponent<AudioSource>();
            bgmPlayers[i].playOnAwake = false;
            bgmPlayers[i].loop = true;
            bgmPlayers[i].volume = bgmVolume;
            bgmPlayers[i].clip = bgmClip[i];
        }
        bgmFilter = Camera.main.GetComponent<AudioHighPassFilter>();

        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.SetParent(this.transform);
        sfxPlayers = new AudioSource[channels];

        for (i = 0; i < channels; i++)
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
        for (int i = 0; i < bgmchannels; i++)
        {
            bgmPlayers[i].volume = adjust;
        }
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

    public void PlayBgm(BGM bgm)
    {
        if (optionSelect == 0)
        {
            if (isPlaying < 0)
            {
                bgmPlayers[(int)bgm].Play();
            }
            else
            {
                bgmPlayers[isPlaying].Stop();
                bgmPlayers[(int)bgm].Play();
            }
        }
        isPlaying = (int)bgm;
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
