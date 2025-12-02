using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtl : TankBase
{
    public Weapon CurrentWeapon;
    public Transform WeaponMount;
    public override void Attack()
    {
        if (CurrentWeapon != null)
        {
            CurrentWeapon.Fire();
        }
    }

    public override void GotDamage(float fireTankATK)
    {
        base.GotDamage(fireTankATK);
        GameSceneUI.Instance.UpdateHP(CurrentHP, MaxHP);
    }


    public override void Die()
    {
        //base.Die(); 
        //不要触发父类的Die方法，避免销毁玩家对象，改为触发游戏失败UI
        
        //暂停展示失败界面
        Time.timeScale = 0;
        LosePanel.Instance.ShowPanel();
    }

    void Update()
    {

        //玩家行为控制
        //WS控制Tank前后移动
        transform.Translate(Vector3.forward * Input.GetAxis("Vertical") * MoveSpeed * Time.deltaTime);
        //AD控制Tank左右旋转
        transform.Rotate(Vector3.up * Input.GetAxis("Horizontal") * TankRotateSpeed * Time.deltaTime);
        //鼠标控制炮台旋转
        TankTurrent.Rotate(Vector3.up * Input.GetAxis("Mouse X") * TurrentRotateSpeed * Time.deltaTime);

        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    public void ChangeWeapon(GameObject newWeaponPrefab)
    {
        if (CurrentWeapon != null)
        {
            Destroy(CurrentWeapon);
            CurrentWeapon = null;
        }
        //生成实例在挂载点
        GameObject weaponObj = Instantiate(newWeaponPrefab, WeaponMount, false);
        CurrentWeapon = weaponObj.GetComponent<Weapon>();

        //设置武器所属玩家
        CurrentWeapon.SetWeaponOwner(this);
    }
    }
