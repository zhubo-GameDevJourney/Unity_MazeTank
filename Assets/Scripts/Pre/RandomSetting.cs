using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RandomSetting : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int a = Random.Range(0, 100);
        float b = Random.Range(0.5f, 1f);

        UnityAction<int, float> randomEvent = (x, y) =>
        {
            Debug.Log($"Random int: {x}, Random float: {y}");
        };
        randomEvent(a, b);

        UnityAction action1 = () =>
        {
            Debug.Log("ÎÞ²ÎÎ¯ÍÐ");
        };
        action1();

        System.Func<int, int> func1 = (x) =>
        { return x; };
        int result = func1(10);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
