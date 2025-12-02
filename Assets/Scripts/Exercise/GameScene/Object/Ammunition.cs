using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammunition : MonoBehaviour
{
    public float Speed = 50f;
    public string FireTankTag;
    public float FireTankATK;
    public bool IsProcessed;

    public GameObject BoomEffect;

    private void Update()
    {
        transform.Translate(Vector3.forward * Speed * Time.deltaTime);
        //超出范围销毁子弹
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //目标被销毁后，子弹不再处理碰撞，目标设定Destroy后会有一个短暂的时间存在，同时其会被置为null
        if (other == null || IsProcessed)
            return;
        //防止多次触发
        IsProcessed = true;

        if (other.CompareTag("Environment") || other.CompareTag("Destructible"))
        {
            HitEffect();
            Destroy(gameObject);
        }
        else if(FireTankTag == "Player" && other.CompareTag("Enemy") ||
           FireTankTag == "Enemy" && other.CompareTag("Player") /*限定敌人击中玩家，玩家击中敌人两种情况*/
           )
        {
            if (other.GetComponent<TankBase>() is TankBase targetTankBase)
            {
                targetTankBase.GotDamage(FireTankATK);
            }
            HitEffect();
            Destroy(gameObject);
        }

    }

    public void SetFireTankInfo(TankBase tank)
    {
        FireTankTag = tank.tag;
        FireTankATK = tank.ATK;
    }

    private void HitEffect()
    {
        GameObject boomEffect = Instantiate(BoomEffect, transform.position, transform.rotation);
        SettingPanelScript.Instance.EnableSFXSettings(boomEffect);

    }
}
