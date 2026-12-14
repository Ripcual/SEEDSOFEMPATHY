using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// Vecino NPC: pasea entre dos puntos, se detiene cuando el jugador se acerca y se deja charlar (F).
    /// El aspecto se copia del prefab del personaje de Happy Harvest, sin su control ni sus colisiones.
    /// Los textos son un borrador y deben contrastarse con fuentes clínicas y con el tutor antes de la entrega.
    /// </summary>
    public class NeighborNpc : MonoBehaviour
    {
        public static readonly List<NeighborNpc> All = new();

        public string DisplayName;
        public Color Tint = Color.white;
        public string[][] Scripts;
        public Vector3 PointA;
        public Vector3 PointB;
        public float Speed = 1.3f;
        public bool Talking;
        public bool Stationary;
        public int ScriptIndex;
        public int HijoScriptIndex;

        private static readonly int DirX = Animator.StringToHash("DirX");
        private static readonly int DirY = Animator.StringToHash("DirY");
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        private Animator m_Animator;
        private Vector3 m_Target;
        private float m_Pause;
        private Vector2 m_Look = Vector2.down;

        public string[] NextScript(bool asHijo = false)
        {
            if (asHijo)
            {
                var hs = NeighborSpawner.HijoScriptsFor(DisplayName);
                if (hs != null && hs.Length > 0) return hs[HijoScriptIndex % hs.Length];
            }
            if (Scripts == null || Scripts.Length == 0) return null;
            return Scripts[ScriptIndex % Scripts.Length];
        }

        private void OnEnable() { All.Add(this); }
        private void OnDisable() { All.Remove(this); }

        private void Awake()
        {
            m_Animator = GetComponentInChildren<Animator>(true);
            m_Target = PointB;
        }

        private void Update()
        {
            var player = CharacterManager.Instance != null ? CharacterManager.Instance.Active : null;
            bool near = player != null && Vector2.Distance(player.transform.position, transform.position) < 2.6f;

            if (Talking || near)
            {
                if (player != null) Face(player.transform.position);
                Animate(false);
                return;
            }

            if (Stationary) { Animate(false); return; }

            if (m_Pause > 0f)
            {
                m_Pause -= Time.deltaTime;
                Animate(false);
                return;
            }

            Vector3 to = m_Target - transform.position;
            to.z = 0f;
            if (to.magnitude < 0.1f)
            {
                SwapTarget(Random.Range(2f, 4f));
                Animate(false);
                return;
            }

            Vector3 dir = to.normalized;
            if (Mathf.Abs(dir.x) < 0.02f) dir.x = 0f;
            if (Mathf.Abs(dir.y) < 0.02f) dir.y = 0f;
            dir.Normalize();
            if (Blocked(transform.position + dir * 0.5f))
            {
                // Obstáculo en el camino: el extremo del paseo pasa a ser donde estoy, así no rebota una y otra vez.
                if (m_Target == PointB) PointB = transform.position; else PointA = transform.position;
                SwapTarget(2f);
                Animate(false);
                return;
            }

            transform.position += dir * Speed * Time.deltaTime;
            // Mirada suavizada para que la cabeza no cambie de lado de golpe.
            m_Look = Vector2.MoveTowards(m_Look, dir, 6f * Time.deltaTime);
            if (m_Look.sqrMagnitude < 0.01f) m_Look = dir;
            Animate(true);
        }

        private void SwapTarget(float pause)
        {
            m_Target = (m_Target == PointB) ? PointA : PointB;
            m_Pause = pause;
            // Si el recorrido se ha quedado demasiado corto, se queda quieto un buen rato.
            if (Vector2.Distance(PointA, PointB) < 0.6f) m_Pause = 8f;
        }

        private void Face(Vector3 pos)
        {
            Vector2 d = pos - transform.position;
            if (d.sqrMagnitude <= 0.01f) return;
            // Mirada en 4 direcciones con histéresis: solo cambia de eje si el otro gana por un margen claro.
            // Así, al acercarte de lado, la cabeza no oscila entre mirar al lado y mirar arriba o abajo.
            bool horiz = Mathf.Abs(m_Look.x) > Mathf.Abs(m_Look.y);
            float ax = Mathf.Abs(d.x), ay = Mathf.Abs(d.y);
            if (horiz) { if (ay > ax * 1.6f) horiz = false; }
            else { if (ax > ay * 1.6f) horiz = true; }
            m_Look = horiz ? new Vector2(Mathf.Sign(d.x), 0f) : new Vector2(0f, Mathf.Sign(d.y));
        }

        private void Animate(bool moving)
        {
            if (m_Animator == null) return;
            m_Animator.SetFloat(DirX, m_Look.x);
            m_Animator.SetFloat(DirY, m_Look.y);
            m_Animator.SetFloat(SpeedHash, moving ? 4f : 0f);
        }

        private static bool Blocked(Vector3 p)
        {
            foreach (var h in Physics2D.OverlapCircleAll(p, 0.25f))
                if (h != null && !h.isTrigger) return true;
            return false;
        }

        public static Vector3 FindFree(Vector3 desired)
        {
            Physics2D.SyncTransforms();
            for (float r = 0f; r <= 3f; r += 0.5f)
            {
                for (int i = 0; i < (r == 0f ? 1 : 8); i++)
                {
                    float a = i * Mathf.PI / 4f;
                    var p = desired + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                    if (!Blocked(p)) return p;
                }
            }
            return desired;
        }

        /// <summary>Crea un vecino copiando el aspecto del personaje (sin su lógica de jugador).</summary>
        public static NeighborNpc Create(Scene scene, string displayName, Color tint, Color hairTint, Color torsoTint, Color legTint, int skin, float size, bool whiteLegs, Vector3 a, Vector3 b, string[][] scripts)
        {
            var prefab = Resources.Load<GameObject>("Character");
            if (prefab == null) return null;

            // Bajo un padre inactivo no se ejecutan los Awake del prefab (no se registra como jugador).
            var holder = new GameObject("npc_holder");
            holder.SetActive(false);
            var inst = Object.Instantiate(prefab, holder.transform);

            foreach (var mb in inst.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                var ns = mb.GetType().Namespace;
                if (ns != null && (ns.StartsWith("HappyHarvest") || ns.StartsWith("SeedsOfEmpathy"))) Object.DestroyImmediate(mb);
            }
            foreach (var c in inst.GetComponentsInChildren<Collider2D>(true)) Object.DestroyImmediate(c);
            foreach (var rb in inst.GetComponentsInChildren<Rigidbody2D>(true)) Object.DestroyImmediate(rb);
            foreach (var t in inst.GetComponentsInChildren<Transform>(true))
                if (t != null && t.gameObject != inst && t.name == "UI Target") Object.Destroy(t.gameObject);

            // Piel propia (biblioteca de sprites distinta de la de la madre)
            var skins = Resources.Load<NpcSkins>("NpcSkins");
            SpriteLibraryAsset lib = null;
            if (skins != null) lib = skin == 0 ? skins.Boy : skin == 1 ? skins.Boy2 : skin == 2 ? skins.Farmer : skins.Base;
            if (lib != null)
                foreach (var sl in inst.GetComponentsInChildren<SpriteLibrary>(true)) sl.spriteLibraryAsset = lib;

            foreach (var sr in inst.GetComponentsInChildren<SpriteRenderer>(true))
            {
                string n = sr.name.ToLower();
                if (n.Contains("shadow")) continue;
                sr.color = n.Contains("hair") ? hairTint : n.Contains("torso") ? torsoTint : n.Contains("leg") ? legTint : tint;
            }
            inst.transform.localScale = Vector3.one * size;

            // Pantalón claro: las piernas usan la biblioteca "base" (pantalón blanco-lila) en vez del pantalón azul.
            if (whiteLegs && skins != null && skins.Base != null)
            {
                foreach (var sr in inst.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (!sr.name.ToLower().StartsWith("leg")) continue;
                    var l = sr.gameObject.GetComponent<SpriteLibrary>();
                    if (l == null) l = sr.gameObject.AddComponent<SpriteLibrary>();
                    l.spriteLibraryAsset = skins.Base;
                    sr.color = Color.white;
                }
            }

            var anim = inst.GetComponentInChildren<Animator>(true);
            if (anim != null) anim.gameObject.AddComponent<NpcAnimEvents>();

            inst.name = "Vecino_" + displayName;
            inst.transform.SetParent(null);
            Object.Destroy(holder);

            var npc = inst.AddComponent<NeighborNpc>();
            npc.DisplayName = displayName;
            npc.Tint = tint;
            npc.PointA = a;
            npc.PointB = b;
            npc.Scripts = scripts;
            inst.transform.position = a;

            if (scene.IsValid() && scene.isLoaded) SceneManager.MoveGameObjectToScene(inst, scene);
            inst.SetActive(true);
            return npc;
        }
    }

    /// <summary>Receptor vacío de los eventos de animación del prefab (pasos, partículas) que usan los vecinos.</summary>
    public class NpcAnimEvents : MonoBehaviour
    {
        public void PlayStepSound() { }
        public void Emit() { }
    }

    /// <summary>Crea los vecinos al cargar Farm_Outdoor.</summary>
    public static class NeighborSpawner
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var go = new GameObject("NeighborSpawner");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<Runner>();
        }

        private class Runner : MonoBehaviour
        {
            private void OnEnable() { SceneManager.sceneLoaded += OnLoaded; }
            private void OnDisable() { SceneManager.sceneLoaded -= OnLoaded; }
            private void Start() { StartCoroutine(Spawn(SceneManager.GetActiveScene())); }
            private void OnLoaded(Scene s, LoadSceneMode m) { StartCoroutine(Spawn(s)); }

            private IEnumerator Spawn(Scene s)
            {
                yield return null;
                yield return null;
                if (s.name != "Farm_Outdoor" || !s.isLoaded) yield break;
                if (NeighborNpc.All.Count > 0) yield break;

                var spawn = FindFirstObjectByType<HappyHarvest.SpawnPoint>();
                var houseGo = GameObject.Find("HouseSpawn");
                var site = FindFirstObjectByType<CrisisSite>();
                var warehouse = GameObject.Find("Warehouse");

                // Puntos de paseo aproximados respecto a lugares conocidos del mapa. Ajustar al gusto.
                var market = GameObject.Find("Prefab_Market");
                if (market != null)
                {
                    // Juan se queda quieto junto al puesto de venta.
                    var p = NeighborNpc.FindFree(market.transform.position + new Vector3(-2.5f, -1.5f, 0f));
                    var juan = NeighborNpc.Create(s, "Juan", new Color(0.93f, 0.88f, 0.88f), new Color(0.72f, 0.72f, 0.76f), Color.white, Color.white, 0, 0.9f, true, p, p, JuanScripts);
                    if (juan != null) juan.Stationary = true;
                }
                else if (spawn != null || houseGo != null)
                {
                    var o = houseGo != null ? houseGo.transform.position : spawn.transform.position;
                    Make(s, "Juan", new Color(0.93f, 0.88f, 0.88f), new Color(0.72f, 0.72f, 0.76f), Color.white, Color.white, 0, 0.9f, true, o + new Vector3(-3f, -2.5f, 0f), o + new Vector3(-7f, -2.5f, 0f), JuanScripts);
                }
                if (site != null)
                {
                    var o = site.transform.position;
                    Make(s, "Marc", Color.white, new Color(1f, 0.9f, 0.6f), new Color(0.55f, 1f, 0.6f), new Color(0.9f, 0.75f, 0.55f), 0, 0.97f, false, o + new Vector3(-4f, 2.5f, 0f), o + new Vector3(-4f, -2f, 0f), MarcScripts);
                }
                if (warehouse != null)
                {
                    var o = warehouse.transform.position;
                    Make(s, "Francesco", new Color(1f, 0.95f, 0.88f), Color.white, Color.white, Color.white, 1, 1.05f, false, o + new Vector3(3f, -3f, 0f), o + new Vector3(7f, -3f, 0f), FrancescoScripts);
                }
            }

            /// <summary>true: los vecinos se quedan quietos en su punto; false: pasean entre dos puntos.</summary>
            private const bool AllStationary = true;

            private static void Make(Scene s, string name, Color tint, Color hair, Color torso, Color legs, int skin, float size, bool whiteLegs, Vector3 a, Vector3 b, string[][] scripts)
            {
                var npc = NeighborNpc.Create(s, name, tint, hair, torso, legs, skin, size, whiteLegs, NeighborNpc.FindFree(a), NeighborNpc.FindFree(b), scripts);
                if (npc != null && AllStationary) npc.Stationary = true;
            }
        }

        /// <summary>Charlas del hijo con cada vecino (parecidas a las de la madre, pero con su voz).</summary>
        public static string[][] HijoScriptsFor(string name)
        {
            switch (name)
            {
                case "Juan": return HijoJuan;
                case "Marc": return HijoMarc;
                case "Francesco": return HijoFrancesco;
                default: return null;
            }
        }

        private static readonly string[][] HijoJuan =
        {
            new[]
            {
                "Juan: ¡Buenas! ¿Tú eres el hijo de la finca de arriba?",
                "Hijo: Sí, Juan. Vivo con mi madre y me paso el día en el taller.",
                "Juan: Ah, el taller. Yo también tenía uno, con las herramientas bien colgadas.",
                "Hijo: Eso se nota en cómo las cuidabas. Todo en su sitio.",
                "Juan: Así no se me iba la cabeza. Cada cosa en su lugar, y yo tranquilo.",
                "Hijo: Es un buen truco. Yo también lo uso cuando tengo un mal día.",
                "Juan: ¿Sí? Entonces somos de la misma cuerda, muchacho.",
                "Hijo: Puede ser, Juan. Cuídate mucho.",
            },
            new[]
            {
                "Juan: Mira, el hijo de la finca. Tú siempre andas con algo entre manos.",
                "Hijo: Intento no parar quieto, Juan. Aunque a veces toca parar de verdad.",
                "Juan: Parar también es de sabios. Yo me paso las tardes mirando el camino.",
                "Hijo: Mirar el camino no está mal. Da tiempo para pensar.",
                "Juan: Y para esperar a que vuelva alguien. No sé quién, pero ya vendrá.",
                "Hijo: Si quieres, un día me siento contigo un rato.",
                "Juan: Eso me gustaría. Qué buen muchacho eres.",
            },
        };

        private static readonly string[][] HijoMarc =
        {
            new[]
            {
                "Marc: ¡Hola! Tú eres el hijo, el del taller. Dicen que arreglas de todo.",
                "Hijo: De todo no, pero lo intento. ¿Qué tal tu día?",
                "Marc: Bien. He ayudado a cargar cajas. Pesaban, pero yo puedo.",
                "Hijo: Seguro que sí. Eso sí, hay que saber cuándo descansar.",
                "Marc: Ya… a veces me paso. Luego me canso mucho y me enfado conmigo.",
                "Hijo: Me suena. Lo que a mí me ayuda es parar un poco antes de llegar a ese punto.",
                "Marc: Parar antes. Lo apunto. Gracias, ¿eh?",
            },
            new[]
            {
                "Marc: Oye, ¿tú sabes arreglar bicicletas? La mía hace un ruido raro.",
                "Hijo: Puedo echarle un vistazo. Tráela al taller cuando quieras.",
                "Marc: ¿Y no te importa que te pregunte cosas? Algunos se enfadan.",
                "Hijo: Para nada. Preguntar está bien, aquí nadie tiene prisa.",
                "Marc: Qué bien. Contigo me explico mejor.",
            },
        };

        private static readonly string[][] HijoFrancesco =
        {
            new[]
            {
                "Francesco: Mira quién anda por aquí, el hijo de la finca. ¿Cómo andas de ánimo?",
                "Hijo: Hoy bastante bien, la verdad. Con la cabeza despejada.",
                "Francesco: Aprovéchalo, pero sin pasarte. Los días buenos también cansan.",
                "Hijo: Lo sé. Mi madre me lo recuerda siempre, aunque no lo diga en voz alta.",
                "Francesco: Las madres son así. Cuidan sin hacer ruido.",
                "Hijo: Ya ves. A veces la oigo en el huerto desde el taller y me quedo más tranquilo.",
                "Francesco: Eso vale más que muchos remedios. Cuídala tú también.",
            },
            new[]
            {
                "Francesco: Las noches largas, ¿eh? Yo me quedo mirando las estrellas. ¿Y tú?",
                "Hijo: Yo me pongo a arreglar cosas. A veces demasiado tarde.",
                "Francesco: Pasa. Lo importante es que alguien sepa dónde estás.",
                "Hijo: Mi madre suele saberlo. Aparece con un vaso de leche y no dice nada.",
                "Francesco: Eso es cuidar. Guárdalo bien.",
                "Hijo: Lo guardo. Gracias, Francesco.",
            },
        };

        private static readonly string[][] JuanScripts =
        {
            new[]
            {
                "Juan: ¡Buenas! ¿Tú eres la vecina de la finca de arriba, verdad?",
                "Madre: Sí, Juan. Soy yo, la de siempre.",
                "Juan: Claro, claro. Qué buena tarde para el huerto.",
                "Madre: Muy buena. ¿Has comido ya?",
                "Juan: Creo que sí… o a lo mejor era ayer. Ya me acordaré.",
                "Madre: Si quieres, luego te acerco unas zanahorias.",
                "Juan: Qué amable eres. Siempre has sido muy amable.",
                "Madre: Hacemos lo que podemos entre vecinos.",
                "Juan: Eso decía mi mujer. Ella sí que sabía de huertos. Yo solo ayudaba a cargar.",
                "Madre: Seguro que ayudabas mucho más de lo que dices.",
                "Juan: Puede ser, puede ser. Bueno, tú sigue con lo tuyo, que tienes buena mano.",
            },
            new[]
            {
                "Juan: ¡Buenas! ¿Tú eres la vecina de la finca de arriba?",
                "Madre: Sí, Juan. Hablamos hace un rato, ¿te acuerdas?",
                "Juan: Ay, perdona, hija. A veces se me van las cosas. Pero tu cara me suena bien.",
                "Madre: No pasa nada. Aquí estamos para lo que haga falta.",
                "Juan: Eso se agradece mucho. Antes me sabía todos los nombres del pueblo, ¿sabes?",
                "Madre: Y yo me sé tu nombre, Juan. Con eso nos basta a los dos.",
                "Juan: Pues tienes razón. Ya ves, me acuerdo de lo importante. Del resto, ya veremos.",
                "Madre: Si necesitas algo, solo tienes que pasar por casa.",
                "Juan: Lo sé, hija. Bueno, sigo con mi paseo. ¿Tú eres la vecina de la finca de arriba, verdad?",
                "Madre: Sí, Juan. Esa soy yo.",
            },
            new[]
            {
                "Juan: Mira qué día más tranquilo. Se oye hasta el viento.",
                "Madre: Se está muy bien. ¿Duermes bien por las noches, Juan?",
                "Juan: Depende. Algunas noches me levanto y no sé muy bien qué hora es.",
                "Madre: Eso le pasa a más gente de la que crees.",
                "Juan: ¿Sí? Pues me quedo más tranquilo. Pensaba que era cosa mía.",
                "Madre: Si algún día te hace falta compañía, avísanos.",
                "Juan: Qué suerte tener vecinos así. Qué suerte.",
            },
        };

        private static readonly string[][] MarcScripts =
        {
            new[]
            {
                "Marc: ¡Hola! Yo puedo cargar cosas pesadas. Soy fuerte.",
                "Madre: Qué bien, Marc. Seguro que hoy hay algo con lo que ayudarnos.",
                "Marc: Me dijeron que lo haga despacio y que pregunte si no entiendo. Eso hago.",
                "Madre: Haces muy bien. Preguntar nunca está de más.",
                "Marc: A veces la gente habla muy rápido y me pierdo. Pero si me lo repiten, lo entiendo.",
                "Madre: Pues yo te lo repito las veces que haga falta, sin ningún problema.",
                "Marc: ¿De verdad? Gracias. Eso me gusta mucho.",
                "Marc: ¿Puedo ayudarte con el huerto? Me gusta ver cómo crecen las cosas.",
                "Madre: Hoy vamos bien, pero la próxima vez cuento contigo.",
            },
            new[]
            {
                "Marc: Si necesitas algo, solo dímelo. No me importa esperar.",
                "Madre: Gracias, Marc. Lo tendré en cuenta.",
                "Marc: Me gusta ayudar. Cuando ayudo, me siento útil.",
                "Madre: Y lo eres. A tu manera, y a tu ritmo.",
                "Marc: Hoy he llevado sacos de pienso hasta el establo. Pesaban mucho, pero llegué.",
                "Madre: Eso no lo hace cualquiera. Me dejas admirada.",
                "Marc: Hehe. Gracias. A veces creo que me explican las cosas como si fuera pequeño. Tú no.",
                "Madre: Eres un hombre hecho y derecho. Solo hay que hablar claro y con calma.",
                "Marc: Eso. Con calma. Me gusta cómo hablas.",
            },
            new[]
            {
                "Marc: Oye, ¿tú sabes cuánto falta para que crezcan las zanahorias?",
                "Madre: Un poco, si las regamos bien. Las plantas necesitan su tiempo.",
                "Marc: A mí también me va mejor sin prisa. En el mercado me ponen nervioso con las cuentas.",
                "Madre: Pues pregunta lo que necesites. Mejor despacio y bien que rápido y mal.",
                "Marc: Eso mismo me dice mi madre. Tienes razón.",
            },
        };

        private static readonly string[][] FrancescoScripts =
        {
            new[]
            {
                "Francesco: Buenas vibraciones por aquí, vecina. Hoy el aire huele a tierra mojada.",
                "Madre: Hola, Francesco. ¿Sigues en la casa abandonada de la loma?",
                "Francesco: Ahí sigo. Está medio caída, pero tiene buena luz por las mañanas.",
                "Madre: ¿No te resulta duro vivir ahí con el frío que llega?",
                "Francesco: Algo, sí. Pero allí nadie me dice cómo tengo que vivir. Eso pesa más que el frío.",
                "Madre: Si te hace falta algo, aquí tienes vecinos.",
                "Francesco: Lo sé. Mucha gente pasa de largo. Tú no. Eso se agradece.",
                "Madre: Pasar de largo no cuesta nada, pero tampoco aporta.",
                "Francesco: Qué frase más buena. La apunto, que luego se me olvida.",
            },
            new[]
            {
                "Francesco: A veces me quedo mirando las estrellas hasta tarde. ¿Tú duermes bien?",
                "Madre: Regular. Tengo la cabeza en el huerto y en mi hijo.",
                "Francesco: Cuídalo, y cuídate tú también. Las noches largas pesan más a solas.",
                "Madre: ¿Tú te sientes solo, Francesco?",
                "Francesco: A ratos. Pero también tengo mis cosas: mi música, mi tierra, mis ideas.",
                "Madre: Tus ideas siempre dan que hablar en el pueblo.",
                "Francesco: Ya lo sé. Unos me llaman raro, otros soñador. Yo me quedo con soñador.",
                "Madre: Pues soñador. Y siempre bienvenido.",
                "Francesco: Gracias, vecina. Me llevo eso puesto.",
            },
            new[]
            {
                "Francesco: ¿Sabes qué es lo bueno de la tierra? Que no pregunta de dónde vienes.",
                "Madre: Solo pide que la cuides.",
                "Francesco: Exacto. Como las personas, en el fondo. Cuidar y ya está.",
                "Madre: Hoy me he acordado de que tu abuela tenía un huerto parecido.",
                "Francesco: Mi abuela era la mejor. Me enseñó a escuchar la tierra. Con eso me conformo.",
                "Madre: Pues sigue escuchando. Se te nota.",
            },
        };
    }
}
