using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Sliding door for food display cases.
    /// Slides along local X by slideAmount when opened, and prevents opening if otherDoor is already open.
    /// </summary>
    public class SlidingDoorInteractable : Interactable
    {
        public Vector3 slideOffset = new Vector3(0.35f, 0f, 0f);
        public float speed = 1.2f;
        public SlidingDoorInteractable otherDoor;
        public bool isOpen;

        Vector3 closedPos, openPos;

        public override string Prompt
        {
            get
            {
                if (!isOpen && otherDoor && otherDoor.isOpen) return "Close other door first";
                return isOpen ? "Close door" : "Open door";
            }
        }

        void Awake()
        {
            closedPos = transform.localPosition;
            openPos = closedPos + slideOffset;
            if (!GetComponent<Collider>())
            {
                var mf = GetComponent<MeshFilter>();
                if (mf && mf.sharedMesh)
                {
                    var box = gameObject.AddComponent<BoxCollider>();
                    box.center = mf.sharedMesh.bounds.center;
                    box.size = mf.sharedMesh.bounds.size;
                }
            }
        }

        public override void Interact()
        {
            if (!isOpen && otherDoor && otherDoor.isOpen) return;
            isOpen = !isOpen;
        }

        void Update()
        {
            var target = isOpen ? openPos : closedPos;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);
        }
    }
}
