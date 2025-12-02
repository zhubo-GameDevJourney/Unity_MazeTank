using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackWardPanel : PanelBase<BackWardPanel>
{
    public CustomButton ButtonYes;
    public CustomButton ButtonNo;
    // Start is called before the first frame update
    void Start()
    {

       ButtonYes.ButtonClickEvent += () =>
        {
            SceneManager.LoadScene("Start");
        };

        ButtonNo.ButtonClickEvent += () =>
        {
            this.HidePanel();
        };

        HidePanel();
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        Time.timeScale = 0;
    }

    public override void HidePanel()
    {
        base.HidePanel();
        Time.timeScale = 1;
    }
}
