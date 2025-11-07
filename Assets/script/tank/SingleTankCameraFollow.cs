using UnityEngine;

/// <summary>
/// 单个坦克摄像机跟随脚本（带边界限制）
/// 核心功能：坦克始终保持在屏幕中心 + 坦克靠近边界时相机停止平移，避免显示边界外内容
/// </summary>
public class SingleTankCameraFollow : MonoBehaviour
{
    [Tooltip("拖入需要跟随的坦克的Transform组件")]
    public Transform targetTank; // 单个目标坦克

    [Header("场景边界设置（适配52.5*52.5场景）")]
    [Tooltip("X轴左边界（默认场景左边缘）")]
    public float xMinBoundary = 0f;         // 可根据实际场景调整
    [Tooltip("X轴右边界（默认场景右边缘）")]
    public float xMaxBoundary = 52.5f;      // 适配用户52.5*52.5场景
    [Tooltip("Z轴后边界（默认场景后边缘）")]
    public float zMinBoundary = 0f;         // 可根据实际场景调整
    [Tooltip("Z轴前边界（默认场景前边缘）")]
    public float zMaxBoundary = 52.5f;      // 适配用户52.5*52.5场景

    private Vector3 offset; // 摄像机与坦克的固定偏移量（确保坦克始终在屏幕中心）
    private Vector3 idealCameraPos; // 未限制边界前的理想相机位置


    void Start()
    {
        // 校验：确保已赋值目标坦克
        if (targetTank == null)
        {
            Debug.LogError("请给摄像机脚本赋值目标坦克的Transform组件！");
            return;
        }

        // 计算初始偏移量：摄像机初始位置 - 坦克初始位置（固定该偏移，确保坦克居中）
        offset = transform.position - targetTank.position;
    }


    void LateUpdate() // 用LateUpdate避免相机抖动（在坦克移动后更新相机位置）
    {
        // 若坦克为空，停止执行（避免空引用报错）
        if (targetTank == null) return;

        // 1. 计算理想相机位置（坦克当前位置 + 固定偏移，确保坦克在屏幕中心）
        idealCameraPos = targetTank.position + offset;

        // 2. 限制相机位置在场景边界内（仅限制X、Z轴，Y轴保持偏移高度不变）
        float clampedX = Mathf.Clamp(idealCameraPos.x, xMinBoundary, xMaxBoundary);
        float clampedZ = Mathf.Clamp(idealCameraPos.z, zMinBoundary, zMaxBoundary);

        // 3. 应用限制后的位置，更新相机
        transform.position = new Vector3(clampedX, idealCameraPos.y, clampedZ);
    }


    /// <summary>
    /// 在Scene视图中绘制边界线
    /// </summary>
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan; // 边界线颜色设为青色，醒目易识别

        // 绘制场景边界矩形（X-Z平面，与场景大小对应）
        Gizmos.DrawLine(new Vector3(xMinBoundary, 0, zMinBoundary), new Vector3(xMaxBoundary, 0, zMinBoundary)); // 下边界
        Gizmos.DrawLine(new Vector3(xMaxBoundary, 0, zMinBoundary), new Vector3(xMaxBoundary, 0, zMaxBoundary)); // 右边界
        Gizmos.DrawLine(new Vector3(xMaxBoundary, 0, zMaxBoundary), new Vector3(xMinBoundary, 0, zMaxBoundary)); // 上边界
        Gizmos.DrawLine(new Vector3(xMinBoundary, 0, zMaxBoundary), new Vector3(xMinBoundary, 0, zMinBoundary)); // 左边界
    }
}