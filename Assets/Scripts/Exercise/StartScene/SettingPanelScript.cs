using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class SettingPanelScript : PanelBase<SettingPanelScript>
{
    [SerializeField]
    private CustomButton ButtonClose;
    [SerializeField]
    private CustomToggle ToggleMusic;
    [SerializeField]
    private CustomSlider SliderVolume;
    [SerializeField]
    private CustomLabel VolumeNum;
    [SerializeField]
    private CustomToggle ToggleSFX;
    [SerializeField]
    private CustomSlider SliderSFX;
    [SerializeField]
    private CustomLabel SFXNum;

    [SerializeField]
    private AudioSource BGMAudioSource;
    [SerializeField]
    private AudioSource SFXaudioSource;


    // Start is called before the first frame update
    void Start()
    {
        LoadSettings();
        ButtonClose.ButtonClickEvent += () =>
       {
           DataMgr.Instance.SaveSoundData();
           this.HidePanel();
           if (SceneManager.GetActiveScene().name == "Start")
           {
               StartPanelScript.Instance.ShowPanel();
           }
       };
        ToggleMusic.selResultChangeAction += (isOn) =>
        {
            DataMgr.Instance.ToggleMusic(isOn);
            BGMScript.Instance.MuteBGM(isOn);
        };
        SliderVolume.SliderValueChangeAction += (num) =>
        {
            DataMgr.Instance.SetMusicVolume(num / 100f);
            VolumeNum.Contents.text = ((int)num).ToString();
            BGMScript.Instance.SetBGMVolume(num / 100f);
        };

        ToggleSFX.selResultChangeAction += (isOn) =>
        {
            DataMgr.Instance.ToggleSFX(isOn);
        };
        SliderSFX.SliderValueChangeAction += (num) =>
        {
            DataMgr.Instance.SetSFXVolume(num / 100f);
            SFXNum.Contents.text = ((int)num).ToString();
        };
        HidePanel();
    }

    private void LoadSettings()
    {
        ToggleMusic.IsSel = DataMgr.Instance.MusicData.IsMusicOn;
        SliderVolume.Value = DataMgr.Instance.MusicData.MusicVolume * 100f;
        VolumeNum.Contents.text = ((int)SliderVolume.Value).ToString();
        ToggleSFX.IsSel = DataMgr.Instance.MusicData.IsSFXOn;
        SliderSFX.Value = DataMgr.Instance.MusicData.SFXVolume * 100f;
        SFXNum.Contents.text = ((int)SliderSFX.Value).ToString();
    }

    public void EnableSFXSettings(GameObject objSound)
    {
        AudioSource audioSource = objSound.GetComponent<AudioSource>(); 
        if (audioSource != null)
        {
            //控制特效是否静音
            audioSource.mute = !DataMgr.Instance.MusicData.IsSFXOn;
            //控制特效音量大小
            audioSource.volume = DataMgr.Instance.MusicData.SFXVolume;
        }
    }

}
