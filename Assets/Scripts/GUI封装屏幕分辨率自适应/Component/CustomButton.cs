using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CustomButton : GUICompoentCtler
{
    public event UnityAction ButtonClickEvent;
    protected override void StyleOffCompoent()
    {
        if (GUI.Button(ComponentRectGetter.ComponentRect, Contents))
            ButtonClickEvent?.Invoke();
    }

    protected override void StyleOnCompoent()
    {
        if (GUI.Button(ComponentRectGetter.ComponentRect, Contents,guiStyle))
            ButtonClickEvent?.Invoke();
    }
}
