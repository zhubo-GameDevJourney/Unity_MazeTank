using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMScript : MonoBehaviour
{
    private static BGMScript _instance;
    public static BGMScript Instance => _instance;

    private AudioSource BGMSource;

    private void Awake()
    {
        _instance = this;
        BGMSource = GetComponent<AudioSource>();
        MuteBGM(DataMgr.Instance.MusicData.IsMusicOn);
        SetBGMVolume(DataMgr.Instance.MusicData.MusicVolume);
    }

    public void MuteBGM(bool isON)
    {
        BGMSource.mute = !isON;
    }

    public void SetBGMVolume(float volume)
    {
        BGMSource.volume = volume;
    }

}
