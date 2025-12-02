using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CustomToggle : GUICompoentCtler
{
    public bool IsSel = false;
    private bool oldSelResult = false;
    public event UnityAction<bool> selResultChangeAction;

    private void Awake()
    {
        oldSelResult = IsSel;
    }
    protected override void StyleOffCompoent()
    {
        IsSel = GUI.Toggle(ComponentRectGetter.ComponentRect, IsSel, Contents);
        if (IsSel != oldSelResult)
        {
            selResultChangeAction?.Invoke(IsSel);
            oldSelResult = IsSel;
        }
    }

    protected override void StyleOnCompoent()
    {
        IsSel = GUI.Toggle(ComponentRectGetter.ComponentRect, IsSel, Contents, guiStyle);
        if (IsSel != oldSelResult)
        {
            selResultChangeAction?.Invoke(IsSel);
            oldSelResult = IsSel;
        }
    }
}
