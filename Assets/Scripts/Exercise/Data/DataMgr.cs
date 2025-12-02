using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DataMgr
{
    private static DataMgr _instance = new();
    public static DataMgr Instance => _instance;

    private MusicSettingData _musicData;

    public MusicSettingData MusicData => _musicData;

    private const string MUSIC_DATA_KEY = "MusicData";


    private PlayerLeaderBoardData _rankList;

    public PlayerLeaderBoardData RankList => _rankList;

    private const string PLAYER_LIST_KEY = "PlayerList";
    private DataMgr()
    {
        //进入游戏实例化对象时加载musicData
        _musicData = DataSaveMgr.Instance.LoadData(typeof(MusicSettingData), MUSIC_DATA_KEY) as MusicSettingData;
        //第一次进游戏没有数据，创建默认数据
        if (_musicData == null)
        {
            _musicData = new()
            {
                IsMusicOn = true,
                IsSFXOn = true,
                MusicVolume = 1f,
                SFXVolume = 1f
            };
        }
        //加载排行榜数据
        _rankList = DataSaveMgr.Instance.LoadData(typeof(PlayerLeaderBoardData), PLAYER_LIST_KEY) as PlayerLeaderBoardData;
        //第一次进入没有数据则创建对象
        if (_rankList == null)
        {
            _rankList = new PlayerLeaderBoardData();
        }
    }


    #region Setting面板
    //存储数据和读取数据接口
    public void SaveSoundData()
    {
        DataSaveMgr.Instance.SaveData(_musicData, MUSIC_DATA_KEY);
    }



    //不让外部随意修改MusicData类字段，通过提供接口修改
    public void ToggleMusic(bool isOn)
    {
        _musicData.IsMusicOn = isOn;
    }

    public void SetMusicVolume(float volume)
    {
        _musicData.MusicVolume = volume;
    }

    public void ToggleSFX(bool isOn)
    {
        _musicData.IsSFXOn = isOn;
    }

    public void SetSFXVolume(float volume)
    {
        _musicData.SFXVolume = volume;
    }


    #endregion

    #region LeardBoard
    public void SaveLeardBoardList()
    {
        DataSaveMgr.Instance.SaveData(_rankList, PLAYER_LIST_KEY);
    }

    public void AddPlayerScore(string name, int score, float time)
    {
        _rankList.PlayerList.Add(new PlayerInfo(name, score, time));
        //根据完成时间排序
        _rankList.PlayerList.Sort((a, b) => a.CompletionTime.CompareTo(b.CompletionTime));
        //只保留前8名
        if (_rankList.PlayerList.Count > 8)
        {
            _rankList.PlayerList.RemoveRange(8, _rankList.PlayerList.Count - 8);
        }
        //添加玩家后保存数据
        SaveLeardBoardList();
    }
    #endregion
}