using HappyHarvest;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeedsOfEmpathy
{
    /// <summary>HUD provisional (IMGUI): personaje activo, mensajes, barra de tensión, panel de ayuda y pista de crisis.</summary>
    public class SeedsHud : MonoBehaviour
    {
        private GUIStyle m_Label;
        private GUIStyle m_Message;
        private GUIStyle m_HelpTitle;
        private GUIStyle m_HelpText;
        private GUIStyle m_HelpKey;
        private GUIStyle m_Hint;
        private GUIStyle m_Bubble;
        private GUIStyle m_Sparkle;
        private GUIStyle m_BubbleName;
        private Texture2D m_BubbleTex;
        private GUIStyle m_IntroTitle;
        private GUIStyle m_IntroBody;
        private GUIStyle m_IntroCenter;
        private GUIStyle m_HelpTitleSmall;
        private GUIStyle m_GoalText;
        private GUIStyle m_GoalNow;
        private GUIStyle m_GoalDone;
        private GUIStyle m_GoalHint;
        private GUIStyle m_BannerTitle;
        private GUIStyle m_BigTitle;
        private GUIStyle m_BigHint;

        private static readonly string[][] ChatMorning =
        {
            new[]
            {
                "Madre: ¿Has desayunado, hijo?",
                "Hijo: Un café y una tostada. Hoy me noto con la cabeza despejada.",
                "Madre: Me alegro. ¿Qué tienes pensado hacer en el taller?",
                "Hijo: Afilar las herramientas y revisar el riego. Con calma, mamá.",
                "Madre: Con calma está perfecto. No hay prisa por nada hoy.",
                "Hijo: Eso me gusta oír. Cuando no hay prisa, me concentro mejor.",
                "Madre: Pues cuando quieras un descanso, sales y tomamos algo juntos.",
                "Hijo: Trato hecho. Pero no me mires el reloj, ¿eh?",
                "Madre: Prometido. Hoy no miro ningún reloj.",
            },
            new[]
            {
                "Hijo: Mamá, ¿has contado las filas del huerto otra vez?",
                "Madre: Tres veces. Pero esta vez sí que están bien.",
                "Hijo: Si quieres, las miramos juntos luego.",
                "Madre: Me haría ilusión. Gracias, hijo.",
                "Hijo: Es que me gusta cuando las cosas están en su sitio. Me da paz.",
                "Madre: A mí también, aunque a veces me paso de ordenada.",
                "Hijo: Un poco, sí. Pero se agradece. Lo sabes.",
                "Madre: Lo sé. Y tú me recuerdas que no todo tiene que ser perfecto.",
                "Hijo: Pues entre los dos igual lo conseguimos.",
            },
        };

        private static readonly string[][] ChatAfternoon =
        {
            new[]
            {
                "Madre: ¿Has comido algo, hijo?",
                "Hijo: Sí, un plato de arroz. Ahora me tomo un rato en el taller.",
                "Madre: Haces bien en descansar un poco entre tarea y tarea.",
                "Hijo: Eso intento, mamá. Antes no sabía parar. Ahora sé cuándo toca.",
                "Madre: Eso es mucho. A mí todavía me cuesta.",
                "Hijo: Pues hoy te toca a ti. Siéntate cinco minutos, que las plantas esperan.",
                "Madre: Está bien, está bien. Cinco minutos.",
                "Hijo: Y sin contar nada mientras tanto.",
            },
            new[]
            {
                "Hijo: Mamá, ¿has contado las filas del huerto otra vez?",
                "Madre: Tres veces. Pero esta vez sí que están bien.",
                "Hijo: Si quieres, las miramos juntos luego.",
                "Madre: Me haría ilusión. Gracias, hijo.",
                "Hijo: Y de paso te cuento una cosa del taller que me ha salido bien.",
                "Madre: Cuéntamela ahora, anda. Tengo tiempo.",
                "Hijo: He arreglado la regadera vieja. Ya no pierde agua.",
                "Madre: ¡Eso es genial! Qué manos tienes.",
                "Hijo: Las he heredado de alguien, supongo.",
            },
        };

        private static readonly string[][] ChatEvening =
        {
            new[]
            {
                "Madre: Ya refresca. ¿Has cenado algo, hijo?",
                "Hijo: Todavía no, estoy recogiendo el taller.",
                "Madre: Esta noche duerme, ¿eh? Que luego se te junta todo.",
                "Hijo: Lo intentaré. Si no puedo, te aviso.",
                "Madre: Eso es lo que quiero oír. Que me avises, sin sentirte mal por ello.",
                "Hijo: A veces me da apuro despertarte.",
                "Madre: Despertarme por ti nunca es molestia. Nunca.",
                "Hijo: Gracias, mamá. Lo tendré presente.",
            },
            new[]
            {
                "Hijo: Hoy ha sido un día largo, pero tranquilo.",
                "Madre: Me alegro. Descansa en cuanto puedas.",
                "Hijo: Tú también, mamá. No te quedes contando filas.",
                "Madre: Prometo no contar más de dos veces.",
                "Hijo: Dos veces es una mejora, no te voy a mentir.",
                "Madre: Aprendo de ti, hijo. Poco a poco.",
                "Hijo: Y yo de ti. Buenas noches, cuando llegue el momento.",
            },
        };

        private static readonly string[][] ChatNight =
        {
            new[]
            {
                "Madre: ¿Sigues despierto, hijo? Es tardísimo.",
                "Hijo: No me entra el sueño. No pasa nada, solo doy vueltas.",
                "Madre: Si quieres, hablamos un rato. Sin prisa.",
                "Hijo: Gracias, mamá. Eso ya ayuda.",
                "Madre: ¿Quieres que me quede un rato contigo, o prefieres estar solo?",
                "Hijo: Quédate un poco. Pero sin preguntarme mucho, ¿vale?",
                "Madre: Vale. Me quedo y no pregunto. Aquí estoy.",
                "Hijo: Así sí. Gracias.",
            },
            new[]
            {
                "Hijo: No hace falta que te desveles por mí.",
                "Madre: No me desvelo por ti. Estoy contigo, que es distinto.",
                "Hijo: Vale. Gracias.",
                "Madre: Si algo te preocupa, puedes decírmelo, o no. Como prefieras.",
                "Hijo: Es todo un poco ruidoso en la cabeza. Mañana seguro que se calma.",
                "Madre: Seguro que sí. Y si no, mañana lo pensamos juntos.",
                "Hijo: Eso me tranquiliza más de lo que crees.",
            },
        };

        private static readonly string[][] ChatHijoMadre =
        {
            new[]
            {
                "Hijo: Mamá, te he visto regar con el sol alto. ¿No es demasiada agua de golpe?",
                "Madre: Me gusta que las plantas no pasen sed, hijo.",
                "Hijo: Ya, pero con agua de más se pudren las raíces. Mejor poco y a buenas horas.",
                "Madre: Tienes razón. Tú siempre has entendido de riegos.",
                "Hijo: Si quieres, arreglo el riego en el taller y así cargas menos con la regadera.",
                "Madre: Eso me quitaría un peso de encima. Gracias, cariño.",
                "Hijo: Pero tú también siéntate un rato, ¿vale?",
            },
            new[]
            {
                "Hijo: Mamá, ¿has descansado lo suficiente? Te noto cansada.",
                "Madre: Estoy bien, hijo. Es que hoy hay mucho que hacer.",
                "Hijo: El huerto no se va a ir. Una pausa no le hace daño a nadie.",
                "Madre: Eso me lo dices tú, que te pasas las noches en el taller.",
                "Hijo: Touché. Hagamos un trato: yo duermo mejor y tú paras después de comer.",
                "Madre: Trato hecho. Pero sin hacer trampa.",
                "Hijo: Sin trampas. Te lo prometo.",
            },
            new[]
            {
                "Hijo: Oye, ¿has regado ya todo el huerto o te falta alguna parcela?",
                "Madre: Me falta la de las zanahorias. El agua se seca enseguida.",
                "Hijo: Normal, con este sol. Déjame ver si el riego del taller aguanta más.",
                "Madre: ¿Seguro? No quiero que te sobrecargues por mí.",
                "Hijo: Es algo que me gusta hacer. Me despeja la cabeza.",
                "Madre: Pues adelante. Y descansa luego, que también te toca.",
            },
        };

        private static string[][] ChatsForNow()
        {
            float hr = CurrentHour();
            if (hr >= 6f && hr < 12f) return ChatMorning;
            if (hr >= 12f && hr < 18f) return ChatAfternoon;
            if (hr >= 18f) return ChatEvening;
            return ChatNight; // de 0 a 6
        }

        private string[] m_Chat;
        private int m_ChatIndex = -1;
        private float m_ChatTimer;
        private int m_NextChat;
        private int m_NextChatHijo;
        private bool m_ChatByHijo;
        private bool m_CanChat;
        private float m_PrevTension;
        private float m_TensionDropUntil;
        private NeighborNpc m_Npc;
        private bool m_NpcAsHijo;
        private PlayerController m_ChatLocked;
        private NeighborNpc m_NpcNear;

        private bool m_ShowHelp = false;
        private int m_IntroPage = 0;
        private float m_PrevTimeScale = 1f;

        private static readonly string[] IntroPages =
        {
            "Seeds of Empathy",
            "Una finca aislada, un huerto y dos personas que se quieren, pero no siempre saben cómo cuidarse.\n\nEstás en el campo, lejos de todo. Aquí el día a día pesa más que la distancia.",
            "La madre, ya mayor, vive pendiente del huerto. Repasa las cosas una y otra vez hasta dejarlas en su sitio.\n\nSu hijo, de sesenta años, tiene épocas de mucha energía y épocas de caídas. Trabaja en el taller y en las obras de la casa.",
            "Entre los dos sacan la finca adelante. Pero algunas noches, el hijo se queda sin dormir y se pone a arreglar el riego a deshoras.\n\nTu tarea no es ganar: es estar a su lado a tiempo.",
        };

        private bool IntroActive => m_IntroPage >= 0 && m_IntroPage < IntroPages.Length;

        private void Awake()
        {
            m_PrevTimeScale = Time.timeScale;
            m_IntroPage = 0;
            Time.timeScale = 0f;
        }

        private void AdvanceIntro()
        {
            m_IntroPage++;
            if (!IntroActive) EndIntro();
        }

        private void EndIntro()
        {
            m_IntroPage = IntroPages.Length;
            Time.timeScale = m_PrevTimeScale <= 0f ? 1f : m_PrevTimeScale;
            m_ShowHelp = true;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;
            if (IntroActive)
            {
                if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame ||
                    (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) AdvanceIntro();
                else if (kb.escapeKey.wasPressedThisFrame) EndIntro();
                return;
            }
            DayGoals.Track();
            UpdateChat(kb);
            UpdateTime(kb);
            if (kb.hKey.wasPressedThisFrame) m_ShowHelp = !m_ShowHelp;
            if (kb.nKey.wasPressedThisFrame && CrisisManager.Instance != null) CrisisManager.Instance.SkipToNight();
            else if (m_ShowHelp && (kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) m_ShowHelp = false;
        }

        // --- Control del tiempo: velocidad (T) y avance hasta el siguiente momento del día (Y) ---
        private static readonly float[] Speeds = { 1f, 2f, 4f };
        private const float FastForwardScale = 10f;
        private int m_SpeedIdx;
        private float m_FastTarget = -1f; // hora (0-24) hasta la que se avanza; <0 si no hay avance en curso

        private static float CurrentHour() => GameManager.Instance != null ? GameManager.Instance.CurrentDayRatio * 24f : 0f;

        private bool FastForwarding => m_FastTarget >= 0f;

        private void UpdateTime(Keyboard kb)
        {
            var crisis = CrisisManager.Instance;
            bool crisisFlow = crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active);

            // Con una crisis en marcha o durante una charla, el tiempo vuelve a ritmo normal.
            if (crisisFlow || m_Chat != null)
            {
                m_SpeedIdx = 0;
                m_FastTarget = -1f;
            }
            else
            {
                if (kb.tKey.wasPressedThisFrame) { m_SpeedIdx = (m_SpeedIdx + 1) % Speeds.Length; m_FastTarget = -1f; }
                if (kb.yKey.wasPressedThisFrame) StartOrStopFastForward(crisis);
            }

            if (FastForwarding)
            {
                float rem = Mathf.Repeat(m_FastTarget - CurrentHour(), 24f);
                if (rem > 12f || rem < 0.02f) m_FastTarget = -1f; // llegado (o sobrepasado)
            }

            Time.timeScale = FastForwarding ? FastForwardScale : Speeds[m_SpeedIdx];
        }

        private void StartOrStopFastForward(CrisisManager crisis)
        {
            if (FastForwarding) { m_FastTarget = -1f; return; }

            float h = CurrentHour();
            float target = -1f;
            bool crisisPending = crisis != null && crisis.Definition != null && !crisis.HasOccurred && crisis.State == CrisisState.Idle;

            if (h >= 6f)
            {
                foreach (float m in new[] { 12f, 18f, 21f })
                    if (m > h + 0.05f) { target = m; break; }
                if (target < 0f) target = crisisPending ? crisis.Definition.WarningHour : 6f;
            }
            else
            {
                target = crisisPending && h < crisis.Definition.WarningHour ? crisis.Definition.WarningHour : 6f;
            }

            m_SpeedIdx = 0;
            m_FastTarget = target;
        }

        private static float LineSeconds(string line) => 2.5f + (line == null ? 0 : line.Length) * 0.035f;

        private void UpdateChat(Keyboard kb)
        {
            var chars = CharacterManager.Instance;
            var crisis = CrisisManager.Instance;
            var hijo = chars != null ? chars.Get(CharacterRole.Hijo) : null;
            var madre = chars != null ? chars.Get(CharacterRole.Madre) : null;
            bool crisisBusy = crisis != null && (crisis.State == CrisisState.Active);

            if (m_Chat != null)
            {
                if (crisisBusy) { EndNpcChat(); m_Chat = null; m_ChatIndex = -1; return; } // la crisis manda
                m_ChatTimer -= Time.deltaTime;
                if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame ||
                    (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) m_ChatTimer = 0f; // avanzar el diálogo
                if (m_ChatTimer <= 0f)
                {
                    m_ChatIndex++;
                    if (m_ChatIndex >= m_Chat.Length)
                    {
                        if (m_Npc != null) { DayGoals.MetNeighbor(m_Npc.DisplayName); if (m_NpcAsHijo) m_Npc.HijoScriptIndex++; else m_Npc.ScriptIndex++; }
                        else { DayGoals.Chats++; if (m_ChatByHijo) m_NextChatHijo++; else m_NextChat++; }
                        EndNpcChat();
                        m_Chat = null;
                        m_ChatIndex = -1;
                    }
                    else m_ChatTimer = LineSeconds(m_Chat[m_ChatIndex]);
                }
                m_CanChat = false;
                return;
            }

            m_CanChat = !crisisBusy && hijo != null && madre != null
                        && (chars.ActiveRole == CharacterRole.Madre ? !hijo.AutoControlled : !madre.AutoControlled)
                        && Vector2.Distance(madre.transform.position, hijo.transform.position) <= 2.5f;
            // vecino cercano (si no se puede charlar con el hijo)
            m_NpcNear = null;
            if (!m_CanChat && !crisisBusy && chars.Active != null)
            {
                float best = 2.8f;
                foreach (var n in NeighborNpc.All)
                {
                    float d = Vector2.Distance(chars.Active.transform.position, n.transform.position);
                    if (d <= best) { best = d; m_NpcNear = n; }
                }
            }
            if (m_CanChat && kb.fKey.wasPressedThisFrame)
            {
                m_ChatByHijo = chars.ActiveRole == CharacterRole.Hijo;
                var pool = m_ChatByHijo ? ChatHijoMadre : ChatsForNow();
                m_Chat = pool[(m_ChatByHijo ? m_NextChatHijo : m_NextChat) % pool.Length];
                m_ChatIndex = 0;
                m_ChatTimer = LineSeconds(m_Chat[0]);
                LockChatControl(chars);
            }
            else if (m_NpcNear != null && kb.fKey.wasPressedThisFrame)
            {
                m_NpcAsHijo = chars.ActiveRole == CharacterRole.Hijo;
                var sc = m_NpcNear.NextScript(m_NpcAsHijo);
                if (sc != null)
                {
                    LockChatControl(chars);
                    m_Npc = m_NpcNear;
                    m_Npc.Talking = true;
                    m_Chat = sc;
                    m_ChatIndex = 0;
                    m_ChatTimer = LineSeconds(m_Chat[0]);
                }
            }
        }

        private void LockChatControl(CharacterManager chars)
        {
            if (chars == null || chars.Active == null) return;
            m_ChatLocked = chars.Active;
            m_ChatLocked.ToggleControl(false); // quieto durante la charla (y el clic solo avanza el diálogo)
        }

        private void EndNpcChat()
        {
            if (m_ChatLocked != null) { m_ChatLocked.ToggleControl(true); m_ChatLocked = null; }
            if (m_Npc != null) m_Npc.Talking = false;
            m_Npc = null;
        }

        private void OnGUI()
        {
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float w = Screen.width / scale;
            float h = Screen.height / scale;

            if (m_Label == null) CreateStyles();

            if (IntroActive)
            {
                DrawIntro(w, h);
                return;
            }

            var chars = CharacterManager.Instance;
            if (chars == null || chars.Active == null) return;

            string hint = chars.SwitchLocked ? "" : "  (Tab: cambiar)";
            GUI.Label(new Rect(w / 2f - 130, 8, 320, 26), $"Personaje: {chars.ActiveRole}{hint}", m_Label);

            DrawClock(w);
            DrawGoals();
            DrawObjective(w, h);
            DrawChat(scale);
            DrawGuideArrow(scale);

            var crisis = CrisisManager.Instance;
            if (crisis != null)
            {
                if (crisis.State == CrisisState.Active)
                {
                    bool dropping = crisis.Tension < m_PrevTension - 0.0005f;
                    if (dropping) m_TensionDropUntil = Time.unscaledTime + 1.2f;
                    m_PrevTension = crisis.Tension;
                    bool pulse = Time.unscaledTime < m_TensionDropUntil;
                    Color barCol = pulse ? Color.Lerp(new Color(0.9f, 0.5f, 0.1f), new Color(0.35f, 0.85f, 0.5f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 12f))
                                         : new Color(0.9f, 0.5f, 0.1f);
                    DrawBar(new Rect(w / 2f - 130, 40, 200, 14), crisis.Tension, barCol);
                    GUI.Label(new Rect(w / 2f + 75, 35, 260, 24), pulse ? "▼ Tensión del hijo: baja" : "Tensión del hijo", m_Label);
                    GUI.Label(new Rect(w / 2f - 130, 56, 420, 22), "Sube con el tiempo; baja si lo acompañas.", m_GoalHint);

                    if (crisis.IsMediating)
                    {
                        DrawBar(new Rect(w / 2f - 100, h - 120, 200, 12), crisis.MediationProgress, new Color(0.3f, 0.75f, 0.45f));
                    }
                }

                DrawDialogueBubble(crisis, scale);

                if (!string.IsNullOrEmpty(crisis.Message) && Time.unscaledTime < crisis.MessageUntil)
                {
                    GUI.Box(new Rect(w / 2f - 300, h - 90, 600, 60), crisis.Message, m_Message);
                }

                if (!m_ShowHelp && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active))
                {
                    GUI.Box(new Rect(12, h - 44, 560, 30),
                        "Crisis: acércate al hijo y quédate a su lado   ·   H: ayuda", m_Hint);
                }
            }

            if (m_ShowHelp) DrawHelp(w, h);
        }

        private void DrawClock(float w)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            float hour = gm.CurrentDayRatio * 24f;
            string phase = hour < 6f ? "Madrugada" : hour < 12f ? "Mañana" : hour < 18f ? "Tarde" : hour < 21f ? "Atardecer" : "Noche";
            GUI.Box(new Rect(w - 190f, 10f, 178f, 30f), gm.CurrentTimeAsString() + "  ·  " + phase, m_Hint);
            if (FastForwarding)
                GUI.Box(new Rect(w - 290f, 44f, 278f, 26f), "Avanzando...  (Y: parar)", m_Hint);
            else if (m_SpeedIdx > 0)
                GUI.Box(new Rect(w - 290f, 44f, 278f, 26f), "Velocidad x" + Speeds[m_SpeedIdx].ToString("0") + "  (T: cambiar)", m_Hint);
        }

        /// <summary>Lista de tareas de la jornada, arriba a la izquierda; la primera sin hacer lleva su pista.</summary>
        private void DrawGoals()
        {
            var goals = DayGoals.Current();
            int next = -1;
            for (int i = 0; i < goals.Length; i++) if (!goals[i].Done) { next = i; break; }

            float x = 12f, y = 10f, pw = 400f;
            float rowH = 24f;
            float ph = 34f + goals.Length * rowH + (next >= 0 ? 58f : 8f);
            GUI.Box(new Rect(x, y, pw, ph), GUIContent.none, m_Message);
            GUI.Label(new Rect(x + 12f, y + 4f, pw - 24f, 26f), "Hoy", m_HelpTitleSmall);
            float cy = y + 32f;
            for (int i = 0; i < goals.Length; i++)
            {
                string mark = goals[i].Done ? "[x] " : "[  ] ";
                var st = goals[i].Done ? m_GoalDone : (i == next ? m_GoalNow : m_GoalText);
                GUI.Label(new Rect(x + 12f, cy, pw - 24f, rowH), mark + goals[i].Title, st);
                cy += rowH;
            }
            if (next >= 0)
                GUI.Label(new Rect(x + 12f, cy + 2f, pw - 24f, 54f), goals[next].Hint, m_GoalHint);
        }

        // ---- Tarea actual: banner central y pista que escala si el jugador se atasca ----
        private int m_ProgSig = int.MinValue;
        private float m_ProgTime;
        private int m_PrevDone = -1;
        private float m_ToastUntil;
        private const float NudgeAfter = 25f;   // el banner late
        private const float BigAfter = 50f;     // aviso grande con el paso exacto

        private void DrawObjective(float w, float h)
        {
            var chars = CharacterManager.Instance;
            var crisis = CrisisManager.Instance;
            bool crisisOn = crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active);
            bool busy = m_ShowHelp || m_Chat != null || crisisOn || chars == null || chars.Active == null || !chars.Active.CanControl;

            var goals = DayGoals.Current();
            int done = 0;
            for (int i = 0; i < goals.Length; i++) if (goals[i].Done) done++;
            int sig = DayGoals.ProgressSignature();
            if (m_ProgSig == int.MinValue || sig != m_ProgSig) m_ProgTime = Time.unscaledTime;
            m_ProgSig = sig;
            if (m_PrevDone >= 0 && done > m_PrevDone) m_ToastUntil = Time.unscaledTime + 2.5f;
            m_PrevDone = done;
            if (busy) { m_ProgTime = Time.unscaledTime; return; }

            int idx = -1;
            for (int i = 0; i < goals.Length; i++) if (!goals[i].Done && !goals[i].Waits) { idx = i; break; }
            if (idx < 0) for (int i = 0; i < goals.Length; i++) if (!goals[i].Done) { idx = i; break; }
            if (idx < 0) return;
            var g = goals[idx];

            float idle = Time.unscaledTime - m_ProgTime;
            bool nudge = !g.Waits && idle >= NudgeAfter;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f);

            float bx = Mathf.Max(w / 2f - 260f, 420f);
            float bw = Mathf.Min(520f, w - 200f - bx);
            var prev = GUI.color;
            if (nudge) GUI.color = new Color(1f, 1f, 1f, 0.65f + 0.35f * pulse);
            var r = new Rect(bx, 40f, bw, 66f);
            GUI.Box(r, GUIContent.none, m_Message);
            GUI.Label(new Rect(r.x + 10f, r.y + 4f, r.width - 20f, 26f), "Ahora: " + g.Title, m_BannerTitle);
            GUI.Label(new Rect(r.x + 10f, r.y + 30f, r.width - 20f, 34f), g.Hint, m_GoalHint);
            GUI.color = prev;

            if (Time.unscaledTime < m_ToastUntil)
                GUI.Box(new Rect(bx, 110f, 180f, 28f), "¡Hecho!", m_Hint);

            if (!g.Waits && idle >= BigAfter)
            {
                var br = new Rect(w / 2f - 380f, h * 0.30f, 760f, 120f);
                GUI.color = new Color(1f, 1f, 1f, 0.8f + 0.2f * pulse);
                GUI.Box(br, GUIContent.none, m_Message);
                GUI.Label(new Rect(br.x + 16f, br.y + 8f, br.width - 32f, 44f), g.Title, m_BigTitle);
                GUI.Label(new Rect(br.x + 16f, br.y + 54f, br.width - 32f, 62f), g.Hint, m_BigHint);
                GUI.color = prev;
            }
        }

        private void DrawIntro(float w, float h)
        {
            var prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.92f);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = prev;

            float pw = 760f;
            float x = (w - pw) / 2f;
            bool title = m_IntroPage == 0;
            if (title)
            {
                GUI.Label(new Rect(x, h / 2f - 60f, pw, 60f), IntroPages[0], m_IntroTitle);
                GUI.Label(new Rect(x, h / 2f + 10f, pw, 30f), "Un simulador de granja sobre convivencia y salud mental", m_IntroCenter);
            }
            else
            {
                GUI.Label(new Rect(x, h / 2f - 110f, pw, 260f), IntroPages[m_IntroPage], m_IntroBody);
            }
            string next = m_IntroPage >= IntroPages.Length - 1 ? "Enter o clic: empezar" : "Enter o clic: continuar";
            GUI.Label(new Rect(x, h - 70f, pw, 28f), next + "   ·   Esc: saltar", m_IntroCenter);
        }

        private Texture2D m_ArrowTex;

        private Color32[] m_ArrowPx;

        /// <summary>Pinta en la textura un triángulo que apunta en la dirección dada (grados en sentido horario desde arriba).</summary>
        private void FillArrow(float angleDeg)
        {
            const int n = 32;
            if (m_ArrowTex == null)
            {
                m_ArrowTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
                m_ArrowPx = new Color32[n * n];
            }
            float th = angleDeg * Mathf.Deg2Rad;
            float sn = Mathf.Sin(th), cs = Mathf.Cos(th);
            for (int y = 0; y < n; y++)
            {
                float v = (y - (n - 1) / 2f) / ((n - 1) / 2f);
                for (int x = 0; x < n; x++)
                {
                    float u = (x - (n - 1) / 2f) / ((n - 1) / 2f);
                    float along = u * sn + v * cs;
                    float perp = u * cs - v * sn;
                    float half = (0.9f - along) / 1.7f * 0.8f;
                    bool inside = along >= -0.8f && along <= 0.9f && Mathf.Abs(perp) <= half;
                    m_ArrowPx[y * n + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
                }
            }
            m_ArrowTex.SetPixels32(m_ArrowPx);
            m_ArrowTex.Apply();
        }

        private string m_ArrowDbg = "";
        private const bool ShowArrowDebug = false; // TEMPORAL: poner a false cuando la flecha funcione

        /// <summary>Flecha sobre el personaje activo que apunta a donde debería ir (huerto o hijo).</summary>
        private void DrawGuideArrow(float scale)
        {
            DrawGuideArrowInner(scale);
            if (ShowArrowDebug)
                GUI.Label(new Rect(12f, Screen.height / scale - 70f, 700f, 24f), "flecha: " + m_ArrowDbg, m_GoalHint);
        }

        private void DrawGuideArrowInner(float scale)
        {
            var chars = CharacterManager.Instance;
            var cam = Camera.main;
            if (cam == null) { m_ArrowDbg = "sin Camera.main"; return; }
            if (chars == null || chars.Active == null) { m_ArrowDbg = "sin personaje activo"; return; }
            if (chars.ActiveRole != CharacterRole.Madre) { m_ArrowDbg = "controlas al hijo"; return; }
            if (m_ShowHelp) { m_ArrowDbg = "panel de ayuda abierto"; return; }
            if (!chars.Active.CanControl) { m_ArrowDbg = "personaje sin control"; return; }

            var crisis = CrisisManager.Instance;
            var guide = DayGoals.Guide.None;
            if (crisis != null && (crisis.State == CrisisState.Warning || crisis.State == CrisisState.Active))
            {
                if (crisis.IsMediating) { m_ArrowDbg = "mediando"; return; }
                guide = DayGoals.Guide.Son;
            }
            else
            {
                foreach (var g in DayGoals.Current())
                    if (!g.Done) { guide = g.Guide; break; }
            }
            if (guide == DayGoals.Guide.None) { m_ArrowDbg = "la tarea actual no lleva flecha"; return; }

            Vector3 target;
            if (guide == DayGoals.Guide.Son)
            {
                var hijo = chars.Get(CharacterRole.Hijo);
                if (hijo == null) { m_ArrowDbg = "no hay hijo"; return; }
                target = hijo.transform.position;
            }
            else if (guide == DayGoals.Guide.Neighbor)
            {
                NeighborNpc nearest = null; float bd = float.MaxValue;
                foreach (var n in NeighborNpc.All)
                {
                    if (DayGoals.Met.Contains(n.DisplayName)) continue;
                    float d = Vector2.Distance(chars.Active.transform.position, n.transform.position);
                    if (d < bd) { bd = d; nearest = n; }
                }
                if (nearest == null) { m_ArrowDbg = "sin vecinos pendientes"; return; }
                target = nearest.transform.position;
            }
            else
            {
                if (crisis == null) { m_ArrowDbg = "sin CrisisManager"; return; }
                if (crisis.Site == null) { m_ArrowDbg = "sin CrisisSite (¿estás en la casa?)"; return; }
                target = crisis.Site.transform.position;
            }

            Vector3 me = chars.Active.transform.position;
            float dist = Vector2.Distance(me, target);
            if (dist < 3f) { m_ArrowDbg = "cerca del destino (" + dist.ToString("0.0") + ")"; return; }

            Vector3 a = cam.WorldToScreenPoint(me + Vector3.up * 2.4f);
            Vector3 b = cam.WorldToScreenPoint(target);
            if (a.z < 0f) { m_ArrowDbg = "cámara: z negativa"; return; }
            Vector2 dir = new Vector2(b.x - a.x, -(b.y - a.y)); // espacio GUI (y hacia abajo)
            if (dir.sqrMagnitude < 1f) { m_ArrowDbg = "dirección nula"; return; }
            dir.Normalize();
            m_ArrowDbg = "dibujando hacia " + guide + " a " + dist.ToString("0.0");

            float bounce = Mathf.Sin(Time.unscaledTime * 4f) * 4f;
            Vector2 c = new Vector2(a.x / scale, (Screen.height - a.y) / scale) + dir * (30f + bounce);
            float angle = Mathf.Atan2(dir.x, -dir.y) * Mathf.Rad2Deg;
            FillArrow(angle);

            var prevCol = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(c.x - 21f, c.y - 21f + 2f, 42f, 42f), m_ArrowTex);
            GUI.color = new Color(1f, 0.85f, 0.35f, 1f);
            GUI.DrawTexture(new Rect(c.x - 20f, c.y - 20f, 40f, 40f), m_ArrowTex);
            if (ShowArrowDebug)
            {
                GUI.color = Color.magenta; // marcador temporal: si se ve, la posición es correcta
                GUI.DrawTexture(new Rect(c.x - 3f, c.y - 3f, 6f, 6f), Texture2D.whiteTexture);
            }
            GUI.color = prevCol;
        }

        private void DrawSparkle(Vector3 pos, float scale)
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 sp = cam.WorldToScreenPoint(pos + Vector3.up * 2.4f);
            if (sp.z < 0f) return;
            float bounce = Mathf.Sin(Time.unscaledTime * 3f) * 4f;
            float a = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 4f);
            var prev = GUI.color;
            GUI.color = new Color(1f, 0.9f, 0.45f, a);
            GUI.Label(new Rect(sp.x / scale - 14f, (Screen.height - sp.y) / scale - 22f + bounce, 28f, 28f), "✦", m_Sparkle);
            GUI.color = prev;
        }

        private void DrawSparkles(float scale)
        {
            var chars = CharacterManager.Instance;
            if (chars == null || chars.Active == null || chars.ActiveRole != CharacterRole.Madre || m_Chat != null) return;
            Vector3 me = chars.Active.transform.position;
            var crisis = CrisisManager.Instance;
            if (crisis != null && crisis.State == CrisisState.Active) return;
            foreach (var n in NeighborNpc.All)
            {
                float d = Vector2.Distance(me, n.transform.position);
                if (d < 8f && d > 2.8f) DrawSparkle(n.transform.position, scale);
            }
            var hijo = chars.Get(CharacterRole.Hijo);
            if (hijo != null)
            {
                float d = Vector2.Distance(me, hijo.transform.position);
                if (d < 8f && d > 2.6f) DrawSparkle(hijo.transform.position, scale);
            }
        }

        private void DrawChat(float scale)
        {
            var cam = Camera.main;
            var hijo = CharacterManager.Instance.Get(CharacterRole.Hijo);
            if (cam == null || hijo == null) return;
            DrawSparkles(scale);

            if (m_Chat != null && m_ChatIndex >= 0 && m_ChatIndex < m_Chat.Length)
            {
                string line = m_Chat[m_ChatIndex];
                int colon = line.IndexOf(':');
                string text = colon >= 0 ? line.Substring(colon + 1).Trim() : line;
                if (m_Npc != null && !line.StartsWith("Madre:") && !line.StartsWith("Hijo:"))
                    DrawBubbleAt(m_Npc.transform.position, m_Npc.DisplayName, m_Npc.Tint, text, scale);
                else
                {
                    var who = line.StartsWith("Hijo:") ? CharacterRole.Hijo : CharacterRole.Madre;
                    DrawBubble(who, text, scale);
                }
                GUI.Box(new Rect(Screen.width / scale / 2f - 150f, Screen.height / scale - 44f, 300f, 28f), "Clic o Espacio: siguiente", m_Hint);
            }
            else if (m_CanChat)
            {
                var other = CharacterManager.Instance.ActiveRole == CharacterRole.Madre ? hijo : CharacterManager.Instance.Get(CharacterRole.Madre);
                if (other == null) return;
                Vector3 sp = cam.WorldToScreenPoint(other.transform.position + Vector3.up * 2.1f);
                if (sp.z < 0f) return;
                GUI.Box(new Rect(sp.x / scale - 70f, (Screen.height - sp.y) / scale - 28f, 140f, 26f), "F: charlar", m_Hint);
            }
            else if (m_NpcNear != null)
            {
                Vector3 sp = cam.WorldToScreenPoint(m_NpcNear.transform.position + Vector3.up * 2.1f);
                if (sp.z < 0f) return;
                GUI.Box(new Rect(sp.x / scale - 100f, (Screen.height - sp.y) / scale - 28f, 200f, 26f), "F: charlar con " + m_NpcNear.DisplayName, m_Hint);
            }
        }

        private void DrawDialogueBubble(CrisisManager crisis, float scale)
        {
            if (string.IsNullOrEmpty(crisis.DialogueText)) return;
            DrawBubble(crisis.DialogueSpeaker, crisis.DialogueText, scale);
        }

        private void DrawBubble(CharacterRole role, string text, float scale)
        {
            var speaker = CharacterManager.Instance.Get(role);
            if (speaker == null) return;
            DrawBubbleAt(speaker.transform.position, role == CharacterRole.Hijo ? "Hijo" : "Madre",
                role == CharacterRole.Hijo ? new Color(0.85f, 0.93f, 1f) : new Color(1f, 0.93f, 0.85f), text, scale);
        }

        private void DrawBubbleAt(Vector3 pos, string name, Color tint, string text, float scale)
        {
            var cam = Camera.main;
            if (cam == null) return;

            Vector3 sp = cam.WorldToScreenPoint(pos + Vector3.up * 2.1f);
            if (sp.z < 0f) return;

            float w = Screen.width / scale;
            float h = Screen.height / scale;
            float bw = 400f;
            float bh = m_Bubble.CalcHeight(new GUIContent(text), bw);
            float x = Mathf.Clamp(sp.x / scale - bw / 2f, 8f, w - bw - 8f);
            float y = Mathf.Clamp((Screen.height - sp.y) / scale - bh, 70f, h - bh - 8f);

            var prev = GUI.color;
            GUI.color = Color.Lerp(Color.white, tint, 0.6f);
            GUI.Box(new Rect(x, y, bw, bh), text, m_Bubble);
            GUI.color = prev;
            GUI.Label(new Rect(x + 4f, y + 2f, bw - 8f, 20f), name, m_BubbleName);
        }

        private void DrawHelp(float w, float h)
        {
            float pw = 640f, ph = 600f;
            var rect = new Rect((w - pw) / 2f, (h - ph) / 2f, pw, ph);
            GUI.Box(rect, GUIContent.none, m_Message);

            float x = rect.x + 28f;
            float y = rect.y + 18f;
            GUI.Label(new Rect(x, y, pw - 56f, 30f), "Cómo se juega", m_HelpTitle);
            y += 38f;
            GUI.Label(new Rect(x, y, pw - 56f, 52f),
                "Objetivo del día: cuida el huerto con la madre y acompaña al hijo si tiene una mala noche.", m_HelpText);
            y += 62f;

            string[,] rows =
            {
                { "WASD / flechas", "Moverse" },
                { "Q / E o rueda", "Cambiar de herramienta" },
                { "Espacio o clic", "Usar la herramienta" },
                { "Tab", "Cambiar entre madre e hijo" },
                { "F", "Charlar / riego (cerca); clic avanza diálogo" },
                { "T", "Velocidad del tiempo (x1, x2, x4)" },
                { "Y", "Avanzar hasta el siguiente momento del día" },
                { "N", "Saltar a la noche (pruebas)" },
                { "M", "Silenciar o activar la música" },
                { "Barra naranja", "Tensión del hijo durante una crisis" },
                { "H", "Abrir o cerrar esta ayuda" },
            };
            for (int i = 0; i < rows.GetLength(0); i++)
            {
                GUI.Label(new Rect(x, y, 190f, 26f), rows[i, 0], m_HelpKey);
                GUI.Label(new Rect(x + 200f, y, pw - 260f, 26f), rows[i, 1], m_HelpText);
                y += 28f;
            }

            y += 8f;
            GUI.Label(new Rect(x, y, pw - 56f, 52f),
                "En una crisis, acércate al hijo y quédate a su lado hasta que se calme.", m_HelpText);
            GUI.Label(new Rect(x, rect.yMax - 84f, pw - 56f, 50f),
                "Música (CC0): «Sunset Plains», de Yoiyami, y «Sirens in Darkness», de The Cynic Project (cynicmusic.com), vía OpenGameArt.org.", m_GoalHint);
            GUI.Label(new Rect(rect.x, rect.yMax - 30f, pw - 20f, 24f), "Pulsa H para empezar", m_Hint);
        }

        private void CreateStyles()
        {
            m_Label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            m_Sparkle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            m_Message = new GUIStyle(GUI.skin.box)
            {
                fontSize = 18,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
            m_HelpTitle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.94f, 0.82f, 0.54f) } };
            m_HelpText = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true, normal = { textColor = Color.white } };
            m_HelpKey = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.94f, 0.82f, 0.54f) } };
            var gold = new Color(0.94f, 0.82f, 0.54f);
            m_BubbleTex = new Texture2D(1, 1);
            m_BubbleTex.SetPixel(0, 0, Color.white);
            m_BubbleTex.Apply();
            m_Bubble = new GUIStyle(GUI.skin.box)
            {
                fontSize = 20,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(12, 12, 24, 12),
                normal = { background = m_BubbleTex, textColor = new Color(0.12f, 0.1f, 0.08f) }
            };
            m_BubbleName = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                padding = new RectOffset(6, 6, 0, 0),
                normal = { textColor = new Color(0.45f, 0.32f, 0.12f) }
            };
            m_IntroTitle = new GUIStyle(GUI.skin.label) { fontSize = 48, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = gold } };
            m_IntroBody = new GUIStyle(GUI.skin.label) { fontSize = 24, wordWrap = true, alignment = TextAnchor.UpperLeft, normal = { textColor = Color.white } };
            m_IntroCenter = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.8f, 0.76f, 0.68f) } };
            m_HelpTitleSmall = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = gold } };
            m_GoalText = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = new Color(0.8f, 0.8f, 0.8f) } };
            m_GoalNow = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            m_GoalDone = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = new Color(0.55f, 0.8f, 0.55f) } };
            m_GoalHint = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, fontStyle = FontStyle.Italic, normal = { textColor = gold } };
            m_BannerTitle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            m_BigTitle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = gold } };
            m_BigHint = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = true, alignment = TextAnchor.UpperCenter, normal = { textColor = Color.white } };
            m_Hint = new GUIStyle(GUI.skin.box)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.94f, 0.82f, 0.54f) }
            };
        }

        private static void DrawBar(Rect rect, float value, Color fill)
        {
            var prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = fill;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(value), rect.height), Texture2D.whiteTexture);
            GUI.color = prev;
        }
    }
}
