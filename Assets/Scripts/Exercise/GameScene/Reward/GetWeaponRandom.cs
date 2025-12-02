using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetWeaponRandom : MonoBehaviour
{
    public GameObject[] Weapons;
    public GameObject GetEffect;

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            //获取玩家脚本
            PlayerCtl player = other.gameObject.GetComponent<PlayerCtl>();
            //随机更换武器
            int index = Random.Range(0, Weapons.Length);
            player.ChangeWeapon(Weapons[index]);
            //播放奖励特效
            GameObject effectobj = Instantiate(GetEffect, this.transform.position, this.transform.rotation);
            SettingPanelScript.Instance.EnableSFXSettings(effectobj);
            //销毁奖励icon
            Destroy(this.gameObject);
        }
        else
        {
            return;
        }
    }
}
