using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class TankBase : MonoBehaviour
{
    public int ATK;
    public int Def;
    public int MaxHP;
    public int CurrentHP;
    public int MoveSpeed = 10;
    public int TankRotateSpeed = 100;
    public int TurrentRotateSpeed = 100;

    public GameObject DeadEffect;
    public Transform TankTurrent;
    public abstract void Attack();

    public virtual void GotDamage(float fireTankATK)
    {
        int damage = Convert.ToInt32(fireTankATK - this.Def);
        if (damage < 0)
        {
            damage = 0;
        }
        CurrentHP -= damage;
        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            Die();
        }
    }


    public virtual void Die()
    {
        Destroy(this.gameObject);
        if (DeadEffect != null)
        {
            GameObject deadEffect = Instantiate(DeadEffect, transform.position, transform.rotation);
            SettingPanelScript.Instance.EnableSFXSettings(deadEffect);
        }
    }

}
