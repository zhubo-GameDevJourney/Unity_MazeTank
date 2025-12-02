using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTank : TankBase
{
    [Header("巡逻")]
    //巡逻点设置
    public Transform[] RandomPatrolPos;
    //下一个巡逻点
    private Transform NextPatrolPos;

    [Space()]
    [Header("攻击")]
    public Transform PlayerPos;
    public float AttackDistance = 10f;
    public float AttackInterval = 2f;
    private float AttackTimer = 0f;
    [Space()]
    public Transform[] FirePoint;
    public GameObject Ammunition;

    [Space()]
    [Header("Tank血条")]
    public float HPShowTime = 3f;
    private float HPShowTimer = 0f;
    private Texture HPBack;
    private Texture HPFront;
    public Texture CustomHPBack;
    public Texture CustomHPFront;
    public float HPBarWidth = 125;
    public float HPBarHeight = 20;
    public float HPBarYOffset = 80;
    private Rect HPBarBackRect;
    private Rect HPBarFrontRect;
    private Vector3 ScreenPoint;
    private float ScaleFactor = 1f;
    private static EnemyHPAssets enemyHPAssets;
    public override void Attack()
    {
        foreach (var pos in FirePoint)
        {
            GameObject ammunition = Instantiate(Ammunition, pos.transform.position, pos.transform.rotation);
            //这里武器没有脚本需要手动设置弹药的发射者
            ammunition.GetComponent<Ammunition>().SetFireTankInfo(this);
        }
    }

    void Start()
    {
        //初始化巡逻点
        GetPatrolPos();

        //加载血条资源
        if (enemyHPAssets == null)
        {
            enemyHPAssets = Resources.Load<EnemyHPAssets>("EnemyHPAssets");
            if (enemyHPAssets == null)
            {
                Debug.LogError("无法加载EnemyHPAssets资源，请确保资源存在于Resources文件夹内");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (RandomPatrolPos[0] == null || RandomPatrolPos[1] == null)
        {
            Debug.Log("请设置巡逻点");
        }
        else
        {
            //tank朝向下一个巡逻点移动
            transform.LookAt(NextPatrolPos);
            transform.Translate(Vector3.forward * MoveSpeed * Time.deltaTime);
            //当到达巡逻点时，获取下一个巡逻点
            if (Vector3.Distance(transform.position, NextPatrolPos.position) < 0.05f) //当认为到达巡逻点时开始随机，当随机点与当前点过近时，重新随机
            {
                GetPatrolPos();
            }
        }


        if (PlayerPos == null)
        {
            Debug.Log("请设置玩家位置");
        }
        else
        {
            //敌人炮台朝向玩家
            TankTurrent.LookAt(PlayerPos);
            //当玩家进入攻击范围时，开始攻击
            if (Vector3.Distance(transform.position, PlayerPos.position) < AttackDistance)
            {
                //攻击间隔计时
                AttackTimer += Time.deltaTime;
                if (AttackTimer > AttackInterval)
                {
                    Attack();
                    AttackTimer = 0f;
                }
            }

        }

        if (HPShowTimer > 0f)
        {
            HPShowTimer -= Time.deltaTime;
        }

    }

    /// <summary>
    /// 随机下一个巡逻点
    /// </summary>
    private void GetPatrolPos()
    {
        if (RandomPatrolPos.Length == 0)
        {
            return;
        }

        NextPatrolPos = RandomPatrolPos[Random.Range(0, RandomPatrolPos.Length)];
    }

    private void OnGUI()
    {
        if (HPShowTimer <= 0f)
        {
            return;
        }
        //加载血条材质
        HPBack = CustomHPBack != null ? CustomHPBack : enemyHPAssets?.HPBack;
        HPFront = CustomHPFront != null ? CustomHPFront : enemyHPAssets?.HPFront;

        //获取敌人在屏幕上的坐标
        ScreenPoint = Camera.main.WorldToScreenPoint(transform.position);

        //按距离调整血条大小距离
        if (ScreenPoint.z < 0f) // 在摄像机后面则不绘制
            return;
        else if (ScreenPoint.z < 10f)
        {
            ScaleFactor = 1f;
        }
        else if (ScreenPoint.z < 50f)
        {
            ScaleFactor = 10f / ScreenPoint.z;
        }
        else
        {
            return;
        }

        //转换坐标，屏幕坐标y轴转换为GUI的y轴值
        ScreenPoint.y = Screen.height - ScreenPoint.y;

        //获取血条Rect
        HPBarBackRect.x = ScreenPoint.x - HPBarWidth * ScaleFactor / 2;
        HPBarBackRect.y = ScreenPoint.y - HPBarYOffset;
        HPBarBackRect.width = HPBarWidth * ScaleFactor;
        HPBarBackRect.height = HPBarHeight * ScaleFactor;
        //绘制血条背景
        GUI.DrawTexture(HPBarBackRect, HPBack, ScaleMode.StretchToFill);

        //更新血条长度
        HPBarFrontRect = HPBarBackRect;
        HPBarFrontRect.width = (float)CurrentHP / MaxHP * HPBarWidth * ScaleFactor;
        //绘制血条前景
        GUI.DrawTexture(HPBarFrontRect, HPFront, ScaleMode.StretchToFill);
    }

    public override void GotDamage(float fireTankATK)
    {
        base.GotDamage(fireTankATK);
        //受伤后重置血条显示Timer为设置时间
        HPShowTimer = HPShowTime;

    }

    public override void Die()
    {
        base.Die();
        GameSceneUI.Instance.UpdateScore(10);
    }
}
