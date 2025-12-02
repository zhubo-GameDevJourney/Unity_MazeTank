using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderBoardScript : PanelBase<LeaderBoardScript>
{
    public const int LeaderBoardCount = 8;
    public CustomButton CloseButton;
    //将面板Lable按类别分别存入数组，以避免手动重复拖拽
    private List<CustomLabel> PlayerNameList = new();
    private List<CustomLabel> PlayerScoreList = new();
    private List<CustomLabel> PlayerFinalTimeList = new();

    void Start()
    {
        CloseButton.ButtonClickEvent += () =>
        {
            HidePanel();
            StartPanelScript.Instance.ShowPanel();
        };
        //通过Transform.Find自动获取所有排行榜UILabel子物体组件，避免手动重复拖拽
        for (int i = 1; i <= LeaderBoardCount; i++)
        {
            PlayerNameList.Add(transform.Find($"PlayerName/Label_PlayerName ({i})").GetComponent<CustomLabel>());
            PlayerScoreList.Add(transform.Find($"Point/Label_Point ({i})").GetComponent<CustomLabel>());
            PlayerFinalTimeList.Add(transform.Find($"Time/Label_Time ({i})").GetComponent<CustomLabel>());
        }
        LoadPlayerRank();
        HidePanel();
    }


    private void LoadPlayerRank()
    {
        if (DataMgr.Instance.RankList.PlayerList.Count != 0)
        {
            int maxcount = Mathf.Min(LeaderBoardCount, DataMgr.Instance.RankList.PlayerList.Count);
            float time_float;
            for (int i = 0; i < maxcount; i++)
            {
                PlayerNameList[i].Contents.text = DataMgr.Instance.RankList.PlayerList[i].PlayerName;
                PlayerScoreList[i].Contents.text = DataMgr.Instance.RankList.PlayerList[i].PlayerScore.ToString();
                time_float = DataMgr.Instance.RankList.PlayerList[i].CompletionTime;
                PlayerFinalTimeList[i].Contents.text = string.Format("{0:D2}:{1:D2}", (int)(time_float / 60), (int)(time_float % 60));

            }
        }
    }
}