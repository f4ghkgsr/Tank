using UnityEngine;

/// <summary>
/// 障碍物脚本（继承自可受伤害基类DamageableObject）
/// 核心功能：实现障碍物被炮弹击中一定次数后隐藏（而非销毁），支持游戏重置时恢复初始状态
/// 继承说明：复用基类的无敌时间（受击CD）逻辑，避免短时间内被多枚炮弹连续击中导致计数错误
/// </summary>
public class Obstacle : DamageableObject
{
    [Header("障碍物设置")]
    public int requiredHits = 3; // 摧毁障碍物所需的炮弹命中次数（默认3发）
    private int _hitCount; // 记录当前已被击中的次数（私有变量，仅内部维护）

    // 初始激活状态缓存：记录障碍物初始是否激活（用于重置时恢复原始状态）
    private bool _isActiveInitially;


    /// <summary>
    /// 脚本启动时初始化（仅执行一次）
    /// 主要功能：记录障碍物初始激活状态（是否显示），为后续重置做准备
    /// </summary>
    private void Start()
    {
        // 缓存初始激活状态（游戏启动时障碍物是否可见）
        // 例如：有些障碍物可能初始隐藏，重置时需保持隐藏状态
        _isActiveInitially = gameObject.activeSelf;
    }


    /// <summary>
    /// 触发器碰撞检测：当其他物体进入障碍物的触发器时触发
    /// 主要功能：检测是否被玩家炮弹（标签"Bullet"）击中，处理击中逻辑
    /// 注意：需确保障碍物的Collider组件勾选"Is Trigger"，且炮弹有Rigidbody组件
    /// </summary>
    /// <param name="other">进入触发器的物体的碰撞器</param>
    private void OnTriggerEnter(Collider other)
    {
        // 仅响应标签为"Bullet"的物体（玩家发射的炮弹）
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject); // 击中后销毁炮弹（避免炮弹持续存在）

            // 调用基类的CheckCanTakeDamage()检查是否过了受击CD
            // 防止同一帧内被多枚炮弹击中导致计数异常（如炮弹集群同时命中）
            if (CheckCanTakeDamage())
            {
                TakeDamage(); // 执行受击处理逻辑
            }
        }
    }


    /// <summary>
    /// 重写父类的受击处理方法（核心逻辑）
    /// 功能：累计击中次数，达到所需次数时隐藏障碍物（而非销毁，支持重置）
    /// </summary>
    public override void TakeDamage()
    {
        base.TakeDamage(); // 调用父类方法，更新上次受击时间（重置受击CD）

        _hitCount++; // 累计击中次数

        // 当击中次数达到所需次数时，隐藏障碍物
        if (_hitCount >= requiredHits)
        {
            // 关键设计：用SetActive(false)隐藏而非Destroy销毁
            // 原因：Destroy会彻底删除对象，无法在游戏重置时恢复；隐藏则保留对象，便于重置
            gameObject.SetActive(false);
        }
    }


    /// <summary>
    /// 重置障碍物状态（供GameReset等重置脚本调用）
    /// 功能：恢复初始击中次数和激活状态，使障碍物回到游戏开始时的状态
    /// </summary>
    public void ResetObstacle()
    {
        _hitCount = 0; // 重置击中次数为0（恢复未被击中状态）
        // 恢复初始激活状态（如果初始是显示的则显示，如果初始隐藏则保持隐藏）
        gameObject.SetActive(_isActiveInitially);
    }
}