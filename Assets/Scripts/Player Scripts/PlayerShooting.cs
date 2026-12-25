using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 安德鲁的攻击脚本（射击，切枪，装弹）
/// </summary>
public class PlayerShooting : MonoBehaviour
{
    //资源
    public GameObject[] bullects;//0.Pistol/Ak/MG 1.Snipe 2. ShotGun 3.Cr
    public GameObject[] turrets;
    public AudioClip[] shootClips;
    //引用
    public GameObject[] weapons;
    public AudioSource audioSource;
    public GameObject lineLeft;
    public GameObject lineRight;
    //属性
    public float maxInaccuracy;//最大不精确度
    public float recoilForce;//后坐力(攻击中，影响射击精度)
    public float destabilization;//不稳定性(在所有情况下都会影响精度]
    public float aimingDeSpeed;//瞄准精度减少速度
    public float minInaccuracy;//最小不精确度
    public float attackCD;//击cD
    public int magazine;//弹夹中子弹数量
    public int totalBullects;//全部弹药 
    public float reload;//装弹时间
    public float weight;//枪重
    public int repulsion;//子弹击退力
    //当前属性
    private float curInaccuracy;//当前不精确度
    private float curStabil;//当前稳定性
    public int curMagazine;//当前弹夹里的子弹数量
    private float curAttackCD;//攻击cD
    public float  curReload;//装单cD
    public int curBullects;//当前全部的子弹数量
    public bool hasTurret;//有炮塔
    public int curMine;//当前地雷数量
    public int mines;//当前可持有的最大地雷数量


    // Start is called before the first frame update
    void Start()
    {
        hasTurret=true;
        mines=curMine = 3;
    }

    // Update is called once per frame
    void Update()
    {

    }


    }


public struct WeaponProperties
{
    public float minInaccuracy;
    public float maxInaccuracy;//最大不精确度
    public float recoilForce;//后坐力(攻击中，影响射击精度)
    public float destabilization;//不稳定性(在所有情况下都会影响精度]
    public float aimingDeSpeed;//瞄准精度减少速度
    public float attackCD;//击cD
    public int magazine;//弹夹中子弹数量
    public int totalBullects;//全部弹药 
    public float reload;//装弹时间
    public float weight;//枪重
    public int repulsion;//子弹击退力
}