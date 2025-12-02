using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLeaderBoardData
{
  public List<PlayerInfo> PlayerList = new List<PlayerInfo>();
}


public class  PlayerInfo
{
    public string PlayerName;
    public int PlayerScore;
    public float CompletionTime;
    
    public PlayerInfo(string name, int score, float time)
    {
        PlayerName = name;
        PlayerScore = score;
        CompletionTime = time;
    }

    public PlayerInfo()
    {
    }
}

