using System.Collections.Generic;
using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Interacting with the POS machine drops the current receipt behind the receipt machine
    /// onto the table and prints a new receipt up to the original position.
    /// </summary>
    public class PosInteractable : Interactable
    {
        public Transform receipt;

        [Header("Drop Old Receipt")]
        public Vector3 dropOffset = new Vector3(0f, -0.14f, -0.18f);
        public Vector3 dropRotation = new Vector3(75f, 0f, 0f);
        public float dropDuration = 0.45f;
        public int maxDroppedReceipts = 5;

        [Header("Print New Receipt")]
        public Vector3 printStartOffset = new Vector3(0f, -0.08f, 0f);
        public float printDuration = 0.5f;

        Vector3 receiptStartPos;
        bool isPrinting;
        float printTimer;

        struct DroppingReceipt
        {
            public Transform tr;
            public Vector3 startPos;
            public Quaternion startRot;
            public float timer;
        }
        readonly List<DroppingReceipt> dropping = new List<DroppingReceipt>();
        readonly Queue<GameObject> droppedPool = new Queue<GameObject>();

        public override string Prompt => "Interact";

        void Awake()
        {
            if (!receipt)
            {
                foreach (var t in GetComponentsInChildren<Transform>(true))
                    if (t.name.ToLower().Contains("receipt.001") || t.name.ToLower() == "receipt")
                    { receipt = t; break; }
            }
            if (receipt) receiptStartPos = receipt.localPosition;

            if (!GetComponent<Collider>())
            {
                var rends = GetComponentsInChildren<Renderer>();
                if (rends.Length > 0)
                {
                    Bounds b = rends[0].bounds;
                    for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                    var box = gameObject.AddComponent<BoxCollider>();
                    box.center = transform.InverseTransformPoint(b.center);
                    box.size = transform.InverseTransformVector(b.size);
                    box.size = new Vector3(Mathf.Abs(box.size.x), Mathf.Abs(box.size.y), Mathf.Abs(box.size.z));
                }
            }
        }

        public override void Interact()
        {
            if (!receipt || isPrinting) return;

            var clone = Instantiate(receipt.gameObject, receipt.parent);
            clone.name = "DroppedReceipt";
            clone.transform.localPosition = receiptStartPos;
            clone.transform.localRotation = receipt.localRotation;

            dropping.Add(new DroppingReceipt
            {
                tr = clone.transform,
                startPos = receiptStartPos,
                startRot = receipt.localRotation,
                timer = 0f
            });

            droppedPool.Enqueue(clone);
            while (droppedPool.Count > maxDroppedReceipts)
            {
                var old = droppedPool.Dequeue();
                if (old) Destroy(old);
            }

            receipt.localPosition = receiptStartPos + printStartOffset;
            isPrinting = true;
            printTimer = 0f;
        }

        void Update()
        {
            for (int i = dropping.Count - 1; i >= 0; i--)
            {
                var d = dropping[i];
                if (!d.tr) { dropping.RemoveAt(i); continue; }
                d.timer += Time.deltaTime;
                float u = Mathf.Clamp01(d.timer / dropDuration);
                float s = u * u * (3f - 2f * u);
                d.tr.localPosition = Vector3.Lerp(d.startPos, d.startPos + dropOffset, s);
                d.tr.localRotation = Quaternion.Slerp(d.startRot, d.startRot * Quaternion.Euler(dropRotation), s);
                if (u >= 1f) dropping.RemoveAt(i);
                else dropping[i] = d;
            }

            if (isPrinting && receipt)
            {
                printTimer += Time.deltaTime;
                float u = Mathf.Clamp01(printTimer / printDuration);
                float s = u * u * (3f - 2f * u);
                receipt.localPosition = Vector3.Lerp(receiptStartPos + printStartOffset, receiptStartPos, s);
                if (u >= 1f)
                {
                    receipt.localPosition = receiptStartPos;
                    isPrinting = false;
                }
            }
        }
    }
}
