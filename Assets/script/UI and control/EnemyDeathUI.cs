using UnityEngine;
using TMPro;

/// <summary>
/// 敌人消灭胜利UI控制脚本
/// 核心功能：监控敌人是否被全部消灭，触发胜利逻辑（显示胜利文本、停止玩家移动、播放胜利音效），并在延迟后重置游戏
/// </summary>
public class EnemyDeathUI : MonoBehaviour
{
    [Header("玩家引用")]
    public TankMove playerMoveScript; // 玩家移动脚本引用（用于胜利后停止移动/重置时恢复移动）

    [Header("胜利UI")]
    public TextMeshProUGUI gamewinText; // 胜利文本UI组件（显示"YOU WIN"等胜利提示）

    [Header("音频设置")]
    [Tooltip("挂载背景音乐的AudioSource组件（用于胜利时停止背景音乐）")]
    public AudioSource audioSourceBGM; // 背景音乐播放器
    [Tooltip("胜利时播放的音效文件（支持.mp3/.wav等格式，需提前导入）")]
    public AudioClip winSoundClip; // 胜利音效资源
    [Tooltip("专门用于播放胜利音效的AudioSource组件（建议新建独立组件，避免与其他音效冲突）")]
    public AudioSource audioSourceWin; // 胜利音效播放器


    private bool isDead = false; // 胜利逻辑触发标记（防止同一局游戏中重复触发胜利逻辑）
    public GameObject enemy; // 需要监控的敌人对象（若有多个敌人，可扩展为数组）
    public bool hasEnemy = false; // 记录初始时敌人是否存在（用于后续判断敌人是否被消灭）


    /// <summary>
    /// 脚本唤醒时初始化（早于Start执行）
    /// 主要功能：隐藏初始胜利UI，记录敌人初始状态
    /// </summary>
    private void Awake()
    {
        // 初始隐藏胜利文本（确保游戏开始时不显示）
        if (gamewinText != null)
        {
            gamewinText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("EnemyDeathUI: 未赋值gamewinText（胜利文本UI），请检查配置！");
        }

        // 记录敌人初始是否存在（为后续判断"敌人从存在变为不存在"提供依据）
        hasEnemy = enemy != null;
        if (enemy == null)
        {
            Debug.LogWarning("EnemyDeathUI: 未赋值enemy（监控的敌人对象），胜利逻辑可能无法触发！");
        }
    }


    /// <summary>
    /// 每帧更新（监控敌人状态，判断是否触发胜利逻辑）
    /// </summary>
    void Update()
    {
        // 胜利触发条件（同时满足以下3点）：
        // 1. hasEnemy为true：初始时存在敌人（排除一开始就没有敌人的场景）
        // 2. enemy == null：当前敌人已被销毁（被玩家消灭）
        // 3. !isDead：尚未触发过胜利逻辑（防止重复触发）
        if (hasEnemy && enemy == null && !isDead)
        {
            PlayerWin(); // 触发胜利逻辑
        }
    }


    /// <summary>
    /// 胜利逻辑处理（敌人被消灭后执行）
    /// 包含：显示胜利UI、停止玩家操作、切换音效、延迟重置游戏
    /// </summary>
    void PlayerWin()
    {
        isDead = true; // 标记为已触发胜利逻辑，防止重复执行

        // 1. 显示胜利文本UI
        if (gamewinText != null)
        {
            gamewinText.gameObject.SetActive(true);
        }

        // 2. 停止玩家移动（胜利后禁止玩家操作）
        if (playerMoveScript != null)
        {
            playerMoveScript.enabled = false;
        }
        else
        {
            Debug.LogWarning("EnemyDeathUI: 未赋值playerMoveScript（玩家移动脚本），无法停止玩家移动！");
        }

        // 3. 停止背景音乐（为胜利音效留出播放通道）
        if (audioSourceBGM != null)
        {
            audioSourceBGM.Stop();
        }
        else
        {
            Debug.LogWarning("EnemyDeathUI: 未赋值audioSourceBGM（背景音乐播放器），无法停止背景音乐！");
        }

        // 4. 播放胜利音效
        if (audioSourceWin != null && winSoundClip != null)
        {
            audioSourceWin.clip = winSoundClip; // 关联胜利音效资源
            audioSourceWin.Play(); // 播放音效
        }
        else
        {
            if (audioSourceWin == null)
                Debug.LogWarning("EnemyDeathUI: 未赋值audioSourceWin（胜利音效播放器），无法播放胜利音效！");
            if (winSoundClip == null)
                Debug.LogWarning("EnemyDeathUI: 未赋值winSoundClip（胜利音效文件），无法播放胜利音效！");
        }

        // 5. 延迟5秒后执行游戏重置（给玩家足够时间查看胜利界面）
        Invoke("ResetGame", 5f);
    }


    /// <summary>
    /// 游戏重置逻辑（胜利后延迟执行）
    /// 包含：重置游戏状态、隐藏胜利UI、恢复玩家操作、恢复背景音乐
    /// </summary>
    void ResetGame()
    {
        // 调用全局游戏重置脚本（重置敌人、玩家状态、障碍物等）
        GameReset gameReset = FindObjectOfType<GameReset>();
        if (gameReset != null)
        {
            gameReset.ResetAll(); // 执行全局重置
        }
        else
        {
            Debug.LogError("EnemyDeathUI: 未找到GameReset脚本，无法重置游戏！请确保场景中存在挂载GameReset的对象！");
        }

        // 隐藏胜利文本UI（重置后不显示）
        if (gamewinText != null)
        {
            gamewinText.gameObject.SetActive(false);
        }

        // 恢复玩家移动（重置后允许玩家操作）
        if (playerMoveScript != null)
        {
            playerMoveScript.enabled = true;
        }

        // 恢复背景音乐播放（重置后继续播放背景音）
        if (audioSourceBGM != null && !audioSourceBGM.isPlaying)
        {
            audioSourceBGM.Play();
        }

        // 重置胜利状态标记（为下一局游戏的胜利检测做准备）
        isDead = false;
        // 重新检测敌人是否存在（适配重置后生成的新敌人）
        hasEnemy = enemy != null;
    }
}