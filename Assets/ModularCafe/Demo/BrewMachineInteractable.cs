using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Interacting with the brew machine:
    /// 1) Bounces Brew_machine_lid.001 open and closed.
    /// 2) Scales coffee.001 upward from its bottom pivot, holds, then resets.
    /// </summary>
    public class BrewMachineInteractable : Interactable
    {
        public Transform lid;
        public Transform coffee;

        [Header("Lid Bounce")]
        public float bounceHeight = 0.08f;
        public float lidDuration = 0.65f;

        [Header("Coffee Fill")]
        public float fillDuration = 2.0f;
        public float stayDuration = 1.5f;

        enum State { Idle, LidBounce, FillCoffee, Stay }
        State state = State.Idle;
        float timer;

        Vector3 lidClosedPos;
        Transform coffeePivot;

        public override string Prompt => "Brew";

        void Awake()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLower();
                if (!lid && n.Contains("lid")) lid = t;
                if (!coffee && n.Contains("coffee")) coffee = t;
            }
            if (lid) lidClosedPos = lid.localPosition;

            if (coffee)
            {
                var r = coffee.GetComponent<Renderer>();
                Vector3 bottomWorld = r
                    ? new Vector3(r.bounds.center.x, r.bounds.min.y, r.bounds.center.z)
                    : coffee.position;

                var pivotGo = new GameObject("CoffeeBottomPivot");
                coffeePivot = pivotGo.transform;
                coffeePivot.SetParent(coffee.parent, false);
                coffeePivot.position = bottomWorld;
                coffeePivot.rotation = coffee.rotation;
                coffee.SetParent(coffeePivot, true);
                coffeePivot.localScale = new Vector3(1f, 0f, 1f);
            }
        }

        public override void Interact()
        {
            if (state != State.Idle) return;
            if (coffeePivot) coffeePivot.localScale = new Vector3(1f, 0f, 1f);
            state = State.LidBounce;
            timer = 0f;
        }

        void Update()
        {
            if (state == State.Idle) return;
            timer += Time.deltaTime;

            if (state == State.LidBounce)
            {
                float t = Mathf.Clamp01(timer / lidDuration);
                if (lid)
                {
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
                    lid.localPosition = lidClosedPos + Vector3.up * yOffset;
                }
                if (t >= 1f)
                {
                    if (lid) lid.localPosition = lidClosedPos;
                    state = State.FillCoffee;
                    timer = 0f;
                }
            }
            else if (state == State.FillCoffee)
            {
                float t = Mathf.Clamp01(timer / fillDuration);
                float smooth = t * t * (3f - 2f * t);
                if (coffeePivot) coffeePivot.localScale = new Vector3(1f, smooth, 1f);
                if (t >= 1f) { state = State.Stay; timer = 0f; }
            }
            else if (state == State.Stay)
            {
                if (timer >= stayDuration)
                {
                    if (coffeePivot) coffeePivot.localScale = new Vector3(1f, 0f, 1f);
                    state = State.Idle;
                }
            }
        }
    }
}
