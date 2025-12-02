using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.VirtualTexturing;


enum E_CustomSliderType
{
    Horizontal,
    Vertical
}
public class CustomSlider : GUICompoentCtler
{
    [SerializeField]
    private E_CustomSliderType Slidertype;

    [SerializeField]
    public float Value = 0;
    [SerializeField]
    private float LeftValue = 0;
    [SerializeField]
    private float RightValue = 1;
    [SerializeField]
    private GUIStyle ThumbStyle;


    private float PreviousValue;

    public event UnityAction<float> SliderValueChangeAction;

    private void Awake()
    {
        PreviousValue = Value;
    }
    protected override void StyleOffCompoent()
    {
        switch (Slidertype)
        {
            case E_CustomSliderType.Horizontal:
                Value = GUI.HorizontalSlider(ComponentRectGetter.ComponentRect, Value, LeftValue, RightValue);
                break;
            case E_CustomSliderType.Vertical:
                Value = GUI.VerticalSlider(ComponentRectGetter.ComponentRect, Value, LeftValue, RightValue);
                break;
        }
        if (Value != PreviousValue)
        {
            SliderValueChangeAction?.Invoke(Value);
            PreviousValue = Value;
        }


    }

    protected override void StyleOnCompoent()
    {
        switch (Slidertype)
        {
            case E_CustomSliderType.Horizontal:
                Value = GUI.HorizontalSlider(ComponentRectGetter.ComponentRect, Value, LeftValue, RightValue, guiStyle, ThumbStyle);
                break;
            case E_CustomSliderType.Vertical:
                Value = GUI.VerticalSlider(ComponentRectGetter.ComponentRect, Value, LeftValue, RightValue, guiStyle, ThumbStyle);
                break;
        }
        if (Value != PreviousValue)
        {
            SliderValueChangeAction?.Invoke(Value);
            PreviousValue = Value;
        }
    }
}
