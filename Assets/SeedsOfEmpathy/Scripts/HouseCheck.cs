using HappyHarvest;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// Minijuego «Dejar la casa cerrada» (madre). Al atardecer, junto a la casa, pulsa F: hay 4 cosas que comprobar una vez.
    /// Después aparece «la duda»: puedes volver a comprobar (alivio breve, la duda vuelve más fuerte y pasa el tiempo)
    /// o respirar y esperar (sube y luego baja del todo). Con el hijo cerca la duda sube más despacio.
    /// Al terminar, la tensión de la noche arranca más baja (TensionFactor). Código propio, sin recursos de terceros.
    /// </summary>
    public class HouseCheck : MonoBehaviour
    {
        /// <summary>Multiplicador de la tensión de la crisis (1 = sin cambio). Lo lee CrisisManager.</summary>
        public static float TensionFactor = 1f;

        private const float StartHour = 17f;
        private const float NearDistance = 4.5f;
        private const float BreathSeconds = 8f;
        private const float BreathPeak = 2.5f;
        private static readonly string[] Things = { "La puerta de casa", "La llave del agua", "El candado del gallinero", "La lámpara del porche" };

        private enum Phase { Checking, Doubt, Done }

        private bool m_Open, m_Solved, m_Near, m_Avail;
        private Phase m_Phase;
        private readonly bool[] m_Checked = new bool[4];
        private float m_Doubt;
        private int m_Rechecks;
        private bool m_Breathing;
        private float m_BT, m_BStart;
        private string m_Msg = "";
        private Transform m_Home;
        private PlayerController m_Locked;
        private GUIStyle m_Title, m_Text, m_Box, m_Big, m_Btn;
        private Texture2D m_Tex;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { TensionFactor = 1f; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("HouseCheck");
            DontDestroyOnLoad(go);
            go.AddComponent<HouseCheck>();
        }

        private static float Hour() => GameManager.Instance != null ? GameManager.Instance.CurrentDayRatio * 24f : 0f;

        private void Open()
        {
            m_Open = true;
            m_Phase = Phase.Checking;
            for (int i = 0; i < 4; i++) m_Checked[i] = false;
            m_Doubt = 0f; m_Rechecks = 0; m_Breathing = false;
            m_Msg = "Comprueba cada cosa una vez.";
            m_Locked = CharacterManager.Instance.Active;
            m_Locked.ToggleControl(false);
        }

        private void Close()
        {
            m_Open = false;
            if (m_Locked != null) m_Locked.ToggleControl(true);
            m_Locked = null;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var chars = CharacterManager.Instance;
            if (kb == null || chars == null || chars.Active == null) return;
            var crisis = CrisisManager.Instance;
            bool crisisOn = crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active);

            if (m_Open)
            {
                if (kb.escapeKey.wasPressedThisFrame || crisisOn || chars.ActiveRole != CharacterRole.Madre) { Close(); return; }
                if (m_Phase == Phase.Done) { if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame) Close(); return; }
                if (m_Phase == Phase.Doubt) TickDoubt(Time.unscaledDeltaTime, chars);
                return;
            }

            m_Near = false;
            if (Time.timeScale <= 0f || crisisOn || m_Solved || chars.ActiveRole != CharacterRole.Madre || !chars.Active.CanControl) return;
            if (m_Home == null)
            {
                var go = GameObject.Find("HouseSpawn");
                if (go != null) m_Home = go.transform;
                else { var sp = FindFirstObjectByType<SpawnPoint>(); if (sp == null) return; m_Home = sp.transform; }
            }
            m_Near = Vector2.Distance(chars.Active.transform.position, m_Home.position) <= NearDistance;
            float hour = Hour();
            m_Avail = hour >= StartHour && hour < 24f;
            if (m_Near && m_Avail && kb.fKey.wasPressedThisFrame) Open();
        }

        private void TickDoubt(float dt, CharacterManager chars)
        {
            if (m_Breathing)
            {
                m_BT += dt;
                float peak = Mathf.Max(m_BStart, 0.85f);
                if (m_BT < BreathPeak) m_Doubt = Mathf.Lerp(m_BStart, peak, m_BT / BreathPeak);
                else m_Doubt = Mathf.Lerp(peak, 0f, (m_BT - BreathPeak) / (BreathSeconds - BreathPeak));
                m_Msg = m_BT < BreathPeak ? "La duda sube. Es normal. No hagas nada, solo respira."
                                           : "Sigue respirando… la duda está bajando sola.";
                if (m_BT >= BreathSeconds) Finish();
                return;
            }
            var hijo = chars.Get(CharacterRole.Hijo);
            bool hijoNear = hijo != null && Vector2.Distance(hijo.transform.position, chars.Active.transform.position) <= 6f;
            float rate = 0.06f * (1f + 0.25f * m_Rechecks) * (hijoNear ? 0.5f : 1f);
            m_Doubt = Mathf.Min(1f, m_Doubt + rate * dt);
            m_Msg = (m_Doubt > 0.7f ? "«¿Y si no la he cerrado bien?» La duda es muy fuerte ahora." : "«¿Y si no la he cerrado bien?»")
                    + (hijoNear ? "\nTu hijo está cerca: la duda sube más despacio." : "");
        }

        private void Recheck()
        {
            m_Breathing = false;
            m_Rechecks++;
            m_Doubt = Mathf.Max(0.1f, m_Doubt - 0.3f);
            // repasar cuesta tiempo del día (15 min)
            var gm = GameManager.Instance;
            if (gm != null) gm.SkipToHour(Mathf.Min(23.5f, Hour() + 0.25f));
        }

        private void StartBreathing() { m_Breathing = true; m_BT = 0f; m_BStart = m_Doubt; }

        private void Finish()
        {
            m_Phase = Phase.Done;
            m_Solved = true;
            m_Breathing = false;
            m_Doubt = 0f;
            TensionFactor = Mathf.Clamp(0.6f + 0.1f * m_Rechecks, 0.6f, 0.9f);
            DayGoals.HouseChecked = true;
        }

        private void OnDestroy() { if (m_Open) Close(); }

        private void Styles()
        {
            m_Title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            m_Text = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            m_Big = new GUIStyle(GUI.skin.box) { fontSize = 32, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            m_Box = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            m_Btn = new GUIStyle(GUI.skin.button) { fontSize = 18 };
            m_Tex = Texture2D.whiteTexture;
        }

        private void Fill(Rect r, Color c)
        {
            var prev = GUI.color; GUI.color = c; GUI.DrawTexture(r, m_Tex); GUI.color = prev;
        }

        private void OnGUI()
        {
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float w = Screen.width / scale, h = Screen.height / scale;
            if (m_Title == null) Styles();

            if (!m_Open)
            {
                if (!m_Near) return;
                var r = new Rect(w / 2f - 330f, h - 190f, 660f, 78f);
                if (m_Avail)
                {
                    float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f);
                    var prev = GUI.color;
                    GUI.color = Color.Lerp(new Color(1f, 0.85f, 0.35f), Color.white, pulse * 0.5f);
                    GUI.Box(r, "Pulsa  F  para dejar la casa cerrada", m_Big);
                    GUI.color = prev;
                    GUI.Label(new Rect(r.x, r.yMax + 2f, r.width, 26f), "Cuatro cosas que comprobar antes de la noche", m_Text);
                }
                else GUI.Box(new Rect(w / 2f - 260f, h - 110f, 520f, 34f), "Al atardecer podrás dejar la casa cerrada", m_Box);
                return;
            }

            var panel = new Rect(w / 2f - 330f, h / 2f - 250f, 660f, 500f);
            GUI.Box(panel, GUIContent.none, m_Box);
            GUI.Label(new Rect(panel.x, panel.y + 10, panel.width, 30), "Dejar la casa cerrada", m_Title);
            float y = panel.y + 56;
            for (int i = 0; i < 4; i++)
            {
                GUI.Label(new Rect(panel.x + 40, y, 360, 36), Things[i], new GUIStyle(m_Text) { alignment = TextAnchor.MiddleLeft });
                if (m_Checked[i]) GUI.Label(new Rect(panel.x + 420, y, 200, 36), "Hecho", m_Text);
                else if (m_Phase == Phase.Checking && GUI.Button(new Rect(panel.x + 440, y, 170, 34), "Comprobar", m_Btn))
                {
                    m_Checked[i] = true;
                    bool all = true; foreach (var c in m_Checked) all &= c;
                    if (all) { m_Phase = Phase.Doubt; m_Doubt = 0.2f; }
                }
                y += 44;
            }

            y = panel.y + 56 + 4 * 44 + 10;
            if (m_Phase == Phase.Checking)
            {
                GUI.Label(new Rect(panel.x + 20, y + 20, panel.width - 40, 60), m_Msg, m_Text);
            }
            else if (m_Phase == Phase.Doubt)
            {
                GUI.Label(new Rect(panel.x + 20, y, panel.width - 40, 24), "Duda", m_Text);
                Fill(new Rect(panel.x + 60, y + 26, panel.width - 120, 16), new Color(0.15f, 0.15f, 0.15f));
                Fill(new Rect(panel.x + 60, y + 26, (panel.width - 120) * m_Doubt, 16), Color.Lerp(new Color(0.95f, 0.8f, 0.3f), new Color(0.9f, 0.4f, 0.2f), m_Doubt));
                GUI.Label(new Rect(panel.x + 20, y + 48, panel.width - 40, 56), m_Msg, m_Text);
                if (GUI.Button(new Rect(panel.x + 40, y + 114, 270, 44), "Volver a comprobar", m_Btn)) Recheck();
                string bl = m_Breathing ? "Respirando… (" + Mathf.CeilToInt(BreathSeconds - m_BT) + ")" : "Respirar y esperar";
                if (GUI.Button(new Rect(panel.x + 350, y + 114, 270, 44), bl, m_Btn) && !m_Breathing) StartBreathing();
                GUI.Label(new Rect(panel.x + 20, y + 164, panel.width - 40, 26),
                          m_Rechecks > 0 ? "Repasos: " + m_Rechecks + "  (cada uno hace pasar 15 minutos)" : "", m_Text);
            }
            else
            {
                GUI.Label(new Rect(panel.x + 20, y + 10, panel.width - 40, 100),
                          "La casa está cerrada. Respira.\n" + (m_Rechecks == 0 ? "Esta vez no has tenido que repasar." : "Has repasado " + m_Rechecks + (m_Rechecks == 1 ? " vez." : " veces.")) + "\nLa noche empezará con más calma.", m_Text);
                GUI.Label(new Rect(panel.x, panel.yMax - 40, panel.width, 26), "Enter para cerrar", m_Text);
            }
            if (m_Phase != Phase.Done) GUI.Label(new Rect(panel.x, panel.yMax - 34, panel.width, 24), "Esc para salir", m_Text);
        }
    }
}
