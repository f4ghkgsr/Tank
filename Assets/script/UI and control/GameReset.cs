using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 游戏全局重置管理器
/// 核心功能：统一管理游戏中玩家、障碍物、敌人的初始状态记录与重置，确保胜利/失败后游戏能恢复到初始可玩状态
/// 设计思路：通过记录初始状态（位置、旋转、激活状态等），在重置时基于记录还原所有对象
/// </summary>
public class GameReset : MonoBehaviour
{
    #region 玩家相关变量
    // 玩家初始位置（游戏启动时记录，用于重置时恢复）
    private Vector3 playerInitialPos;
    // 玩家初始旋转（游戏启动时记录，用于重置时恢复）
    private Quaternion playerInitialRot;

    // 玩家生命值组件引用（用于重置生命值）
    private TankHealth playerHealth;
    // 玩家移动组件引用（用于重置移动状态）
    private TankMove playerMove;
    #endregion


    #region 障碍物相关变量
    // 障碍物初始激活状态字典：key=障碍物对象，value=初始是否激活（true=显示，false=隐藏）
    // 作用：记录每个障碍物的初始显示状态，重置时精确还原
    private Dictionary<GameObject, bool> obstacleInitialStates = new Dictionary<GameObject, bool>();
    #endregion


    #region 敌人相关变量
    // 敌人模板列表：存储游戏启动时创建的敌人模板（不会被游戏逻辑销毁，用于重置时重新生成敌人）
    // 为什么需要模板？因为原始敌人可能被玩家消灭（销毁），模板作为"备份"用于重新创建
    private List<GameObject> enemyTemplates = new List<GameObject>();

    // 敌人初始状态字典：key=敌人模板，value=（初始位置，初始旋转）
    // 作用：记录每个敌人模板对应的初始位置和旋转，确保重置时生成的敌人在正确位置
    private Dictionary<GameObject, (Vector3 pos, Quaternion rot)> enemyInitialStates = new Dictionary<GameObject, (Vector3, Quaternion)>();
    #endregion


    /// <summary>
    /// 脚本启动时初始化（仅执行一次）
    /// 核心任务：记录玩家、障碍物、敌人的初始状态，为后续重置提供数据基础
    /// </summary>
    void Start()
    {
        // 1. 记录玩家初始状态
        // 查找标签为"player"的玩家对象（需确保玩家对象标签正确设置）
        GameObject player = GameObject.FindGameObjectWithTag("player");
        if (player != null)
        {
            // 记录玩家初始位置和旋转
            playerInitialPos = player.transform.position;
            playerInitialRot = player.transform.rotation;

            // 获取玩家生命值组件（用于重置生命值）
            playerHealth = player.GetComponent<TankHealth>();
            if (playerHealth == null)
                Debug.LogWarning("GameReset: 玩家对象未挂载TankHealth组件，重置时无法恢复生命值！");

            // 获取玩家移动组件（用于重置移动状态）
            playerMove = player.GetComponent<TankMove>();
            if (playerMove == null)
                Debug.LogWarning("GameReset: 玩家对象未挂载TankMove组件，重置时无法恢复移动状态！");
        }
        else
        {
            Debug.LogError("GameReset: 未找到标签为'player'的游戏对象！请检查玩家对象标签是否正确设置为'player'！");
        }


        // 2. 记录所有障碍物的初始激活状态
        // 查找场景中所有标签为"Obstacle"的障碍物（需确保障碍物标签正确）
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (var obs in obstacles)
        {
            if (obs != null)
            {
                // 存储障碍物初始是否激活（true=显示，false=隐藏）
                obstacleInitialStates[obs] = obs.activeSelf;
            }
        }


        // 3. 记录敌人初始状态并创建模板（核心逻辑：防止原始敌人被销毁后无法重置）
        // 查找场景中所有标签为"Enemy"的初始敌人
        GameObject[] initialEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemy in initialEnemies)
        {
            if (enemy != null)
            {
                // 创建敌人模板：实例化一个与初始敌人完全相同的对象作为"备份"
                GameObject enemyTemplate = Instantiate(enemy);
                enemyTemplate.SetActive(false); // 模板默认隐藏（不参与游戏逻辑）
                enemyTemplate.name = $"EnemyTemplate_{enemy.name}"; // 命名标记为模板，便于区分
                enemyTemplates.Add(enemyTemplate); // 加入模板列表管理

                // 记录模板对应的初始位置和旋转（基于原始敌人的初始状态）
                enemyInitialStates[enemyTemplate] = (enemy.transform.position, enemy.transform.rotation);
            }
        }
    }


    /// <summary>
    /// 全局重置方法（供胜利/失败逻辑调用）
    /// 功能：将玩家、障碍物、敌人全部恢复到游戏初始状态
    /// </summary>
    public void ResetAll()
    {
        // 1. 重置玩家状态
        if (playerHealth != null && playerMove != null && playerHealth.gameObject != null)
        {
            // 恢复玩家初始位置和旋转
            playerHealth.transform.position = playerInitialPos;
            playerHealth.transform.rotation = playerInitialRot;

            // 恢复玩家生命值为最大值，并更新血条
            playerHealth._currentHealth = playerHealth.maxHealth;
            playerHealth.UpdateHealthSlider();

            // 恢复玩家移动控制（确保重置后可以移动）
            playerMove.enabled = true;
        }
        else
        {
            Debug.LogWarning("GameReset: 玩家重置失败！可能玩家对象已被销毁或关键组件缺失！");
        }


        // 2. 重置障碍物状态
        foreach (var obs in obstacleInitialStates.Keys)
        {
            if (obs != null)
            {
                // 尝试获取障碍物脚本（如果障碍物有自定义重置逻辑）
                Obstacle obstacleScript = obs.GetComponent<Obstacle>();
                if (obstacleScript != null)
                {
                    // 调用障碍物自身的重置方法（恢复击中次数和激活状态）
                    obstacleScript.ResetObstacle();
                }
                else
                {
                    // 若没有障碍物脚本，直接恢复初始激活状态
                    obs.SetActive(obstacleInitialStates[obs]);
                }
            }
        }


        // 3. 重置敌人状态（核心逻辑：先清场，再从模板重建）
        // 第一步：销毁场景中剩余的所有敌人（避免残留敌人影响新局）
        GameObject[] remainingEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemy in remainingEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy); // 销毁现有敌人
            }
        }

        // 第二步：从模板重新创建敌人，并恢复到初始位置和旋转
        foreach (var template in enemyTemplates)
        {
            // 检查模板是否存在，且能获取到对应的初始状态
            if (template != null && enemyInitialStates.TryGetValue(template, out var initialState))
            {
                // 从模板实例化新敌人（使用初始位置和旋转）
                GameObject newEnemy = Instantiate(template, initialState.pos, initialState.rot);
                newEnemy.SetActive(true); // 激活新敌人（使其参与游戏逻辑）
                newEnemy.tag = "Enemy"; // 确保新敌人标签正确（避免识别错误）
            }
        }
    }


    /// <summary>
    /// 脚本销毁时清理资源（防止内存泄漏）
    /// 功能：删除所有敌人模板（模板是临时对象，游戏结束后无需保留）
    /// </summary>
    private void OnDestroy()
    {
        foreach (var template in enemyTemplates)
        {
            if (template != null)
            {
                Destroy(template); // 销毁模板对象
            }
        }
        enemyTemplates.Clear(); // 清空列表（释放引用）
    }
}