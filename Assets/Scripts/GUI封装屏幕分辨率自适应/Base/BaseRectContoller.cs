using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 对齐方式
/// </summary>
public enum EScreenAlignmentType
{
    Up,
    Down,
    Left,
    Right,
    Center,
    Up_Left,
    Up_Right,
    Down_Left,
    Down_Right,
}


/// <summary>
/// 解决不同屏幕分辨率下UI组件对其的问题
/// </summary>
[System.Serializable]
public class BaseRectContoller
{
    private Rect diffResolutionRect;

    public EScreenAlignmentType ScreenAlignment = EScreenAlignmentType.Center;

    public EScreenAlignmentType ComponentAlignment = EScreenAlignmentType.Center;

    public Vector2 UserOffset;

    public float Width = 100;
    public float Height = 30;


    private Vector2 CtlPoint;

    public Rect ComponentRect
    {
        get
        {
            diffResolutionRect.width = Width;
            diffResolutionRect.height = Height;
            GetScreenCtlPoint();
            GetComponentPos();
            return diffResolutionRect;
        }
        set
        {
            diffResolutionRect = value;
            //其他API更改Rect后同步宽高
            Width = diffResolutionRect.width;
            Height = diffResolutionRect.height;
        }
    }

    /// <summary>
    /// 获取屏幕九宫格控制点坐标
    /// </summary>
    private void GetScreenCtlPoint()
    {
        switch (ScreenAlignment)
        {
            case EScreenAlignmentType.Up:
                CtlPoint.x = Screen.width / 2;
                CtlPoint.y = 0;
                break;
            case EScreenAlignmentType.Down:
                CtlPoint.x = Screen.width / 2;
                CtlPoint.y = Screen.height;
                break;
            case EScreenAlignmentType.Left:
                CtlPoint.x = 0;
                CtlPoint.y = Screen.height / 2;
                break;
            case EScreenAlignmentType.Right:
                CtlPoint.x = Screen.width;
                CtlPoint.y = Screen.height / 2;
                break;
            case EScreenAlignmentType.Center:
                CtlPoint.x = Screen.width / 2;
                CtlPoint.y = Screen.height / 2;
                break;
            case EScreenAlignmentType.Up_Left:
                CtlPoint.x = 0;
                CtlPoint.y = 0;
                break;
            case EScreenAlignmentType.Up_Right:
                CtlPoint.x = Screen.width;
                CtlPoint.y = 0;
                break;
            case EScreenAlignmentType.Down_Left:
                CtlPoint.x = 0;
                CtlPoint.y = Screen.height;
                break;
            case EScreenAlignmentType.Down_Right:
                CtlPoint.x = Screen.width;
                CtlPoint.y = Screen.height;
                break;
        }
    }

    /// <summary>
    /// 获取控件的坐标起始点Vector2(控件左上方)
    /// </summary>
    private void GetComponentPos()
    {
        switch (ComponentAlignment)
        {
            case EScreenAlignmentType.Up:
                diffResolutionRect.x = CtlPoint.x - Width / 2 + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y + 0 + UserOffset.y;
                break;
            case EScreenAlignmentType.Down:
                diffResolutionRect.x = CtlPoint.x - Width / 2 + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y - Height + UserOffset.y;
                break;
            case EScreenAlignmentType.Left:
                diffResolutionRect.x = CtlPoint.x + 0 + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y - Height / 2 + UserOffset.y;
                break;
            case EScreenAlignmentType.Right:
                diffResolutionRect.x = CtlPoint.x - Width + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y - Height / 2 + UserOffset.y;
                break;
            case EScreenAlignmentType.Center:
                diffResolutionRect.x = CtlPoint.x - Width / 2 + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y - Height / 2 + UserOffset.y;
                break;
            case EScreenAlignmentType.Up_Left:
                diffResolutionRect.x = CtlPoint.x + 0 + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y + 0 + UserOffset.y;
                break;
            case EScreenAlignmentType.Up_Right:
                diffResolutionRect.x = CtlPoint.x - Width + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y + 0 + UserOffset.y;
                break;
            case EScreenAlignmentType.Down_Left:
                diffResolutionRect.x = CtlPoint.x + 0 + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y - Height + UserOffset.y;
                break;
            case EScreenAlignmentType.Down_Right:
                diffResolutionRect.x = CtlPoint.x - Width + UserOffset.x;
                diffResolutionRect.y = CtlPoint.y - Height + UserOffset.y;
                break;
        }
    }


}
