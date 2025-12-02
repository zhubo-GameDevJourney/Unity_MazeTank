using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorSetting : MonoBehaviour
{
    public Texture2D CursorTexture;
    // Start is called before the first frame update
    void Start()
    {
        //Cursor.visible = false; 
        //Cursor.lockState = CursorLockMode.Confined;
        Cursor.SetCursor(CursorTexture, Vector2.zero, CursorMode.Auto);

    }

    // Update is called once per frame
    void Update()
    {
    }
}
