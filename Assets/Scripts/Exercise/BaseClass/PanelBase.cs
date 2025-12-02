using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelBase<T> : MonoBehaviour
    where T : MonoBehaviour
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        //单例模式实现
        if (_instance == null)
        {
            _instance = this as T;
            // DontDestroyOnLoad(gameObject); // 如需跨场景保持可启用
        }
        //在场景中有多个实例时，销毁多余的实例
        else if (_instance != this)
        {
            Destroy(gameObject); // 或 Destroy(this) / gameObject，根据需求
        }
    
    }

 
    protected virtual void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }

    public virtual void ShowPanel() => gameObject.SetActive(true);
    public virtual void HidePanel() => gameObject.SetActive(false);
}
