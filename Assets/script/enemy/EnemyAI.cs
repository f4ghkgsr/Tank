using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敌人AI控制器：负责敌人的移动、旋转、攻击逻辑及状态管理
/// </summary>
public class EnemyAI : MonoBehaviour
{
    [Header("移动参数")]
    public float moveSpeed = 3f; // 移动速度
    public Vector2 stayAfterMove = new(1f, 3f); // 移动结束后停留的随机时间范围（最小，最大）

    [Header("旋转参数")]
    public float rotateSpeed = 90f; // 旋转速度（度/秒）
    public Vector2 stayAfterRotate = new(3f, 5f); // 旋转结束后停留的随机时间范围（最小，最大）

    [Header("攻击参数")]
    public float attackRange = 15f; // 攻击有效距离
    public float attackAngle = 70f; // 攻击有效角度（总角度）
    public float fireInterval = 1f; // 攻击间隔时间（秒）
    public float bulletSpeed = 25f; // 子弹飞行速度

    [Header("引用设置")]
    public GameObject bulletPrefab; // 子弹预制体
    public Transform firePoint; // 子弹发射点
    public Transform cannon; // 炮管模型（用于同步旋转）
    public Renderer tankRenderer; // 坦克渲染器（用于受击颜色变化）

    [Header("受击效果")]
    public Color hitColor = Color.red; // 受击时的显示颜色
    public float hitColorDuration = 2.5f; // 受击颜色持续时间（秒）

    [Header("调试颜色")]
    public Color muzzleDirColor = Color.green; // 炮口方向调试线颜色
    public Color bulletDirColor = Color.cyan; // 子弹轨迹调试线颜色
    public Color attackSectorColor = Color.red; // 攻击范围扇形调试颜色

    // 状态变量
    public bool isHit = false; // 是否处于受击状态
    private Color originalColor; // 坦克原始颜色（用于受击后恢复）
    private float hitColorTimer; // 受击颜色恢复计时器

    private NavMeshAgent navAgent; // 导航代理组件（用于自动寻路）
    private Transform player; // 玩家 Transform 引用
    // 敌人状态枚举：移动、移动后停留、旋转、旋转后停留、攻击
    private enum State { Move, StayAfterMove, Rotate, StayAfterRotate, Attack }
    private State currentState; // 当前状态
    private float stateTimer; // 状态计时器（用于停留状态）
    private float fireTimer; // 攻击计时器（用于控制攻击间隔）
    private Quaternion targetRotation; // 目标旋转角度（用于旋转状态）


    /// <summary>
    /// 初始化：获取组件、设置初始状态
    /// </summary>
    void Start()
    {
        // 获取导航代理组件并设置参数
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.speed = moveSpeed;
        navAgent.stoppingDistance = 0.5f; // 到达目标点的停止距离

        // 查找玩家（通过标签"player"）
        player = GameObject.FindGameObjectWithTag("player")?.transform;

        // 初始化炮管旋转（与发射点保持一致）
        if (cannon != null && firePoint != null)
        {
            cannon.rotation = firePoint.rotation;
        }

        // 记录坦克原始颜色
        if (tankRenderer != null)
        {
            originalColor = tankRenderer.material.color;
        }

        // 初始状态设为移动，并随机选择一个移动点
        currentState = State.Move;
        GoToRandomPoint();
    }


    /// <summary>
    /// 每帧更新：处理状态切换和行为逻辑
    /// </summary>
    void Update()
    {
        // 受击状态处理：停止所有AI行为，仅处理颜色恢复
        if (isHit)
        {
            if (tankRenderer != null)
            {
                hitColorTimer -= Time.deltaTime;
                // 颜色持续时间结束后恢复原始颜色
                if (hitColorTimer <= 0)
                {
                    tankRenderer.material.color = originalColor;
                }
            }
            return; // 受击时退出，停止其他AI逻辑
        }

        // 玩家不存在时不执行后续逻辑
        if (player == null) return;

        // 同步炮管与发射点的旋转（确保炮口朝向正确）
        SyncCannonRotation();

        // 根据当前状态执行对应更新逻辑
        switch (currentState)
        {
            case State.Move:
                UpdateMoveState();
                break;
            case State.StayAfterMove:
                UpdateStayAfterMoveState();
                break;
            case State.Rotate:
                UpdateRotateState();
                break;
            case State.StayAfterRotate:
                UpdateStayAfterRotateState();
                break;
            case State.Attack:
                UpdateAttackState();
                break;
        }

        // 玩家进入攻击范围时，切换到攻击状态
        if (currentState != State.Attack && IsPlayerInAttackArea())
        {
            currentState = State.Attack;
        }
    }


    /// <summary>
    /// 同步炮管与发射点的旋转（仅同步Y轴，保持水平旋转一致）
    /// </summary>
    void SyncCannonRotation()
    {
        if (cannon != null && firePoint != null)
        {
            cannon.rotation = Quaternion.Euler(
                cannon.eulerAngles.x, // 保持X轴旋转不变（炮管俯仰）
                firePoint.eulerAngles.y, // 同步Y轴旋转（水平转向）
                cannon.eulerAngles.z // 保持Z轴旋转不变
            );
        }
    }


    /// <summary>
    /// 受击处理逻辑：标记受击状态，停止行为，显示效果，延迟销毁
    /// </summary>
    public void TakeHit()
    {
        if (isHit) return; // 防止重复受击处理

        // 1. 标记为受击状态
        isHit = true;

        // 2. 停止导航代理（停止移动）
        if (navAgent != null)
        {
            navAgent.isStopped = true;
            navAgent.ResetPath(); // 清除当前路径
        }

        // 3. 显示受击颜色并设置恢复计时器
        if (tankRenderer != null)
        {
            tankRenderer.material.color = hitColor;
            hitColorTimer = hitColorDuration;
        }

        // 4. 延迟2.5秒后销毁敌人
        Destroy(gameObject, 2.5f);
    }


    /// <summary>
    /// 移动状态更新：到达目标点后切换到停留状态
    /// </summary>
    void UpdateMoveState()
    {
        // 路径计算完成且已到达目标点附近
        if (!navAgent.pathPending && navAgent.remainingDistance <= navAgent.stoppingDistance)
        {
            currentState = State.StayAfterMove;
            // 随机设置停留时间
            stateTimer = Random.Range(stayAfterMove.x, stayAfterMove.y);
        }
    }

    /// <summary>
    /// 移动后停留状态：计时结束后切换到旋转状态
    /// </summary>
    void UpdateStayAfterMoveState()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            currentState = State.Rotate;
            SetRandomRotation(); // 设置随机旋转目标
        }
    }

    /// <summary>
    /// 旋转状态更新：旋转到目标角度后切换到停留状态
    /// </summary>
    void UpdateRotateState()
    {
        // 平滑旋转到目标角度
        firePoint.rotation = Quaternion.RotateTowards(
            firePoint.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );

        // 旋转角度误差小于1度时，视为完成旋转
        if (Quaternion.Angle(firePoint.rotation, targetRotation) < 1f)
        {
            currentState = State.StayAfterRotate;
            // 随机设置旋转后停留时间
            stateTimer = Random.Range(stayAfterRotate.x, stayAfterRotate.y);
        }
    }

    /// <summary>
    /// 旋转后停留状态：计时结束后切换到移动状态
    /// </summary>
    void UpdateStayAfterRotateState()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            currentState = State.Move;
            GoToRandomPoint(); // 选择新的移动目标点
        }
    }

    /// <summary>
    /// 攻击状态更新：追踪玩家并按间隔发射子弹
    /// </summary>
    void UpdateAttackState()
    {
        // 玩家离开攻击范围时，切换回移动状态
        if (!IsPlayerInAttackArea())
        {
            currentState = State.Move;
            GoToRandomPoint();
            return;
        }

        // 计算目标位置（保持与发射点同一Y轴高度，避免垂直旋转）
        Vector3 targetPos = new Vector3(
            player.position.x,
            firePoint.position.y,
            player.position.z
        );
        // 发射点朝向玩家
        firePoint.LookAt(targetPos);

        // 攻击间隔计时
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0)
        {
            FireBullet(); // 发射子弹
            fireTimer = fireInterval; // 重置攻击间隔
        }
    }

    /// <summary>
    /// 随机选择一个导航点并移动
    /// </summary>
    void GoToRandomPoint()
    {
        // 在当前位置周围50米范围内随机生成一个点
        Vector3 randomDir = Random.insideUnitSphere * 50f;
        randomDir += transform.position;

        // 检测该点是否在导航网格上，且距离当前位置大于5米（避免原地移动）
        if (NavMesh.SamplePosition(randomDir, out NavMeshHit hit, 50f, 1) &&
            Vector3.Distance(transform.position, hit.position) > 5f)
        {
            navAgent.SetDestination(hit.position); // 设置导航目标
        }
        else
        {
            // 无法找到有效导航点时，切换到停留状态
            currentState = State.StayAfterMove;
            stateTimer = 1f;
        }
    }

    /// <summary>
    /// 设置随机旋转目标角度（仅Y轴随机旋转）
    /// </summary>
    void SetRandomRotation()
    {
        float randomY = Random.Range(0f, 360f); // 0-360度随机Y轴角度
        targetRotation = Quaternion.Euler(
            firePoint.eulerAngles.x, // 保持X轴角度不变
            randomY, // 应用随机Y轴角度
            firePoint.eulerAngles.z // 保持Z轴角度不变
        );
    }

    /// <summary>
    /// 检测玩家是否在攻击范围内（距离+角度双重判断）
    /// </summary>
    /// <returns>玩家是否在攻击范围内</returns>
    bool IsPlayerInAttackArea()
    {
        if (player == null || firePoint == null) return false;

        // 1. 距离判断：超过攻击范围则不在范围内
        float distance = Vector3.Distance(firePoint.position, player.position);
        if (distance > attackRange) return false;

        // 2. 角度判断：计算玩家与发射点前方的夹角
        Vector3 toPlayer = (player.position - firePoint.position).normalized;
        toPlayer.y = 0f; // 忽略Y轴，只计算水平角度
        float angle = Vector3.Angle(firePoint.forward, toPlayer);

        // 夹角小于攻击角度的一半（因为总角度是两侧的和）
        return angle <= attackAngle / 2;
    }

    /// <summary>
    /// 发射子弹：实例化子弹并赋予速度
    /// </summary>
    void FireBullet()
    {
        if (bulletPrefab == null || firePoint == null) return;

        // 实例化子弹（在发射点位置和角度）
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        // 给子弹添加速度
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null)
        {
            bulletRb.velocity = firePoint.forward * bulletSpeed;
        }
        // 3秒后自动销毁子弹（防止内存泄漏）
        Destroy(bullet, 3f);
    }

    /// <summary>
    /// 触发器碰撞检测：检测玩家子弹
    /// </summary>
    /// <param name="other">碰撞到的物体</param>
    private void OnTriggerEnter(Collider other)
    {
        // 检测到标签为"Bullet"的物体（玩家子弹）
        if (other.CompareTag("Bullet"))
        {
            TakeHit(); // 触发受击逻辑
            Destroy(other.gameObject); // 销毁子弹
        }
    }

    /// <summary>
    /// 绘制调试 gizmos：可视化攻击范围、方向等
    /// </summary>
    void OnDrawGizmos()
    {
        if (firePoint == null) return;

        // 绘制炮口方向线（短）
        Gizmos.color = muzzleDirColor;
        Gizmos.DrawRay(firePoint.position, firePoint.forward * 2f);

        // 绘制子弹轨迹方向线（长）
        Gizmos.color = bulletDirColor;
        Gizmos.DrawRay(firePoint.position, firePoint.forward * 5f);

        // 绘制攻击范围球形和扇形边界
        Gizmos.color = attackSectorColor;
        Gizmos.DrawWireSphere(firePoint.position, attackRange); // 攻击范围球
        // 左边界线
        Quaternion leftRot = Quaternion.Euler(0f, -attackAngle / 2, 0f);
        Vector3 leftDir = leftRot * firePoint.forward;
        Gizmos.DrawRay(firePoint.position, leftDir * attackRange);
        // 右边界线
        Quaternion rightRot = Quaternion.Euler(0f, attackAngle / 2, 0f);
        Vector3 rightDir = rightRot * firePoint.forward;
        Gizmos.DrawRay(firePoint.position, rightDir * attackRange);
    }
}