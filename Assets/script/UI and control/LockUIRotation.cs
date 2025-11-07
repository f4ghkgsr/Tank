using UnityEngine;

/// <summary>
/// 锁定UI的旋转（始终保持固定朝向）不然我的坦克血条总是转很不美观啦！
/// </summary>
public class LockUIRotation : MonoBehaviour
{
    [Tooltip("想要锁定的目标旋转（默认0旋转，即水平/与屏幕平行）")]
    public Vector3 lockedRotation = Vector3.zero;

    void LateUpdate()
    {
        // 强制将旋转设为锁定值，无视父物体/场景的旋转影响
        transform.rotation = Quaternion.Euler(lockedRotation);
    }
}