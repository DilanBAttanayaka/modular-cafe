using UnityEngine;
using UnityEngine.InputSystem;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Add next to FirstPersonController. Looks through the camera for an Interactable
    /// and triggers it with E (or gamepad West button). Shows a simple on-screen prompt.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        public float range = 2.5f;
        public LayerMask mask = ~0;

        FirstPersonController fpc;
        Interactable current;
        GUIStyle style;

        void Awake() => fpc = GetComponent<FirstPersonController>();

        void Update()
        {
            current = null;
            var cam = fpc ? fpc.cam : Camera.main;
            if (!cam) return;
            var hits = Physics.RaycastAll(cam.transform.position, cam.transform.forward, range, mask,
                QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            foreach (var h in hits)
            {
                if (h.transform.IsChildOf(transform) || h.distance >= best) continue;
                var inter = h.collider.GetComponentInParent<Interactable>();
                if (!inter && h.collider.GetComponentInChildren<Interactable>()) continue;
                best = h.distance;
                current = inter;
            }
            bool pressed = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
                           (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame);
            if (current && pressed) current.Interact();
        }


        // ---- Cozy cafe style prompt: cream pill, espresso text, caramel "E" key badge ----
        static readonly Color Cream = new Color(0.98f, 0.93f, 0.82f, 0.95f);
        static readonly Color Espresso = new Color(0.27f, 0.16f, 0.10f, 1f);
        static readonly Color Caramel = new Color(0.78f, 0.49f, 0.24f, 1f);
        static readonly Color Shadow = new Color(0.15f, 0.08f, 0.04f, 0.35f);

        Texture2D pillTex, badgeTex, shadowTex;
        GUIStyle textStyle, keyStyle, pillStyle, shadowStyle;
        float fade;

        static Texture2D RoundedTex(Color c, int size = 32, int radius = 16)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, radius, size - radius), cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    var px = c; if (radius > 0) px.a *= Mathf.Clamp01(radius - d + 0.5f);
                    t.SetPixel(x, y, px);
                }
            t.Apply();
            return t;
        }

        void BuildStyles()
        {
            pillTex = RoundedTex(Cream, 24, 8); badgeTex = RoundedTex(Caramel); shadowTex = RoundedTex(Shadow, 24, 8);
            pillStyle = new GUIStyle { border = new RectOffset(8, 8, 8, 8) }; pillStyle.normal.background = pillTex;
            shadowStyle = new GUIStyle { border = new RectOffset(8, 8, 8, 8) }; shadowStyle.normal.background = shadowTex;
            textStyle = new GUIStyle { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            textStyle.normal.textColor = Espresso;
            keyStyle = new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            keyStyle.normal.textColor = new Color(1f, 0.97f, 0.9f);
            keyStyle.normal.background = badgeTex;
            keyStyle.border = new RectOffset(15, 15, 15, 15);
        }

        void OnDestroy()
        {
            if (pillTex) Destroy(pillTex); if (badgeTex) Destroy(badgeTex); if (shadowTex) Destroy(shadowTex);
        }

        void OnGUI()
        {
            fade = Mathf.MoveTowards(fade, current ? 1f : 0f, Time.unscaledDeltaTime * 6f);
            if (fade <= 0f) return;
            if (pillTex == null) BuildStyles();
            string label = current ? current.Prompt : lastLabel;
            if (current) lastLabel = label;

            float s = Screen.height / 1080f;
            textStyle.fontSize = Mathf.RoundToInt(26 * s);
            keyStyle.fontSize = Mathf.RoundToInt(26 * s);
            float badge = 48 * s, pad = 18 * s, gap = 14 * s;
            float textW = textStyle.CalcSize(new GUIContent(label)).x;
            float w = pad + badge + gap + textW + pad * 1.2f, h = badge + pad;
            float lift = (1f - fade) * 10f * s;
            var pill = new Rect((Screen.width - w) / 2f, Screen.height * 0.62f + lift, w, h);

            var old = GUI.color;
            GUI.color = new Color(1, 1, 1, fade);
            var sh = pill; sh.y += 4 * s;
            GUI.Box(sh, GUIContent.none, shadowStyle);
            GUI.Box(pill, GUIContent.none, pillStyle);
            GUI.Box(new Rect(pill.x + pad * 0.5f, pill.y + (h - badge) / 2f, badge, badge), "E", keyStyle);
            GUI.Label(new Rect(pill.x + pad * 0.5f + badge + gap, pill.y, textW + pad, h), label, textStyle);
            GUI.color = old;
        }
        string lastLabel = "";
    }
}
