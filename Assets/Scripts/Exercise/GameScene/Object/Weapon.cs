using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject Ammunition;
    public Transform[] FirePoint;

    public TankBase ThisWeaponOwner;


    public void SetWeaponOwner(TankBase tank)
    {
        ThisWeaponOwner = tank;

    }
    public void Fire()
    {
        foreach (Transform point in FirePoint)
        {
            GameObject ammobj = Instantiate(Ammunition, point.position, point.rotation);
            //设置弹药的发射者
            ammobj.GetComponent<Ammunition>().SetFireTankInfo(ThisWeaponOwner);
        }
    }
}
