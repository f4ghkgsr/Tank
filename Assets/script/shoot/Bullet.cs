using UnityEngine;

/// <summary>
/// 炮弹逻辑脚本
/// 功能：控制炮弹直线飞行、检测碰撞并销毁
/// </summary>
public class Bullet : MonoBehaviour
{
    [Header("碰撞设置")]
    [Tooltip("炮弹销毁延迟（碰撞后多久消失，0则立即消失）")]
    public float destroyDelay = 0f;
    [Tooltip("需要检测的碰撞标签（边界围墙/障碍物的标签）")]
    public string[] targetTags = { "Boundary", "Obstacle" }; // 可自定义标签

    private Vector3 _moveDirection; // 炮弹飞行方向
    private float _moveSpeed;       // 炮弹飞行速度
   
    /// <summary>
    /// 设置炮弹飞行参数（由坦克射击脚本调用）
    /// </summary>
    public void SetSpeed(Vector3 direction, float speed)
    {
        _moveDirection = direction; // 炮筒前向方向
        _moveSpeed = speed;         // 设定速度
    }

    void Update()
    {
        // 直线移动（每帧按方向和速度移动）
        transform.Translate(_moveDirection * _moveSpeed * Time.deltaTime, Space.World);
    }

    /// <summary>
    /// 碰撞检测（当炮弹触发其他碰撞体时调用）
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        // 检查碰撞对象的标签是否在目标标签列表中
        foreach (string tag in targetTags)
        {
            if (other.CompareTag(tag))
            {
                // 碰撞到目标，销毁炮弹
                Destroy(gameObject, destroyDelay);
                return; // 退出循环，避免重复销毁
            }
        }
    }
}