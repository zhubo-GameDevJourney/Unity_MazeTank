using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomLabel : GUICompoentCtler
{
    protected override void StyleOffCompoent()
    {
        GUI.Label(ComponentRectGetter.ComponentRect, Contents);
    }

    protected override void StyleOnCompoent()
    {
        GUI.Label(ComponentRectGetter.ComponentRect, Contents,guiStyle);
    }
}
