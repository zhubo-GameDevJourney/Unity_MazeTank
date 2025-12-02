using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class StartPanelScript : PanelBase<StartPanelScript>
{
    [SerializeField]
    private CustomButton StartButton;
    [SerializeField]
    private CustomButton SettingButton;
    [SerializeField]
    private CustomButton QuitButton;
    [SerializeField]
    private CustomButton LeaderBoardButton;


    private void Start()
    {
        ShowPanel();
        StartButton.ButtonClickEvent += () =>
        {
            SceneManager.LoadScene("Game");
        };

        SettingButton.ButtonClickEvent += () =>
        {
            DataMgr.Instance.SaveSoundData();
            this.HidePanel();
            SettingPanelScript.Instance.ShowPanel();
        };

        QuitButton.ButtonClickEvent += () =>
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        };

        LeaderBoardButton.ButtonClickEvent += () =>
        {
            HidePanel();
            LeaderBoardScript.Instance.ShowPanel();
        };

    }

}
