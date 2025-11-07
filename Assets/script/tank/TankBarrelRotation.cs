using UnityEngine;

/// <summary>
/// 坦克顶层（Barrel）旋转控制（跟随鼠标旋转）
/// 功能：炮塔随鼠标指向旋转，发射点作为子对象自动跟随
/// </summary>
public class TankBarrelRotation : MonoBehaviour
{
    [Header("旋转设置")]
    [Tooltip("旋转灵敏度（值越大旋转越快）")]
    public float rotateSensitivity = 2f;
    [Tooltip("是否限制旋转范围（false则360度自由旋转）")]
    public bool limitRotation = false;
    [Tooltip("旋转角度范围（仅limitRotation为true时生效，单位：度）")]
    public Vector2 rotationRange = new Vector2(-90, 90); // 示例：左右各90度

    private Camera mainCamera; // 主相机，用于计算鼠标在世界中的位置

    void Start()
    {
        // 获取场景中的主相机（需确保有一个相机勾选"Main Camera"标签）
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("未找到主相机！请在场景中给一个相机勾选'Main Camera'标签");
        }
    }

    void Update()
    {
        if (mainCamera == null) return; // 相机未找到则不执行

        // 1. 将鼠标屏幕位置转换为世界空间的射线
        Ray mouseRay = mainCamera.ScreenPointToRay(Input.mousePosition);

        // 2. 创建一个与坦克同高度的平面（用于检测鼠标指向的地面点）
        // 若坦克在Y=0.5高度，可改为 new Plane(Vector3.up, new Vector3(0, 0.5f, 0))
        Plane groundPlane = new Plane(Vector3.up, transform.position); // 以Barrel自身Y坐标为平面高度

        // 3. 检测射线与平面的交点（鼠标在世界中的目标点）
        if (groundPlane.Raycast(mouseRay, out float distance))
        {
            Vector3 targetPoint = mouseRay.GetPoint(distance); // 鼠标指向的世界点

            // 4. 计算Barrel需要朝向的方向（忽略Y轴，只在水平面上旋转）
            Vector3 lookDirection = targetPoint - transform.position;
            lookDirection.y = 0; // 锁定Y轴，避免Barrel上下倾斜

            // 5. 计算目标旋转角度（让Barrel朝向鼠标点）
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

            // 6. 若开启旋转限制，约束Y轴旋转范围
            if (limitRotation)
            {
                // 将目标旋转转换为-180~180度范围（方便限制）
                float targetYAngle = Mathf.DeltaAngle(0, targetRotation.eulerAngles.y);
                // 限制在设定的角度范围内
                targetYAngle = Mathf.Clamp(targetYAngle, rotationRange.x, rotationRange.y);
                // 转换回0~360度并应用
                targetRotation = Quaternion.Euler(0, targetYAngle, 0);
            }

            // 7. 平滑旋转到目标角度（避免卡顿）
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                rotateSensitivity * Time.deltaTime
            );
        }
    }
}