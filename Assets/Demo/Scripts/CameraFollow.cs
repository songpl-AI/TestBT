using UnityEngine;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 相机跟随脚本
    ///
    /// 功能说明：
    /// - 使相机平滑地跟随目标对象
    /// - 相机始终朝向目标
    /// - 使用插值实现平滑跟随效果
    ///
    /// 使用方法：
    /// 1. 将此脚本挂载到相机上
    /// 2. 将要跟随的目标（如Player）拖入Target字段
    /// 3. 或者留空，脚本会自动查找Tag为"Player"的对象
    ///
    /// 相机位置计算：
    /// 目标位置 + 偏移量 = 相机目标位置
    /// 相机使用插值(Lerp)平滑移动到目标位置，避免生硬跳动
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        #region 跟随设置

        /// <summary>
        /// 跟随目标（玩家）
        /// </summary>
        [Header("跟随目标")]
        [SerializeField] private Transform target;

        [Header("跟随设置")]

        /// <summary>
        /// 平滑系数：值越大跟随越快，越小跟随越平滑
        /// 建议范围：1 ~ 10
        /// </summary>
        [SerializeField] private float smoothSpeed = 5f;

        /// <summary>
        /// 相机相对于目标的偏移量
        /// - X: 水平偏移（左右）
        /// - Y: 高度偏移
        /// - Z: 与目标的距离（前后）
        ///
        /// 示例：
        /// (0, 10, -10) = 在目标后方10米，上方10米的高度
        /// </summary>
        [SerializeField] private Vector3 offset = new Vector3(0, 10, -10);

        #endregion

        /// <summary>
        /// Unity Start生命周期函数
        /// 用于初始化
        /// </summary>
        void Start()
        {
            // 如果没有设置目标，尝试自动查找Tag为"Player"的对象
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    target = player.transform;
            }
        }

        /// <summary>
        /// Unity LateUpdate生命周期函数
        /// 在所有Update之后调用，确保目标已经移动完毕
        ///
        /// 为什么用LateUpdate而不是Update？
        /// - 相机跟随应该在所有游戏逻辑执行完毕后
        /// - 这样才能跟随到最新的目标位置
        /// - 避免相机抖动和延迟
        /// </summary>
        void LateUpdate()
        {
            // 如果没有目标，不做任何操作
            if (target == null) return;

            // 计算相机应该到达的目标位置
            // = 目标位置 + 偏移量
            Vector3 desiredPosition = target.position + offset;

            // 使用插值计算平滑位置
            // Lerp(current, target, t) 会让current逐渐接近target
            // t * Time.deltaTime 使得平滑程度与帧率无关
            Vector3 smoothedPosition = Vector3.Lerp(
                transform.position,      // 当前相机位置
                desiredPosition,         // 目标位置
                smoothSpeed * Time.deltaTime  // 平滑系数
            );

            // 应用位置
            transform.position = smoothedPosition;

            // 相机始终朝向目标
            transform.LookAt(target);
        }
    }
}
