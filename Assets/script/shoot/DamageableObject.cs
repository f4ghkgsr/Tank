using UnityEngine;

/// <summary>
/// 可受伤害对象的基类（抽象通用逻辑）
/// 封装所有可受伤害实体（如坦克、敌人等）的通用受击逻辑，例如：无敌时间（扣血CD）管理
/// 子类可通过继承此类复用基础受击逻辑，并通过重写方法扩展自身特有逻辑
/// </summary>
public class DamageableObject : MonoBehaviour
{
    [Header("通用受击设置")] // 在Unity编辑器中对字段分组，方便所有子类统一配置通用属性
    public float invincibleTime = 1f; // 两次受击之间的最小间隔时间（无敌时间/扣血CD），防止短时间内连续扣血
    protected float _lastDamageTime; // 上次受到伤害的时间戳（用于计算是否过了无敌时间）
    // protected修饰符：允许子类访问此变量，同时限制外部直接修改，保证数据安全性


    /// <summary>
    /// 检查当前是否可以承受伤害（是否过了无敌时间）
    /// 保护方法：仅当前类和子类可调用，封装判断逻辑
    /// </summary>
    /// <returns>true=可以受伤害（已过无敌时间）；false=不可受伤害（仍在无敌时间内）</returns>
    protected bool CheckCanTakeDamage()
    {
        // 计算当前时间与上次受击时间的差值：若大于无敌时间，则允许受伤害
        return Time.time - _lastDamageTime > invincibleTime;
    }


    /// <summary>
    /// 受击处理的基础方法（虚方法，允许子类重写）
    /// 基类中仅实现通用逻辑：更新上次受击时间（重置无敌时间CD）
    /// 子类可重写此方法添加自身特有逻辑（如扣血、播放特效等）
    /// </summary>
    public virtual void TakeDamage()
    {
        // 将当前时间记录为上次受击时间，用于后续无敌时间判断
        _lastDamageTime = Time.time;
    }
}