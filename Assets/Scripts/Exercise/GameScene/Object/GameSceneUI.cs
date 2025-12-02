using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSceneUI : PanelBase<GameSceneUI>
{

    public CustomLabel ScorePoint;
    public CustomLabel TimerLabel;
    public CustomButton SettingButton;
    public CustomButton CloseButton;
    public CustomTexture HPTexture;
    public CustomTexture HPBackGroundTexture;




    [HideInInspector]
    public int CurrentScore;

    [HideInInspector]
    public float CurrentTimer;

    private void Start()
    {
        CurrentScore = 0;
        CurrentTimer = 0;

        SettingButton.ButtonClickEvent += (() =>
        {
            SettingPanelScript.Instance.ShowPanel();

        });

        CloseButton.ButtonClickEvent += (() =>
        {
            BackWardPanel.Instance.ShowPanel();
        });


    }

    private void Update()
    {
        CurrentTimer += Time.deltaTime;
        if (CurrentTimer > 60f)
        {
            TimerLabel.Contents.text = string.Format("{0:D}∑÷{1:D2}√Î", (int)(CurrentTimer / 60), (int)(CurrentTimer % 60));
        }
        else
        {
            TimerLabel.Contents.text = string.Format("{0:D2}√Î", (int)CurrentTimer);
        }
    }

    public void UpdateScore(int point)
    {
        CurrentScore += point;
        ScorePoint.Contents.text = CurrentScore.ToString();
    }

    public void UpdateHP(int currentHP, int maxHP)
    {
        var rect = HPTexture.ComponentRectGetter.ComponentRect;
        HPTexture.ComponentRectGetter.ComponentRect = new Rect(rect.x, rect.y,
            ((float)currentHP / maxHP * HPBackGroundTexture.ComponentRectGetter.ComponentRect.width), rect.height);
    }

}
