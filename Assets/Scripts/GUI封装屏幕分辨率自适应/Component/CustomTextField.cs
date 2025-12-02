using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CustomTextField : GUICompoentCtler
{
    private string previousText;


    public event UnityAction<string> TextContentChangeAction;

    private void Awake()
    {
        previousText = Contents.text;
    }
    protected override void StyleOffCompoent()
    {
        Contents.text = GUI.TextField(ComponentRectGetter.ComponentRect, Contents.text);

        if (Contents.text != previousText)
        {
            TextContentChangeAction?.Invoke(Contents.text);
            previousText = Contents.text;
        }
    }

    protected override void StyleOnCompoent()
    {
        Contents.text = GUI.TextField(ComponentRectGetter.ComponentRect, Contents.text, guiStyle);
        if (Contents.text != previousText)
        {
            TextContentChangeAction?.Invoke(Contents.text);
            previousText = Contents.text;
        }
    }
}
