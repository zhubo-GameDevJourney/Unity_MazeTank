using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum GUIStyleSwitch
{
    On,
    Off,
}

/// <summary>
/// 所有控件的基类
/// </summary>
public abstract class GUICompoentCtler : MonoBehaviour
{
    //位置
    [SerializeField]
    public BaseRectContoller ComponentRectGetter;
    //内容
    public GUIContent Contents;

    //Style
    public GUIStyle guiStyle;

    //Style开关
    [SerializeField]
    protected GUIStyleSwitch StyleSwitch = GUIStyleSwitch.Off;
    //OnGUI
    public void DrawGUIComponet()
    {
        switch (StyleSwitch)
        {
            case GUIStyleSwitch.On:
                StyleOnCompoent();
                break;
            case GUIStyleSwitch.Off:
                StyleOffCompoent();
                break;
        }
    }

    //StyleOn
    protected abstract void StyleOnCompoent();

    //StyleOff

    protected abstract void StyleOffCompoent();
}
