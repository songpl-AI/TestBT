using UnityEngine;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 玩家控制器
    ///
    /// 功能说明：
    /// - 控制玩家使用WASD或方向键移动
    /// - 简单的角色移动，不包含物理碰撞
    ///
    /// 使用方法：
    /// 1. 将此脚本挂载到玩家GameObject上
    /// 2. 确保玩家有Collider和Rigidbody（如果需要物理）
    /// 3. 运行游戏，使用WASD或方向键移动
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        #region 移动设置

        [Header("移动设置")]

        /// <summary>
        /// 移动速度（单位：米/秒）
        /// </summary>
        [SerializeField] private float moveSpeed = 5f;

        #endregion

        /// <summary>
        /// 玩家初始位置（用于参考）
        /// </summary>
        private Vector3 startPosition;

        /// <summary>
        /// Unity Start生命周期函数
        /// </summary>
        void Start()
        {
            // 记录初始位置
            startPosition = transform.position;
        }

        /// <summary>
        /// Unity Update生命周期函数
        /// 每帧调用，处理输入和移动
        /// </summary>
        void Update()
        {
            // 获取水平轴输入（A/D键 或 左/右方向键）
            float horizontal = Input.GetAxis("Horizontal");

            // 获取垂直轴输入（W/S键 或 上/下方向键）
            float vertical = Input.GetAxis("Vertical");

            // 合成移动方向向量
            // normalized 确保对角线移动不会更快
            Vector3 direction = new Vector3(horizontal, 0, vertical).normalized;

            // 只有当有输入时才移动（避免微小抖动）
            if (direction.magnitude > 0.1f)
            {
                // 移动玩家位置
                // Time.deltaTime 确保移动速度与帧率无关
                transform.position += direction * moveSpeed * Time.deltaTime;
            }
        }

        /// <summary>
        /// 公开属性：获取玩家当前位置
        /// 供其他脚本（如怪物AI）获取玩家位置
        /// </summary>
        public Vector3 Position => transform.position;
    }
}
