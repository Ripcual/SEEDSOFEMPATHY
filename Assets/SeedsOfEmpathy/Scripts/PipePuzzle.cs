using HappyHarvest;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// Minijuego «Riego del jardín»: el hijo gira tuberías (5x5) para llevar el agua desde el depósito (izquierda arriba)
    /// hasta el huerto (derecha abajo). Se abre con F junto al banco de trabajo (objeto Warehouse) controlando al hijo.
    /// Al completarlo, el agua de la tierra regada dura un 50 % más (WaterMultiplier). Código propio, sin recursos de terceros.
    /// </summary>
    public class PipePuzzle : MonoBehaviour
    {
        public static float WaterMultiplier = 1f;
        private const float RewardMultiplier = 1.5f; // 60 s -> 90 s

        private const int N = 5;
        private const int Up = 1, Right = 2, Down = 4, Left = 8;
        private const float NearDistance = 4.5f;

        private readonly int[,] m_Tiles = new int[N, N];
        private bool[,] m_Wet = new bool[N, N];
        private bool m_Open, m_Solved, m_Won;
        private PlayerController m_Locked;
        private Transform m_Bench;
        private bool m_Near;
        private GUIStyle m_Title, m_Text, m_Box, m_Big;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { WaterMultiplier = 1f; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("PipePuzzle");
            DontDestroyOnLoad(go);
            go.AddComponent<PipePuzzle>();
        }

        private static int Rot(int m) => ((m << 1) | (m >> 3)) & 15;

        private void Generate()
        {
            // camino monótono (derecha/abajo) de (0,0) a (N-1,N-1); el resto son piezas de relleno
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                int r = Random.Range(0, 3);
                int m = r == 0 ? (Up | Down) : r == 1 ? (Up | Right) : (Up | Right | Down);
                m_Tiles[y, x] = m;
            }
            int cx = 0, cy = 0, from = Left;
            while (true)
            {
                int to;
                if (cx == N - 1 && cy == N - 1) to = Right;
                else if (cx == N - 1) to = Down;
                else if (cy == N - 1) to = Right;
                else to = Random.value < 0.5f ? Right : Down;
                m_Tiles[cy, cx] = from | to;
                if (cx == N - 1 && cy == N - 1) break;
                if (to == Right) { cx++; from = Left; } else { cy++; from = Up; }
            }
            do
            {
                for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
                    for (int k = Random.Range(0, 4); k > 0; k--) m_Tiles[y, x] = Rot(m_Tiles[y, x]);
                Flood();
            } while (m_Won);
        }

        private void Flood()
        {
            m_Wet = new bool[N, N];
            m_Won = false;
            if ((m_Tiles[0, 0] & Left) == 0) return;
            var stack = new System.Collections.Generic.Stack<Vector2Int>();
            m_Wet[0, 0] = true; stack.Push(Vector2Int.zero);
            while (stack.Count > 0)
            {
                var p = stack.Pop();
                int m = m_Tiles[p.y, p.x];
                if (p.x == N - 1 && p.y == N - 1 && (m & Right) != 0) m_Won = true;
                TryGo(p, m, Up, 0, -1, Down, stack);
                TryGo(p, m, Down, 0, 1, Up, stack);
                TryGo(p, m, Left, -1, 0, Right, stack);
                TryGo(p, m, Right, 1, 0, Left, stack);
            }
        }

        private void TryGo(Vector2Int p, int m, int dir, int dx, int dy, int back, System.Collections.Generic.Stack<Vector2Int> st)
        {
            if ((m & dir) == 0) return;
            int nx = p.x + dx, ny = p.y + dy;
            if (nx < 0 || ny < 0 || nx >= N || ny >= N || m_Wet[ny, nx]) return;
            if ((m_Tiles[ny, nx] & back) == 0) return;
            m_Wet[ny, nx] = true; st.Push(new Vector2Int(nx, ny));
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
                if (kb.escapeKey.wasPressedThisFrame || crisisOn || chars.ActiveRole != CharacterRole.Hijo) Close();
                else if (m_Won && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame)) Close();
                return;
            }

            m_Near = false;
            if (Time.timeScale <= 0f || crisisOn || chars.ActiveRole != CharacterRole.Hijo || !chars.Active.CanControl) return;
            if (m_Bench == null)
            {
                var w = FindFirstObjectByType<Warehouse>(); // el almacén
                if (w != null) m_Bench = w.transform;
                else if (crisis != null && crisis.Site != null) m_Bench = crisis.Site.transform;
                else return;
            }
            float d = BenchDistance(chars.Active.transform.position);
            m_Near = d <= NearDistance;
            if (m_Near && !m_Solved && kb.fKey.wasPressedThisFrame)
            {
                Generate();
                m_Open = true;
                m_Locked = chars.Active;
                m_Locked.ToggleControl(false);
            }
        }

        private float BenchDistance(Vector2 p)
        {
            var col = m_Bench.GetComponentInChildren<Collider2D>();
            if (col != null && col.enabled) return Vector2.Distance(p, col.ClosestPoint(p));
            var rend = m_Bench.GetComponentInChildren<Renderer>();
            if (rend != null) return Vector2.Distance(p, rend.bounds.ClosestPoint(p));
            return Vector2.Distance(p, m_Bench.position);
        }

        private void OnDestroy() { if (m_Open) Close(); }

        private void Styles()
        {
            m_Title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            m_Text = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            m_Big = new GUIStyle(GUI.skin.box) { fontSize = 32, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            m_Box = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        }

        private static void Fill(Rect r, Color c)
        {
            var prev = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = prev;
        }

        private void OnGUI()
        {
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float w = Screen.width / scale, h = Screen.height / scale;
            if (m_Title == null) Styles();

            if (!m_Open)
            {
                if (m_Near)
                {
                    float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f);
                    var r = new Rect(w / 2f - 330f, h - 190f, 660f, 78f);
                    var prev = GUI.color;
                    GUI.color = m_Solved ? Color.white : Color.Lerp(new Color(1f, 0.85f, 0.35f), Color.white, pulse * 0.5f);
                    GUI.Box(r, m_Solved ? "El riego del jardín ya está construido" : "Pulsa  F  para construir el riego del jardín", m_Big);
                    GUI.color = prev;
                    if (!m_Solved) GUI.Label(new Rect(r.x, r.yMax + 2f, r.width, 26f), "Así el agua del huerto durará más", m_Text);
                }
                return;
            }

            const float cell = 84f;
            float gw = cell * N;
            var panel = new Rect(w / 2f - gw / 2f - 30, h / 2f - gw / 2f - 90, gw + 60, gw + 160);
            GUI.Box(panel, GUIContent.none, m_Box);
            GUI.Label(new Rect(panel.x, panel.y + 8, panel.width, 30), "Riego del jardín", m_Title);
            GUI.Label(new Rect(panel.x + 20, panel.y + 40, panel.width - 40, 40),
                "Haz clic en una pieza para girarla y lleva el agua del depósito (izquierda) al huerto (derecha).", m_Text);

            float ox = panel.x + 30, oy = panel.y + 90;
            Fill(new Rect(ox - 14, oy + cell / 2f - 6, 14, 12), new Color(0.25f, 0.6f, 0.95f));
            Fill(new Rect(ox + gw, oy + gw - cell / 2f - 6, 14, 12), m_Won ? new Color(0.25f, 0.6f, 0.95f) : new Color(0.45f, 0.45f, 0.45f));

            var ev = Event.current;
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                var r = new Rect(ox + x * cell, oy + y * cell, cell - 3f, cell - 3f);
                Fill(r, new Color(0.16f, 0.14f, 0.12f));
                int m = m_Tiles[y, x];
                Color pc = m_Wet[y, x] ? new Color(0.3f, 0.7f, 1f) : new Color(0.7f, 0.55f, 0.35f);
                float t = 18f, cxp = r.center.x, cyp = r.center.y;
                Fill(new Rect(cxp - t / 2f, cyp - t / 2f, t, t), pc);
                if ((m & Up) != 0) Fill(new Rect(cxp - t / 2f, r.y, t, r.height / 2f), pc);
                if ((m & Down) != 0) Fill(new Rect(cxp - t / 2f, cyp, t, r.height / 2f), pc);
                if ((m & Left) != 0) Fill(new Rect(r.x, cyp - t / 2f, r.width / 2f, t), pc);
                if ((m & Right) != 0) Fill(new Rect(cxp, cyp - t / 2f, r.width / 2f, t), pc);

                if (!m_Won && ev.type == EventType.MouseDown && ev.button == 0 && r.Contains(ev.mousePosition))
                {
                    m_Tiles[y, x] = Rot(m);
                    Flood();
                    if (m_Won)
                    {
                        m_Solved = true;
                        WaterMultiplier = RewardMultiplier;
                        DayGoals.IrrigationBuilt = true;
                    }
                    ev.Use();
                }
            }

            string msg = m_Won ? "¡Riego construido! El agua del huerto durará más (60 s → 90 s).\nEnter para cerrar" : "Esc para salir";
            GUI.Label(new Rect(panel.x + 10, panel.yMax - 62, panel.width - 20, 54), msg, m_Text);
        }
    }
}
