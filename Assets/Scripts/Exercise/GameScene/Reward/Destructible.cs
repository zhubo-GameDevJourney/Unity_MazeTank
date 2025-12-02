using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public GameObject[] Collectibles;
  
    public GameObject DestryEffect;

    private void OnTriggerEnter(Collider other)
    {
        int roll = Random.Range(0, 100);
        //创建掉落物
        if (roll < 50)
        {
            int collectibleIndex = Random.Range(0, Collectibles.Length);
            Instantiate(Collectibles[collectibleIndex], transform.position, transform.rotation);
        }

        //Instantiate击毁特效
        GameObject effect = Instantiate(DestryEffect, transform.position, transform.rotation);
        SettingPanelScript.Instance.EnableSFXSettings(effect);

        Destroy(this.gameObject);

    }

}
