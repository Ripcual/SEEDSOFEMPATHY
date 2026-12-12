using UnityEngine;
using UnityEngine.InputSystem;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// Música de fondo: una pista tranquila de día y otra más pensativa de noche y durante la crisis.
    /// Los archivos se buscan en Resources/Music: "Calm" (día) y "Night" (noche/crisis). Si falta alguno, ese canal queda en silencio.
    /// M silencia o activa la música.
    /// </summary>
    public class MusicManager : MonoBehaviour
    {
        private const float CalmVolume = 0.35f;
        private const float NightVolume = 0.30f;
        private const float FadeSpeed = 0.35f; // volumen por segundo

        private AudioSource m_Calm;
        private AudioSource m_Night;
        private bool m_Muted;

        public static bool Muted => s_Instance != null && s_Instance.m_Muted;
        private static MusicManager s_Instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            if (s_Instance != null) return;
            var go = new GameObject("MusicManager");
            DontDestroyOnLoad(go);
            s_Instance = go.AddComponent<MusicManager>();
        }

        private void Awake()
        {
            m_Calm = Make("Music/Calm");
            m_Night = Make("Music/Night");
        }

        private AudioSource Make(string path)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.volume = 0f;
            src.ignoreListenerPause = true;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null) { Debug.LogWarning("MusicManager: no se encuentra Resources/" + path); return src; }
            src.clip = clip;
            src.Play();
            return src;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.mKey.wasPressedThisFrame) m_Muted = !m_Muted;

            bool night = IsNight();
            float calmTarget = (!night && !m_Muted) ? CalmVolume : 0f;
            float nightTarget = (night && !m_Muted) ? NightVolume : 0f;
            // Si falta la pista de noche, la de día sigue sonando.
            if (night && m_Night.clip == null && !m_Muted) calmTarget = CalmVolume * 0.6f;

            Fade(m_Calm, calmTarget);
            Fade(m_Night, nightTarget);
        }

        private static void Fade(AudioSource s, float target)
        {
            if (s == null || s.clip == null) return;
            s.volume = Mathf.MoveTowards(s.volume, target, FadeSpeed * Time.unscaledDeltaTime);
        }

        private static bool IsNight()
        {
            var crisis = CrisisManager.Instance;
            if (crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active)) return true;
            var gm = HappyHarvest.GameManager.Instance;
            if (gm == null) return false;
            float hour = gm.CurrentDayRatio * 24f;
            return hour >= 21f || hour < 6f;
        }
    }
}
