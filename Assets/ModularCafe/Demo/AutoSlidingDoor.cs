using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Automatically slides a pair of doors open when the player gets close, and closes when they leave.
    /// </summary>
    public class AutoSlidingDoor : MonoBehaviour
    {
        public Transform leftDoor;
        public Transform rightDoor;
        public Vector3 leftOpenOffset;
        public Vector3 rightOpenOffset;
        public float triggerDistance = 3.0f;
        public float speed = 2.5f;

        Vector3 leftClosed, rightClosed, doorwayCenter;
        Transform player;

        void Awake()
        {
            if (leftDoor) leftClosed = leftDoor.localPosition;
            if (rightDoor) rightClosed = rightDoor.localPosition;

            if (leftDoor && rightDoor)
                doorwayCenter = (leftDoor.position + rightDoor.position) * 0.5f;
            else
                doorwayCenter = transform.position;

            var fpc = FindFirstObjectByType<FirstPersonController>();
            if (fpc) player = fpc.transform;
        }

        void Update()
        {
            if (!player) return;
            Vector3 a = new Vector3(player.position.x, 0f, player.position.z);
            Vector3 b = new Vector3(doorwayCenter.x, 0f, doorwayCenter.z);
            bool open = Vector3.Distance(a, b) <= triggerDistance;

            if (leftDoor)
            {
                Vector3 target = open ? leftClosed + leftOpenOffset : leftClosed;
                leftDoor.localPosition = Vector3.MoveTowards(leftDoor.localPosition, target, speed * Time.deltaTime);
            }
            if (rightDoor)
            {
                Vector3 target = open ? rightClosed + rightOpenOffset : rightClosed;
                rightDoor.localPosition = Vector3.MoveTowards(rightDoor.localPosition, target, speed * Time.deltaTime);
            }
        }
    }
}
