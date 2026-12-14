using HappyHarvest;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// «Hablar con los animales»: cerca de una vaca, un cerdo o una gallina, F abre una burbuja con su onomatopeya.
    /// Funciona con la madre y con el hijo. Código propio, sin recursos de terceros.
    /// </summary>
    public class AnimalTalk : MonoBehaviour
    {
        private const float TalkDistance = 2.5f;
        private const float BubbleSeconds = 2.6f;

        private BasicAnimalMovement[] m_Animals = new BasicAnimalMovement[0];
        private float m_NextScan;
        private BasicAnimalMovement m_Near;
        private BasicAnimalMovement m_Talking;
        private string m_Text;
        private float m_Until;
        private readonly HashSet<string> m_Warned = new();
        private GUIStyle m_Hint, m_Bubble, m_Name;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("AnimalTalk");
            DontDestroyOnLoad(go);
            go.AddComponent<AnimalTalk>();
        }

        private static string Species(BasicAnimalMovement a)
        {
            string s = a.name.ToLowerInvariant();
            if (a.transform.parent != null) s += " " + a.transform.parent.name.ToLowerInvariant();
            if (a.AnimalSound != null) foreach (var c in a.AnimalSound) if (c != null) s += " " + c.name.ToLowerInvariant();
            if (s.Contains("pig") || s.Contains("cerd") || s.Contains("pork")) return "cerdo";
            if (s.Contains("chick") || s.Contains("hen") || s.Contains("gall") || s.Contains("rooster")) return "gallina";
            if (s.Contains("cow") || s.Contains("vaca") || s.Contains("cattle")) return "vaca";
            return null;
        }

        private static string Sound(string species)
        {
            switch (species)
            {
                case "vaca": return "Muuuuu";
                case "gallina": return "Cok cok cok";
                default: return "Oinkk";
            }
        }

        private static string Article(string species) => species == "vaca" || species == "gallina" ? "la " + species : "el " + species;

        private void Update()
        {
            var kb = Keyboard.current;
            var chars = CharacterManager.Instance;
            if (kb == null || chars == null || chars.Active == null) return;

            if (Time.unscaledTime >= m_NextScan)
            {
                m_NextScan = Time.unscaledTime + 1.5f;
                m_Animals = FindObjectsByType<BasicAnimalMovement>();
            }

            m_Near = null;
            if (Time.timeScale <= 0f || !chars.Active.CanControl) return;
            var crisis = CrisisManager.Instance;
            if (crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active)) return;
            foreach (var n in NeighborNpc.All)
                if (Vector2.Distance(chars.Active.transform.position, n.transform.position) < 3f) return; // F es para el vecino

            float best = TalkDistance;
            foreach (var a in m_Animals)
            {
                if (a == null) continue;
                float d = Vector2.Distance(chars.Active.transform.position, a.transform.position);
                if (d <= best) { best = d; m_Near = a; }
            }
            if (m_Near == null) return;

            string sp = Species(m_Near);
            if (sp == null)
            {
                if (m_Warned.Add(m_Near.name)) Debug.Log("[AnimalTalk] Animal sin especie reconocida: '" + m_Near.name + "'");
                m_Near = null;
                return;
            }

            if (kb.fKey.wasPressedThisFrame && Time.unscaledTime >= m_Until)
            {
                m_Text = Sound(sp) + "…";
                m_Talking = m_Near;
                m_Until = Time.unscaledTime + BubbleSeconds;
            }
        }

        private void Styles()
        {
            m_Hint = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleCenter };
            m_Bubble = new GUIStyle(GUI.skin.box) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            m_Name = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Italic, alignment = TextAnchor.UpperCenter };
        }

        private void OnGUI()
        {
            var cam = Camera.main;
            if (cam == null) return;
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            if (m_Hint == null) Styles();

            if (m_Talking != null && Time.unscaledTime < m_Until)
            {
                Vector3 sp = cam.WorldToScreenPoint(m_Talking.transform.position + Vector3.up * 1.6f);
                if (sp.z < 0f) return;
                string sps = Species(m_Talking) ?? "animal";
                float bw = 300f, bh = m_Bubble.CalcHeight(new GUIContent(m_Text), bw - 20f) + 26f;
                var r = new Rect(sp.x / scale - bw / 2f, (Screen.height - sp.y) / scale - bh, bw, bh);
                GUI.Box(r, m_Text, m_Bubble);
                GUI.Label(new Rect(r.x, r.y + 2f, r.width, 18f), Article(sps).Substring(0, 1).ToUpper() + Article(sps).Substring(1), m_Name);
                return;
            }
            if (m_Near != null)
            {
                Vector3 sp = cam.WorldToScreenPoint(m_Near.transform.position + Vector3.up * 1.6f);
                if (sp.z < 0f) return;
                string label = "F: hablar con " + Article(Species(m_Near));
                GUI.Box(new Rect(sp.x / scale - 110f, (Screen.height - sp.y) / scale - 28f, 220f, 26f), label, m_Hint);
            }
        }
    }
}
