using HappyHarvest;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// Cuadro de la casa: cerca del cuadro (escena House_Interior), F muestra la fotografía a pantalla completa.
    /// La imagen es Resources/Cuadro/FotoFamilia (1024x1024; la foto ocupa el centro, con bandas negras a los lados).
    /// Esc, F, Enter, Espacio o clic la cierran. Código propio; la fotografía es material personal del autor.
    /// </summary>
    public class PaintingView : MonoBehaviour
    {
        private const string PaintingName = "paintings_3"; // uno de los cuatro cuadros de la casa
        private const float NearDistance = 3.5f;
        private const float PhotoWidthRatio = 813f / 1024f; // parte útil de la textura (ancho), centrada

        private Transform m_Painting;
        private Texture2D m_Tex;
        private bool m_Open, m_Near;
        private float m_NextScan;
        private PlayerController m_Locked;
        private GUIStyle m_Hint, m_Big, m_Small;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("PaintingView");
            DontDestroyOnLoad(go);
            go.AddComponent<PaintingView>();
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
            if (kb == null) return;

            if (m_Open)
            {
                if (kb.escapeKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame ||
                    kb.spaceKey.wasPressedThisFrame || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
                    Close();
                return;
            }

            m_Near = false;
            if (chars == null || chars.Active == null || Time.timeScale <= 0f || !chars.Active.CanControl) return;
            var crisis = CrisisManager.Instance;
            if (crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active)) return;

            if (m_Painting == null && Time.unscaledTime >= m_NextScan)
            {
                m_NextScan = Time.unscaledTime + 1f;
                var go = GameObject.Find(PaintingName);
                if (go != null) m_Painting = go.transform;
            }
            if (m_Painting == null) return;

            m_Near = Vector2.Distance(chars.Active.transform.position, m_Painting.position) <= NearDistance;
            if (m_Near && kb.fKey.wasPressedThisFrame)
            {
                if (m_Tex == null) m_Tex = Resources.Load<Texture2D>("Cuadro/FotoFamilia");
                if (m_Tex == null) { Debug.LogWarning("[PaintingView] Falta Resources/Cuadro/FotoFamilia"); return; }
                m_Open = true;
                m_Locked = chars.Active;
                m_Locked.ToggleControl(false);
            }
        }

        private void OnDestroy() { if (m_Open) Close(); }

        private void OnGUI()
        {
            if (!m_Open && !m_Near) return;
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float w = Screen.width / scale, h = Screen.height / scale;
            if (m_Hint == null)
            {
                m_Hint = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleCenter };
                m_Big = new GUIStyle(GUI.skin.box) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                m_Small = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter };
            }

            if (!m_Open)
            {
                GUI.Box(new Rect(w / 2f - 190f, h - 150f, 380f, 56f), "F: mirar el cuadro", m_Big);
                return;
            }

            var prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.85f);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = prev;

            float ph = h - 120f;                          // alto de la foto en pantalla
            float pw = ph * (PhotoWidthRatio * m_Tex.width) / m_Tex.height;
            var photo = new Rect((w - pw) / 2f, 50f, pw, ph);
            // marco de madera
            GUI.color = new Color(0.36f, 0.24f, 0.13f);
            GUI.DrawTexture(new Rect(photo.x - 14f, photo.y - 14f, pw + 28f, ph + 28f), Texture2D.whiteTexture);
            GUI.color = prev;
            float u0 = (1f - PhotoWidthRatio) / 2f;
            GUI.DrawTextureWithTexCoords(photo, m_Tex, new Rect(u0, 0f, PhotoWidthRatio, 1f));
            GUI.Label(new Rect(0, h - 50f, w, 28f), "Clic, Esc o F para cerrar", m_Small);
        }
    }
}
