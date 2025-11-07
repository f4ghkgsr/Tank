using UnityEngine;

/// <summary>
/// 坦克射击控制脚本
/// 核心功能：监听鼠标左键输入触发炮弹发射，控制射击间隔（射速），并同步播放射击音效
/// 依赖说明：需配合Bullet脚本（炮弹速度控制）、炮弹预制体及AudioSource组件使用
/// </summary>
public class TankShoot : MonoBehaviour
{
    [Header("发射基础设置")] // 在Unity编辑器中分组，集中管理发射相关参数
    public GameObject bulletPrefab; // 炮弹预制体（需拖入场景中配置好的炮弹预制体，包含Collider/Rigidbody等）
    public Transform firePoint; // 炮弹发射点（标记坦克炮口位置的空物体，决定炮弹生成位置和方向）
    public float bulletSpeed = 20f; // 炮弹发射后的飞行速度（单位：米/秒）
    public float fireRate = 0.5f; // 射击间隔时间（单位：秒），控制射速（0.5f即每秒2发）

    [Header("射击音效设置")] // 音效参数单独分组，区分功能模块，便于配置
    [Tooltip("射击时播放的音效文件（支持.mp3/.wav格式，拖入赋值即可）")]
    public AudioClip shootSoundClip; // 射击音效资源（如炮弹发射声、炮管轰鸣声）
    [Tooltip("挂载在坦克上的AudioSource组件，用于播放射击音效（可手动添加或自动创建）")]
    public AudioSource shootAudioSource; // 音效播放器组件（负责实际播放音效）

    private float _nextFireTime; // 下次可射击的时间戳（私有变量，控制射击间隔，避免连射）


    /// <summary>
    /// 每帧更新（监听输入，判断是否满足射击条件）
    /// 输入逻辑：鼠标左键按下（GetMouseButtonDown(0)）+ 已过射击间隔（Time.time >= _nextFireTime）
    /// </summary>
    void Update()
    {
        // 1. 监听鼠标左键输入（0代表左键）；2. 检查是否过了射击间隔（避免短时间内连续发射）
        if (Input.GetMouseButtonDown(0) && Time.time >= _nextFireTime)
        {
            Fire(); // 执行发射逻辑
            _nextFireTime = Time.time + fireRate; // 更新下次可射击时间（当前时间 + 射击间隔）
        }
    }


    /// <summary>
    /// 核心发射逻辑：实例化炮弹、设置炮弹速度、播放射击音效
    /// 包含完整的空引用校验，避免因配置缺失导致的报错
    /// </summary>
    private void Fire()
    {
        // --------------- 1. 前置校验：确保关键资源已配置 ---------------
        // 校验炮弹预制体是否赋值（无预制体则无法生成炮弹，输出错误日志）
        if (bulletPrefab == null)
        {
            Debug.LogError("TankShoot: 请在Inspector中为「bulletPrefab」赋值（拖拽炮弹预制体）！");
            return; // 终止后续逻辑，避免空引用崩溃
        }

        // 校验发射点是否赋值（无发射点则无法确定炮弹生成位置，输出错误日志）
        if (firePoint == null)
        {
            Debug.LogError("TankShoot: 请在Inspector中为「firePoint」赋值（拖拽标记炮口的空物体）！");
            return;
        }


        // --------------- 2. 实例化炮弹（生成炮弹对象） ---------------
        GameObject bullet = Instantiate(
            bulletPrefab, // 要实例化的预制体
            firePoint.position, // 炮弹生成位置（与发射点位置一致）
            firePoint.rotation * Quaternion.Euler(270, 0, 0) // 炮弹旋转：基于发射点方向，额外绕X轴转270°（适配炮弹模型朝向，避免生成时歪掉）
        );


        // --------------- 3. 为炮弹设置飞行速度（调用Bullet脚本的方法） ---------------
        // 获取实例化炮弹上的Bullet脚本（负责控制炮弹速度和碰撞逻辑）
        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            // 调用Bullet脚本的SetSpeed方法，传递发射方向（发射点前方）和速度
            bulletScript.SetSpeed(firePoint.forward, bulletSpeed);
        }
        else
        {
            // 若炮弹预制体缺少Bullet脚本，输出错误日志并销毁无效炮弹（避免内存泄漏）
            Debug.LogError("TankShoot: 炮弹预制体「" + bulletPrefab.name + "」缺少Bullet脚本，请挂载后再使用！");
            Destroy(bullet); // 销毁未配置好的炮弹
            return;
        }


        // --------------- 4. 播放射击音效（同步发射动作） ---------------
        // 校验音效播放器和音效文件是否都已配置
        if (shootAudioSource != null && shootSoundClip != null)
        {
            shootAudioSource.clip = shootSoundClip; // 将音效文件关联到播放器
            shootAudioSource.Play(); // 播放射击音效
        }
        // 单独处理播放器缺失的情况（输出警告，提示配置）
        else if (shootAudioSource == null)
        {
            Debug.LogWarning("TankShoot: 请在Inspector中为「shootAudioSource」赋值（拖拽AudioSource组件）！");
        }
        // 单独处理音效文件缺失的情况（输出警告，提示配置）
        else if (shootSoundClip == null)
        {
            Debug.LogWarning("TankShoot: 请在Inspector中为「shootSoundClip」赋值（拖拽射击音效文件）！");
        }
    }
}