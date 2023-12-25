using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Dynamic;

public class SoundButtonClicked : MonoBehaviour
{
    GameManager GM;

    void Start()
    {
        GM = GameManager.instance;
    }

    public void OnOptionClicked() {
        GameObject clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;

        if (clickedButton.name == "BGM")
        {
            if (GM.audioManager.optionSelect != 0) {
                GM.audioManager.bgmPlayers[GM.audioManager.optionSelect+4].Stop();
                GM.audioManager.bgmPlayers[GM.audioManager.isPlaying].Play();
                GM.audioManager.optionSelect = 0;
            }
        }
        if (clickedButton.name == "NCS")
        {
            if (GM.audioManager.optionSelect != 1) {
                if (GM.audioManager.optionSelect == 0) {
                    GM.audioManager.bgmPlayers[GM.audioManager.isPlaying].Stop();
                }
                else {
                    GM.audioManager.bgmPlayers[GM.audioManager.optionSelect+4].Stop();
                }
                GM.audioManager.optionSelect = 1;
                GM.audioManager.bgmPlayers[GM.audioManager.optionSelect+4].Play();
            }
        }
        if (clickedButton.name == "LoFi")
        {
            if (GM.audioManager.optionSelect != 2) {
                if (GM.audioManager.optionSelect == 0) {
                    GM.audioManager.bgmPlayers[GM.audioManager.isPlaying].Stop();
                }
                else {
                    GM.audioManager.bgmPlayers[GM.audioManager.optionSelect+4].Stop();
                }
                GM.audioManager.optionSelect = 2;
                GM.audioManager.bgmPlayers[GM.audioManager.optionSelect+4].Play();
            }
        }
    }
}