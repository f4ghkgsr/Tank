using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 坦克移动控制脚本
/// 负责通过输入控制坦克的前后移动和旋转，并管理移动时的音效播放
/// 物理相关逻辑使用FixedUpdate确保与物理引擎同步
/// </summary>
public class TankMove : MonoBehaviour
{
    [Header("移动参数")]
    public float speed = 5f;         // 坦克前进/后退的移动速度（单位：米/秒）
    public float zhuan_speed = 10f;  // 坦克旋转的角速度（单位：度/秒）

    [Header("移动音效设置")] // 在Unity编辑器中分组显示音效相关参数，便于配置
    [Tooltip("坦克移动时播放的音效文件（支持.mp3/.wav等格式，需拖入赋值）")]
    public AudioClip moveSoundClip;  // 移动音效资源（如引擎轰鸣声）
    [Tooltip("挂载在坦克上的AudioSource组件，用于播放移动音效（可自动创建）")]
    public AudioSource moveAudioSource;  // 音效播放器组件

    private Rigidbody _rigidbody;    // 坦克的刚体组件（用于物理驱动移动/旋转，避免与碰撞体冲突）
    private bool isMoving = false;   // 标记坦克是否处于移动状态（用于控制音效播放/停止）


    /// <summary>
    /// 脚本启动时初始化（仅执行一次）
    /// 主要功能：获取刚体组件、初始化音效播放器
    /// </summary>
    void Start()
    {
        // 获取当前坦克对象上的Rigidbody组件（必须添加，否则无法通过物理系统移动）
        _rigidbody = GetComponent<Rigidbody>();

        // 自动创建AudioSource组件（如果未手动指定），降低配置门槛
        if (moveAudioSource == null)
        {
            moveAudioSource = gameObject.AddComponent<AudioSource>();
        }

        // 初始化音效播放器设置
        moveAudioSource.loop = true;  // 移动音效需要循环播放（如引擎持续运转声）
        moveAudioSource.playOnAwake = false;  // 禁止唤醒时自动播放（仅在移动时播放）
    }


    /// <summary>
    /// 固定时间间隔更新（与物理引擎同步，默认0.02秒/帧）
    /// 处理坦克移动、旋转的物理逻辑，以及移动状态判断
    /// </summary>
    void FixedUpdate()
    {
        // 获取输入轴数值：Vertical对应上下方向键/W/S，范围[-1,1]（前进/后退）
        float verticalInput = Input.GetAxis("Vertical");
        // Horizontal对应左右方向键/A/D，范围[-1,1]（旋转）
        float horizontalInput = Input.GetAxis("Horizontal");

        // 移动逻辑：通过刚体 velocity 控制前进/后退
        // 方向 = 坦克自身前方（transform.forward），速度 = 输入值 × 设定速度
        _rigidbody.velocity = transform.forward * verticalInput * speed;

        // 旋转逻辑：通过刚体 angularVelocity 控制旋转
        // 旋转轴 = 坦克自身上方（transform.up），角速度 = 输入值 × 设定旋转速度
        _rigidbody.angularVelocity = transform.up * horizontalInput * zhuan_speed;

        // 判断是否处于移动状态：输入值绝对值超过0.1（过滤微小输入波动，避免音效频繁切换）
        isMoving = Mathf.Abs(verticalInput) > 0.1f || Mathf.Abs(horizontalInput) > 0.1f;

        // 根据移动状态更新音效播放状态
        UpdateMoveSound();
    }


    /// <summary>
    /// 根据坦克移动状态（isMoving）控制音效的播放/停止
    /// 包含资源校验，避免空引用错误
    /// </summary>
    private void UpdateMoveSound()
    {
        // 校验音效资源是否齐全：若未赋值moveSoundClip，输出警告并终止逻辑
        if (moveSoundClip == null)
        {
            Debug.LogWarning("TankMove: 请在Inspector中为moveSoundClip赋值（移动音效文件）！");
            return;
        }

        // 校验音效播放器是否存在：若AudioSource组件丢失，输出警告并终止逻辑
        if (moveAudioSource == null)
        {
            Debug.LogWarning("TankMove: 移动音效播放器（moveAudioSource）不存在，请检查组件是否被删除！");
            return;
        }

        // 移动时播放音效：若正在移动且音效未播放，则开始播放
        if (isMoving && !moveAudioSource.isPlaying)
        {
            moveAudioSource.clip = moveSoundClip;  // 关联音效文件
            moveAudioSource.Play();  // 开始播放
        }
        // 停止移动时停止音效：若未移动且音效正在播放，则停止播放
        else if (!isMoving && moveAudioSource.isPlaying)
        {
            moveAudioSource.Stop();  // 停止播放
        }
    }
}