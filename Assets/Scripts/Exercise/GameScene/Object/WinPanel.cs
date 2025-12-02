using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinPanel : PanelBase<WinPanel>
{
    public CustomButton ComfirmButtom;
    public CustomTextField NameField;

    private void Start()
    {
        ComfirmButtom.ButtonClickEvent += () =>
 {
     DataMgr.Instance.AddPlayerScore(NameField.Contents.text, GameSceneUI.Instance.CurrentScore, GameSceneUI.Instance.CurrentTimer);
     Time.timeScale = 1;
     HidePanel();
     SceneManager.LoadScene("Start");
 };
        HidePanel();

    }
}
