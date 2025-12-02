using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTw : TankBase
{
    public Transform[] FirePoint;
    public GameObject Ammunition;
    public float FireDelayTime;
    private float FireCount = 0;

    public override void Attack()
    {
        foreach (var pos in FirePoint)
        {
           GameObject ammunition =  Instantiate(Ammunition, pos.transform.position, pos.transform.rotation);
            //这里武器没有脚本需要手动设置弹药的发射者
            ammunition.GetComponent<Ammunition>().SetFireTankInfo(this);
        }
    }

    public override void GotDamage(float fireTankATK)
    {

    }

    private void Update()
    {
        FireCount += Time.deltaTime;
        if (FireCount > FireDelayTime)
        {
            Attack();
            FireCount = 0;
        }
    }
}
