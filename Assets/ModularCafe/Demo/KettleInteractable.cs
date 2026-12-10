using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Interacting with the kettle pops the lid up with a bouncing animation and resets it closed.
    /// </summary>
    public class KettleInteractable : Interactable
    {
        public Transform lid;
        public float bounceHeight = 0.08f;
        public float duration = 0.65f;

        Vector3 closedPos;
        float timer = -1f;

        public override string Prompt => "Open kettle";

        void Awake()
        {
            if (!lid)
            {
                foreach (var t in GetComponentsInChildren<Transform>(true))
                {
                    if (t.name.ToLower().Contains("lid")) { lid = t; break; }
                }
            }
            if (lid) closedPos = lid.localPosition;
        }

        public override void Interact()
        {
            if (!lid) return;
            timer = 0f;
        }

        void Update()
        {
            if (timer < 0f || !lid) return;
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);

            // Pop up fast, then bounce back down to closedPos
            float yOffset;
            if (t < 0.35f)
            {
                float u = t / 0.35f;
                yOffset = Mathf.Sin(u * Mathf.PI * 0.5f) * bounceHeight;
            }
            else
            {
                float u = (t - 0.35f) / 0.65f;
                yOffset = Mathf.Abs(Mathf.Cos(u * Mathf.PI * 2.5f)) * bounceHeight * (1f - u);
            }

            lid.localPosition = closedPos + Vector3.up * yOffset;

            if (t >= 1f)
            {
                lid.localPosition = closedPos;
                timer = -1f;
            }
        }
    }
}
