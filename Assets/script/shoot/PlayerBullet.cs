using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float bulletSpeed = 30f; // 玩家子弹速度
    public float lifeTime = 5f; // 子弹自动销毁时间

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // 沿子弹正方向发射（需确保子弹预制体朝向正确）
            rb.velocity = transform.forward * bulletSpeed;
        }
        // 自动销毁子弹，避免内存泄漏
        Destroy(gameObject, lifeTime);
    }

    // 处理碰撞逻辑
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy")) // 检测敌人标签
        {
            // 调用敌人的 TakeHit() 方法
            EnemyAI enemyAI = other.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.TakeHit();
            }
            gameObject.SetActive(false); // 隐藏子弹（替换销毁）
        }
    }
}