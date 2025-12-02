using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammunition : MonoBehaviour
{
    public float Speed = 50f;
    public TankBase FireTank;

    public GameObject BoomEffect;

    private void Update()
    {
        transform.Translate(Vector3.forward * Speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Environment") || other.CompareTag("Destructible") ||
            FireTank.CompareTag("Enemy") && other.CompareTag("Player") ||
            FireTank.CompareTag("Player") && other.CompareTag("Enemy") /*限定敌人击中玩家，玩家击中敌人两种情况*/
            ) 
        {
           if( other.GetComponent<TankBase>() is TankBase targetTankBase)
            {
                targetTankBase.GotDamage(FireTank);
            }

            //击中爆炸效果
            GameObject boomEffect = Instantiate(BoomEffect, transform.position, transform.rotation);
            SettingPanelScript.Instance.EnableSFXSettings(boomEffect);
            Destroy(gameObject);

        }
    }

    public void SetFireTankInfo(TankBase tank)
    {
        FireTank = tank;

    }
}
