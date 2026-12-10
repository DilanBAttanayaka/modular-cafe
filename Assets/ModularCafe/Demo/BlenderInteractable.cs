using UnityEngine;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Interacting with the blender:
    /// 1) Turns the LED light black (off) and plays a lid bounce animation.
    /// 2) When the lid finishes, immediately spins the blades and turns the LED green.
    /// </summary>
    public class BlenderInteractable : Interactable
    {
        public Transform lid;
        public Transform blades;
        public Renderer ledRenderer;
        public int ledMaterialIndex = 4;

        [Header("Lid Bounce")]
        public float bounceHeight = 0.08f;
        public float lidDuration = 0.65f;

        [Header("Blade Spin")]
        public float bladeSpeed = 1440f;
        public float spinDuration = 2.5f;

        enum State { Idle, LidBounce, Spinning }
        State state = State.Idle;
        float timer;
        Vector3 lidClosedPos;
        Material ledMat;
        Renderer bladesRenderer;

        public override string Prompt => "Blend";

        void Awake()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLower();
                if (!lid && n.Contains("lid")) lid = t;
                if (!blades && n.Contains("blade")) blades = t;
                if (!ledRenderer && n.Contains("pitcher_glass_jar")) ledRenderer = t.GetComponent<Renderer>();
            }

            if (lid) lidClosedPos = lid.localPosition;
            if (blades) bladesRenderer = blades.GetComponent<Renderer>();
            if (ledRenderer && ledMaterialIndex >= 0 && ledMaterialIndex < ledRenderer.materials.Length)
            {
                ledMat = ledRenderer.materials[ledMaterialIndex];
            }
        }

        public override void Interact()
        {
            SetLedColor(Color.black, Color.black);
            state = State.LidBounce;
            timer = 0f;
        }

        void Update()
        {
            if (state == State.LidBounce)
            {
                timer += Time.deltaTime;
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
                    state = State.Spinning;
                    timer = 0f;
                    SetLedColor(Color.green, Color.green * 2f);
                }
            }
            else if (state == State.Spinning)
            {
                timer += Time.deltaTime;
                if (blades)
                {
                    Vector3 pivot = bladesRenderer ? bladesRenderer.bounds.center : blades.position;
                    blades.RotateAround(pivot, blades.up, bladeSpeed * Time.deltaTime);
                }

                if (timer >= spinDuration)
                {
                    state = State.Idle;
                    SetLedColor(Color.black, Color.black);
                }
            }
        }

        void SetLedColor(Color baseColor, Color emissionColor)
        {
            if (!ledMat) return;
            if (ledMat.HasProperty("_BaseColor")) ledMat.SetColor("_BaseColor", baseColor);
            if (ledMat.HasProperty("_Color")) ledMat.SetColor("_Color", baseColor);
            if (ledMat.HasProperty("_EmissionColor"))
            {
                ledMat.EnableKeyword("_EMISSION");
                ledMat.SetColor("_EmissionColor", emissionColor);
            }
        }
    }
}
