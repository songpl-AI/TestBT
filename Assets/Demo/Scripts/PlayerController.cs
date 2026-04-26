using UnityEngine;

namespace BehaviorTree.Demo
{
    /// <summary>
    /// 玩家控制器 - WASD移动
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("移动设置")]
        [SerializeField] private float moveSpeed = 5f;

        private Vector3 startPosition;

        void Start()
        {
            startPosition = transform.position;
        }

        void Update()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 direction = new Vector3(horizontal, 0, vertical).normalized;

            if (direction.magnitude > 0.1f)
            {
                transform.position += direction * moveSpeed * Time.deltaTime;
            }
        }

        public Vector3 Position => transform.position;
    }
}
