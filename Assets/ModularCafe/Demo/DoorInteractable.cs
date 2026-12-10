using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Opens/closes a door by rotating around its own pivot (the hinge set in Blender)
    /// on the local Y axis. Put this on the door mesh object.
    /// </summary>
    public class DoorInteractable : Interactable
    {
        [Tooltip("Degrees to rotate around local Y when open. Flip the sign to swing the other way.")]
        public float openAngle = 90f;
        public float speed = 120f; // degrees per second
        public bool isOpen;

        Quaternion closedRot, openRot;

        public override string Prompt => isOpen ? "Close door" : "Open door";

        void Awake()
        {
            closedRot = transform.localRotation;
            openRot = closedRot * Quaternion.Euler(0f, openAngle, 0f);
            if (!GetComponent<Collider>())
            {
                // Mesh has no collider: fit a box to the mesh so it can be targeted and blocks the player.
                var mf = GetComponent<MeshFilter>();
                if (mf && mf.sharedMesh)
                {
                    var box = gameObject.AddComponent<BoxCollider>();
                    box.center = mf.sharedMesh.bounds.center;
                    box.size = mf.sharedMesh.bounds.size;
                }
            }
        }

        public override void Interact() => isOpen = !isOpen;

        void Update()
        {
            var target = isOpen ? openRot : closedRot;
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, target, speed * Time.deltaTime);
        }
    }
}
