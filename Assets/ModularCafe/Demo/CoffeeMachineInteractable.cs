using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Interacting with the coffee machine:
    /// 1) Detaches portafilter_right downward, moves it forward (+Z) and rotates toward the user, then returns & re-attaches.
    /// 2) Moves coffee_mug_interactive below the portafilter, waits, then resets it back.
    /// </summary>
    public class CoffeeMachineInteractable : Interactable
    {
        public Transform portafilter;
        public Transform mug;
        public Transform gaugePointer;

        [Header("Portafilter")]
        public Vector3 detachOffset = new Vector3(0f, -0.05f, 0f);
        public Vector3 pullOffset = new Vector3(0f, 0f, 0.12f);
        public Vector3 pullRotation = new Vector3(25f, 0f, 0f);
        public float stepDuration = 0.35f;
        public float portafilterStayDuration = 3.0f;

        [Header("Mug")]
        public Vector3 mugUnderPortafilterPos = new Vector3(-0.10f, 0.11f, 0.14f);
        public Vector3 mugUnderPortafilterRot = new Vector3(180f, 0f, 0f);
        public float mugClearanceZ = 0.3f;
        public float mugMoveDuration = 1.8f;
        public float stayDuration = 2.5f;

        [Header("Gauge")]
        public Vector3 gaugeAxis = Vector3.forward;
        public float gaugeAngle = 45f;
        public float gaugeOscillateAngle = 8f;
        public float gaugeOscillateSpeed = 18f;

        enum State { Idle, Detach, PullOut, PortafilterStay, PushIn, Attach, MoveMug, Stay, ResetMug }
        State state = State.Idle;
        float timer;

        Vector3 pfStartPos, mugStartPos;
        Quaternion pfStartRot, mugStartRot, gaugeStartRot;

        public override string Prompt => "Brew coffee";

        void Awake()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLower();
                if (!portafilter && n.Contains("portafilter_right")) portafilter = t;
                if (!mug && n.Contains("coffee_mug_interactive")) mug = t;
                if (!gaugePointer && (n.Contains("pointer") || n.Contains("coffee_machine.001"))) gaugePointer = t;
            }
            if (portafilter) { pfStartPos = portafilter.localPosition; pfStartRot = portafilter.localRotation; }
            if (mug) { mugStartPos = mug.localPosition; mugStartRot = mug.localRotation; }
            if (gaugePointer) gaugeStartRot = gaugePointer.localRotation;
        }

        public override void Interact()
        {
            if (state != State.Idle) return;
            state = State.Detach;
            timer = 0f;
        }

        void Update()
        {
            if (state == State.Idle) return;
            timer += Time.deltaTime;

            switch (state)
            {
                case State.Detach:
                {
                    float t = Smooth(timer / stepDuration);
                    if (portafilter) portafilter.localPosition = Vector3.Lerp(pfStartPos, pfStartPos + detachOffset, t);
                    if (timer >= stepDuration) { state = State.PullOut; timer = 0f; }
                    break;
                }
                case State.PullOut:
                {
                    float t = Smooth(timer / stepDuration);
                    if (portafilter)
                    {
                        portafilter.localPosition = Vector3.Lerp(pfStartPos + detachOffset, pfStartPos + detachOffset + pullOffset, t);
                        portafilter.localRotation = Quaternion.Slerp(pfStartRot, pfStartRot * Quaternion.Euler(pullRotation), t);
                    }
                    if (timer >= stepDuration) { state = State.PortafilterStay; timer = 0f; }
                    break;
                }
                case State.PortafilterStay:
                {
                    if (timer >= portafilterStayDuration) { state = State.PushIn; timer = 0f; }
                    break;
                }
                case State.PushIn:
                {
                    float t = Smooth(timer / stepDuration);
                    if (portafilter)
                    {
                        portafilter.localPosition = Vector3.Lerp(pfStartPos + detachOffset + pullOffset, pfStartPos + detachOffset, t);
                        portafilter.localRotation = Quaternion.Slerp(pfStartRot * Quaternion.Euler(pullRotation), pfStartRot, t);
                    }
                    if (timer >= stepDuration) { state = State.Attach; timer = 0f; }
                    break;
                }
                case State.Attach:
                {
                    float t = Smooth(timer / stepDuration);
                    if (portafilter) portafilter.localPosition = Vector3.Lerp(pfStartPos + detachOffset, pfStartPos, t);
                    if (timer >= stepDuration)
                    {
                        if (portafilter) { portafilter.localPosition = pfStartPos; portafilter.localRotation = pfStartRot; }
                        state = State.MoveMug; timer = 0f;
                    }
                    break;
                }
                case State.MoveMug:
                {
                    float u = Mathf.Clamp01(timer / mugMoveDuration);
                    if (mug)
                    {
                        mug.localPosition = EvalMugPath(u);
                        mug.localRotation = Quaternion.Slerp(mugStartRot, Quaternion.Euler(mugUnderPortafilterRot), Smooth(u));
                    }
                    if (timer >= mugMoveDuration) { state = State.Stay; timer = 0f; }
                    break;
                }
                case State.Stay:
                {
                    if (gaugePointer)
                    {
                        float u = Mathf.Clamp01(timer / stayDuration);
                        float ang;
                        if (u < 0.2f) ang = Mathf.Lerp(0f, gaugeAngle, Smooth(u / 0.2f));
                        else if (u < 0.8f) ang = gaugeAngle + Mathf.Sin((u - 0.2f) * stayDuration * gaugeOscillateSpeed) * gaugeOscillateAngle;
                        else ang = Mathf.Lerp(gaugeAngle, 0f, Smooth((u - 0.8f) / 0.2f));
                        gaugePointer.localRotation = gaugeStartRot * Quaternion.AngleAxis(ang, gaugeAxis);
                    }
                    if (timer >= stayDuration)
                    {
                        if (gaugePointer) gaugePointer.localRotation = gaugeStartRot;
                        state = State.ResetMug; timer = 0f;
                    }
                    break;
                }
                case State.ResetMug:
                {
                    float u = Mathf.Clamp01(timer / mugMoveDuration);
                    if (mug)
                    {
                        mug.localPosition = EvalMugPath(1f - u);
                        mug.localRotation = Quaternion.Slerp(Quaternion.Euler(mugUnderPortafilterRot), mugStartRot, Smooth(u));
                    }
                    if (timer >= mugMoveDuration)
                    {
                        if (mug) { mug.localPosition = mugStartPos; mug.localRotation = mugStartRot; }
                        state = State.Idle;
                    }
                    break;
                }
            }
        }

        Vector3 EvalMugPath(float u)
        {
            Vector3 p1 = new Vector3(mugStartPos.x, mugStartPos.y, mugClearanceZ);
            Vector3 p2 = new Vector3(mugUnderPortafilterPos.x, mugUnderPortafilterPos.y, mugClearanceZ);
            if (u < 1f / 3f) return Vector3.Lerp(mugStartPos, p1, Smooth(u * 3f));
            if (u < 2f / 3f) return Vector3.Lerp(p1, p2, Smooth((u - 1f / 3f) * 3f));
            return Vector3.Lerp(p2, mugUnderPortafilterPos, Smooth((u - 2f / 3f) * 3f));
        }

        static float Smooth(float x)
        {
            x = Mathf.Clamp01(x);
            return x * x * (3f - 2f * x);
        }
    }
}
