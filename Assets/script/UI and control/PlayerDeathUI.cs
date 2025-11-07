using UnityEngine;
using TMPro;

/// <summary>
/// 玩家死亡失败UI控制脚本
/// 核心功能：监控玩家生命值，在玩家生命值归零时触发失败逻辑（显示游戏结束UI、停止玩家移动、播放失败音效），并在延迟后重置游戏
/// </summary>
public class PlayerDeathUI : MonoBehaviour
{
    [Header("玩家组件引用")]
    public TankMove playerMoveScript; // 玩家移动脚本（用于死亡后停止移动/重置时恢复移动）
    public TankHealth playerHealthScript; // 玩家生命值脚本（用于监控生命值是否归零）

    [Header("失败UI")]
    public TextMeshProUGUI gameOverText; // 游戏结束文本UI（显示"游戏结束"等失败提示）

    [Header("音频设置")]
    [Tooltip("挂载背景音乐的AudioSource组件（用于失败时停止背景音乐）")]
    public AudioSource audioSourceBGM; // 背景音乐播放器
    [Tooltip("失败时播放的音效文件（支持.mp3/.wav等格式，需提前导入）")]
    public AudioClip failSoundClip; // 失败音效资源
    [Tooltip("专门用于播放失败音效的AudioSource组件（建议新建独立组件，避免与其他音效冲突）")]
    public AudioSource audioSourceFail; // 失败音效播放器


    private bool isDead = false; // 死亡逻辑触发标记（防止玩家死亡后重复触发失败逻辑）


    /// <summary>
    /// 每帧更新（监控玩家生命值，判断是否触发失败逻辑）
    /// </summary>
    void Update()
    {
        // 失败触发条件（同时满足以下3点）：
        // 1. playerHealthScript != null：玩家生命值组件存在（避免空引用错误）
        // 2. playerHealthScript._currentHealth <= 0：玩家当前生命值归零（判定为死亡）
        // 3. !isDead：尚未触发过失败逻辑（防止同一局游戏中重复触发）
        if (playerHealthScript != null && playerHealthScript._currentHealth <= 0 && !isDead)
        {
            PlayerDie(); // 触发玩家死亡（失败）逻辑
        }
    }


    /// <summary>
    /// 玩家死亡（失败）逻辑处理
    /// 包含：显示失败UI、停止玩家操作、切换音效、延迟重置游戏
    /// </summary>
    void PlayerDie()
    {
        isDead = true; // 标记为已触发失败逻辑，防止重复执行


        // 1. 显示游戏结束（失败）文本UI
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("PlayerDeathUI: 未赋值gameOverText（失败文本UI），请检查配置！");
        }


        // 2. 停止玩家移动（死亡后禁止玩家操作）
        if (playerMoveScript != null)
        {
            playerMoveScript.enabled = false;
        }
        else
        {
            Debug.LogWarning("PlayerDeathUI: 未赋值playerMoveScript（玩家移动脚本），无法停止玩家移动！");
        }


        // 3. 停止背景音乐（为失败音效留出播放通道）
        if (audioSourceBGM != null)
        {
            audioSourceBGM.Stop();
        }
        else
        {
            Debug.LogWarning("PlayerDeathUI: 未赋值audioSourceBGM（背景音乐播放器），无法停止背景音乐！");
        }


        // 4. 播放失败音效
        if (audioSourceFail != null && failSoundClip != null)
        {
            audioSourceFail.clip = failSoundClip; // 关联失败音效资源
            audioSourceFail.Play(); // 播放音效
        }
        else
        {
            if (audioSourceFail == null)
                Debug.LogWarning("PlayerDeathUI: 未赋值audioSourceFail（失败音效播放器），无法播放失败音效！");
            if (failSoundClip == null)
                Debug.LogWarning("PlayerDeathUI: 未赋值failSoundClip（失败音效文件），无法播放失败音效！");
        }


        // 5. 延迟5秒后执行游戏重置（给玩家足够时间查看失败界面）
        Invoke("ResetGame", 5f);
    }


    /// <summary>
    /// 游戏重置逻辑（失败后延迟执行）
    /// 包含：调用全局重置、隐藏失败UI、恢复背景音乐、重置死亡状态标记
    /// </summary>
    void ResetGame()
    {
        // 调用全局游戏重置脚本（重置玩家、敌人、障碍物等所有游戏对象状态）
        GameReset gameReset = FindObjectOfType<GameReset>();
        if (gameReset != null)
        {
            gameReset.ResetAll(); // 执行全局重置
        }
        else
        {
            Debug.LogError("PlayerDeathUI: 未找到GameReset脚本，无法重置游戏！请确保场景中存在挂载GameReset的对象！");
        }


        // 隐藏游戏结束（失败）文本UI（重置后不显示）
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }


        // 恢复背景音乐播放（重置后继续播放背景音）
        if (audioSourceBGM != null && !audioSourceBGM.isPlaying)
        {
            audioSourceBGM.Play();
        }


        // 重置死亡状态标记（为下一局游戏的死亡检测做准备）
        isDead = false;
    }
}