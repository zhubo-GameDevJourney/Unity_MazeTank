using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LosePanel : PanelBase<LosePanel>
{
    public CustomButton Button_BackStart;
    public CustomButton Button_TryAgain;

    private void Start()
    {
        Button_BackStart.ButtonClickEvent += () =>
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("Start");
        };
        Button_TryAgain.ButtonClickEvent += () =>
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("Game");
        };
        HidePanel();
    }
}
