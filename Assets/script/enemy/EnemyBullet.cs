using UnityEngine;

/// <summary>
/// 敌人子弹控制脚本
/// 负责敌人子弹的飞行、碰撞检测、对玩家造成伤害及自动销毁逻辑
/// </summary>
public class EnemyBullet : MonoBehaviour
{
    [Header("子弹基础设置")] // 在Unity编辑器中分组显示，方便配置参数
    public int damage = 20; // 子弹命中玩家时造成的伤害值
    public float bulletSpeed = 25f; // 子弹飞行速度（单位：米/秒）
    public float lifeTime = 5f; // 子弹存在的最大时间（超过后自动销毁，防止内存泄漏）

    private Rigidbody rb; // 子弹的刚体组件（用于控制物理运动）


    /// <summary>
    /// 脚本启动时初始化（仅执行一次）
    /// 主要功能：获取刚体组件、设置初速度、设置自动销毁
    /// </summary>
    void Start()
    {
        // 获取当前物体上的Rigidbody组件（需确保子弹预制体已添加Rigidbody）
        rb = GetComponent<Rigidbody>();

        // 若成功获取刚体组件，则设置子弹飞行方向和速度
        if (rb != null)
        {
            // 沿子弹自身的forward方向（发射方向）移动，速度 = 设定的bulletSpeed
            rb.velocity = transform.forward * bulletSpeed;
        }
        else
        {
            // 若未获取到刚体，输出警告（方便调试）
            Debug.LogWarning("EnemyBullet: 子弹对象未添加Rigidbody组件，无法移动！");
        }

        // 设置子弹自动销毁时间（即使未命中任何物体，也会在lifeTime秒后销毁）
        Destroy(gameObject, lifeTime);
    }


    /// <summary>
    /// 碰撞检测：当子弹与其他物体发生碰撞时触发
    /// 主要功能：检测是否命中玩家，若命中则造成伤害并销毁子弹
    /// </summary>
    /// <param name="collision">碰撞信息（包含碰撞的对象、接触点等数据）</param>
    void OnCollisionEnter(Collision collision)
    {
        // 检测碰撞的物体是否是玩家（通过标签"player"判断，需确保玩家标签正确设置）
        if (collision.collider.CompareTag("player"))
        {
            // 从玩家对象上获取TankHealth组件（玩家生命值管理脚本）
            TankHealth playerHealth = collision.collider.GetComponent<TankHealth>();

            // 若成功获取到玩家的生命值组件，则对玩家造成伤害
            if (playerHealth != null)
            {
                // 调用TankHealth的带参数伤害方法，传递当前子弹的伤害值
                playerHealth.TakeDamage(damage);
            }
            else
            {
                // 若未获取到玩家生命值组件，输出警告（方便调试）
                Debug.LogWarning("EnemyBullet: 玩家对象未挂载TankHealth组件，无法造成伤害！");
            }

            // 命中玩家后立即销毁子弹（避免子弹穿透或重复造成伤害）
            Destroy(gameObject);
        }
        // 注意：若需要处理子弹命中其他物体（如障碍物）的逻辑，可在此处添加else if判断
        // 例如：else if (collision.collider.CompareTag("Obstacle")) { Destroy(gameObject); }
    }
}