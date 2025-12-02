using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleGroup : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private CustomToggle[] Toggles;

    private CustomToggle previousSelToggle;
    private void Start()
    {
        if (Toggles.Length == 0)
            return;

        for(int i = 0;i < Toggles.Length; i++)
        {
            CustomToggle currentToggle = Toggles[i];
            currentToggle.selResultChangeAction += (value) =>
            {
                if(value)
                {
                    for(int j = 0; j < Toggles.Length;j++)
                    {
                        if(Toggles[j] != currentToggle)
                        {
                            Toggles[j].IsSel = false;
                        }
                    }
                    previousSelToggle = currentToggle;
                }
                //如果当前取消选中的按钮为之前选择的按钮，则重新将其置为true，达到不能置false的功能
                else if(currentToggle == previousSelToggle)
                {
                    currentToggle.IsSel = true;
                }
            };
        }
    }
}
