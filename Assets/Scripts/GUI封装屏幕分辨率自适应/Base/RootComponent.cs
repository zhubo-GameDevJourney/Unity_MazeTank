using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class RootComponent : MonoBehaviour
{
    private GUICompoentCtler[] ChildrenGUIScripts;
    // Start is called before the first frame update
    void Start()
    {
     ChildrenGUIScripts = GetComponentsInChildren<GUICompoentCtler>();   
    }


    private void OnGUI()
    {
        //在编辑模式才重复获取控件的脚本
        //即在编辑模式调整UI，在游戏运行时则不再进行调整
        if(!Application.isPlaying)
            ChildrenGUIScripts = GetComponentsInChildren<GUICompoentCtler>();

        for(int i = 0; i <  ChildrenGUIScripts.Length; i++)
        {
            ChildrenGUIScripts[i].DrawGUIComponet();
        }
    }

}
