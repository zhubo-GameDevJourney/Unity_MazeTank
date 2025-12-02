using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomTexture : GUICompoentCtler
{
    [SerializeField]
    private ScaleMode scaleMode = ScaleMode.ScaleToFit;
    [SerializeField]
    private bool alphaBlend = true;
    protected override void StyleOffCompoent()
    {
        GUI.DrawTexture(ComponentRectGetter.ComponentRect, (Texture)Contents.image, scaleMode, alphaBlend);
    }

    protected override void StyleOnCompoent()
    {
        GUI.DrawTexture(ComponentRectGetter.ComponentRect, (Texture)Contents.image, scaleMode, alphaBlend);

    }
}
