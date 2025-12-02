using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum EAbilityType
{
    HP,
    MaxHP,
    ATK,
    DEF,
}
public class GetAbility : MonoBehaviour
{
    public EAbilityType CollectibleType = EAbilityType.ATK;
    public GameObject Effect;
    public int AbilityAmount;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            //添加属性，更新效果UI
            PlayerCtl playerCtl = other.GetComponent<PlayerCtl>();
            switch (CollectibleType)
            {
                case EAbilityType.HP:
                    playerCtl.CurrentHP += AbilityAmount;
                    if(playerCtl.CurrentHP > playerCtl.MaxHP)
                    {
                        playerCtl.CurrentHP = playerCtl.MaxHP;
                    }
                    GameSceneUI.Instance.UpdateHP(playerCtl.CurrentHP, playerCtl.MaxHP);
                    break;
                case EAbilityType.MaxHP:
                    playerCtl.MaxHP += AbilityAmount;
                    GameSceneUI.Instance.UpdateHP(playerCtl.CurrentHP, playerCtl.MaxHP);
                    break;
                case EAbilityType.ATK:
                    playerCtl.ATK += AbilityAmount;
                    break;
                case EAbilityType.DEF:
                    playerCtl.Def += AbilityAmount;
                    break;
            }
            //播放特效,更新音效设置
            GameObject effect = Instantiate(Effect, this.transform.position, transform.rotation);
            SettingPanelScript.Instance.EnableSFXSettings(effect);

            //删除Icon
            Destroy(this.gameObject);
        }
    }
}
