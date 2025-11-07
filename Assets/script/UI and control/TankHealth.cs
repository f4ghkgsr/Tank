using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 坦克生命值管理脚本
/// 继承自DamageableObject，复用通用伤害逻辑（如扣血CD、无敌时间等）
/// 主要功能：处理坦克碰撞边界/障碍物的扣血、敌人子弹伤害，同步血条UI显示与位置跟随
/// </summary>
public class TankHealth : DamageableObject
{
    [Header("坦克生命设置")] // 在Unity编辑器中对字段进行分组，方便配置
    public int maxHealth = 100; // 坦克的最大生命值上限
    public int damagePerHit = 10; // 每次碰撞边界或障碍物时的固定扣血量

    [Header("血条UI设置")] // UI相关字段单独分组，区分功能模块
    public Slider healthSlider; // 关联场景中的Slider组件（用于显示生命值）
    public Vector3 uiOffset = new Vector3(0, -1.0f, 0); // 血条相对于坦克的位置偏移（Y为负表示在坦克正下方）
    public int _currentHealth; // 坦克当前的实时生命值

    // 死亡状态标记：防止重复触发死亡逻辑（如多次扣血导致重复调用死亡处理）
    private bool _isDead = false;

    private Transform _tankTransform; // 缓存坦克自身的Transform组件
    // 缓存原因：避免在Update等高频调用中重复GetComponent<Transform>()，提升性能


    /// <summary>
    /// 脚本启动时初始化数据（仅执行一次）
    /// </summary>
    void Start()
    {
        // 缓存坦克的Transform（当前脚本挂载在坦克对象上，transform即坦克的位置/旋转组件）
        _tankTransform = transform;

        // 初始化当前生命值为最大值（满血状态）
        _currentHealth = maxHealth;

        // 初始化死亡状态为false（未死亡）
        _isDead = false;

        // 若血条组件已在Inspector中关联，则初始化血条参数
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth; // 血条最大值与坦克最大生命值同步
            healthSlider.value = _currentHealth; // 血条初始值设为满生命值
        }
        else
        {
            Debug.LogWarning("TankHealth: 未关联healthSlider组件，血条将无法显示！");
        }
    }


    /// <summary>
    /// 每帧结束后更新血条位置（LateUpdate确保在坦克移动后执行，避免位置偏差）
    /// </summary>
    void LateUpdate()
    {
        // 若血条组件未关联，则不执行后续逻辑
        if (healthSlider == null) return;

        // 更新血条父物体的位置：坦克位置 + 偏移量（使血条固定显示在坦克下方）
        // 注意：通常血条的父物体是Canvas的子对象，需确保Canvas渲染模式为"World Space"
        healthSlider.transform.parent.position = _tankTransform.position + uiOffset;

        // 血条始终面向主相机（避免因视角旋转导致血条侧翻、显示不全）
        healthSlider.transform.parent.LookAt(Camera.main.transform);
    }


    /// <summary>
    /// 当坦克与其他物体发生碰撞时触发（物理碰撞检测）
    /// </summary>
    /// <param name="collision">碰撞信息（包含碰撞对象、接触点等数据）</param>
    private void OnCollisionEnter(Collision collision)
    {
        // 判断碰撞的物体是否是"Boundary"（边界）或"Obstacle"（障碍物）
        if (collision.collider.CompareTag("Boundary") || collision.collider.CompareTag("Obstacle"))
        {
            // 调用父类DamageableObject的CheckCanTakeDamage()方法，判断是否过了扣血CD（避免连续碰撞疯狂扣血）
            if (CheckCanTakeDamage())
            {
                TakeDamage(); // 执行扣血逻辑
            }
        }
    }


    /// <summary>
    /// 重写父类的TakeDamage方法，实现坦克碰撞边界/障碍物时的扣血逻辑
    /// </summary>
    public override void TakeDamage()
    {
        // 调用父类的TakeDamage()，更新上次扣血时间（重置扣血CD）
        base.TakeDamage();

        // 计算扣血后的当前生命值：用Mathf.Max确保生命值不会小于0（最低为0）
        _currentHealth = Mathf.Max(0, _currentHealth - damagePerHit);

        // 同步更新血条UI显示
        UpdateHealthSlider();

        // 若生命值归0且未标记死亡，则触发死亡逻辑
        if (_currentHealth <= 0 && !_isDead)
        {
            HandleDeath();
        }
    }


    /// <summary>
    /// 带参数的伤害处理方法（供敌人子弹调用，支持自定义伤害值）
    /// </summary>
    /// <param name="customDamage">自定义伤害值（如敌人子弹的伤害）</param>
    public void TakeDamage(int customDamage)
    {
        // 若处于无敌状态（未过扣血CD）或已死亡，则不处理伤害
        if (!CheckCanTakeDamage() || _isDead)
            return;

        // 调用父类方法更新扣血CD
        base.TakeDamage();

        // 扣除自定义伤害值，确保生命值不小于0
        _currentHealth = Mathf.Max(0, _currentHealth - customDamage);

        // 同步更新血条UI
        UpdateHealthSlider();

        // 若生命值归0且未标记死亡，触发死亡逻辑
        if (_currentHealth <= 0 && !_isDead)
        {
            HandleDeath();
        }
    }


    /// <summary>
    /// 更新血条UI的显示数值（同步当前生命值）
    /// </summary>
    public void UpdateHealthSlider()
    {
        // 若血条组件已关联，则更新其显示值
        if (healthSlider != null)
        {
            healthSlider.value = _currentHealth;
        }
    }


    /// <summary>
    /// 处理坦克死亡逻辑（生命值归0时调用）
    /// </summary>
    private void HandleDeath()
    {
        _isDead = true; // 标记为已死亡，防止重复处理

        // 可在此处添加死亡相关逻辑，例如：
        // 1. 禁用坦克移动控制：GetComponent<TankMove>().enabled = false;
        // 2. 播放死亡特效：Instantiate(deathEffect, transform.position, Quaternion.identity);
        // 3. 触发游戏结束UI：FindObjectOfType<PlayerDeathUI>().PlayerDie();

        Debug.Log("坦克已被摧毁！");
    }


    /// <summary>
    /// 重置生命值（供游戏重置时调用，恢复满血状态）
    /// </summary>
    public void ResetHealth()
    {
        _currentHealth = maxHealth; // 恢复生命值为最大值
        _isDead = false; // 重置死亡状态
        UpdateHealthSlider(); // 同步更新血条显示
    }
}