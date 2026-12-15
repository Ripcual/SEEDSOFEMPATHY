using UnityEngine;

namespace SeedsOfEmpathy
{
    /// <summary>
    /// Objetivos de la jornada (día 1) y contadores de las acciones del jugador.
    /// Las herramientas de Happy Harvest (azada, semillas, regadera, cesta) suman a estos contadores
    /// y SeedsHud los muestra como lista de tareas: es la señal que le dice al jugador qué hacer después.
    /// </summary>
    public static class DayGoals
    {
        public static int Tilled;
        public static int Planted;
        public static int Watered;
        public static int Harvested;
        public static bool SwitchedToHijo;
        public static bool IrrigationBuilt;
        public static bool HouseChecked;

        public enum Guide { None, Field, Son, Neighbor }

        public struct Goal
        {
            public Guide Guide;
            public string Title;
            public string Hint;
            public bool Done;
            public bool Waits; // depende de la hora: no se escala la pista mientras no toque
        }

        private const int TillTarget = 4;
        private const int PlantTarget = 4;
        private const int WaterTarget = 5;
        private const int HarvestTarget = 4;
        private const int ChatTarget = 2;

        public static int Chats;
        public static readonly System.Collections.Generic.HashSet<string> Met = new();
        public const int NeighborTarget = 3;

        private static float Hour() => HappyHarvest.GameManager.Instance != null ? HappyHarvest.GameManager.Instance.CurrentDayRatio * 24f : 0f;

        /// <summary>Cambia cuando el jugador avanza en cualquier tarea; el HUD lo usa para detectar que se ha atascado.</summary>
        public static int ProgressSignature() =>
            System.HashCode.Combine(Tilled, Planted, Watered, Harvested, Chats, Met.Count, SwitchedToHijo,
                (IrrigationBuilt ? 1 : 0) + (HouseChecked ? 2 : 0));

        public static void MetNeighbor(string name) { if (!string.IsNullOrEmpty(name)) Met.Add(name); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Tilled = Planted = Watered = Harvested = Chats = 0;
            Met.Clear();
            SwitchedToHijo = false;
            IrrigationBuilt = false;
            HouseChecked = false;
        }

        /// <summary>Llamar cada frame desde el HUD para detectar el cambio de personaje.</summary>
        public static void Track()
        {
            var chars = CharacterManager.Instance;
            if (chars != null && chars.Active != null && chars.ActiveRole == CharacterRole.Hijo) SwitchedToHijo = true;
        }

        private static int NeighborNpcCount() => NeighborNpc.All.Count;

        public static Goal[] Current()
        {
            var crisis = CrisisManager.Instance;
            bool crisisDone = crisis != null && (crisis.State == CrisisState.Resolved || crisis.State == CrisisState.Escalated);

            var list = new System.Collections.Generic.List<Goal>
            {
                new Goal { Title = $"Labra {TillTarget} casillas de tierra ({Mathf.Min(Tilled, TillTarget)}/{TillTarget})",
                           Hint = "Elige la azada con Q / E y usa Espacio o clic sobre la tierra de cultivo.",
                           Guide = Guide.Field, Done = Tilled >= TillTarget },
                new Goal { Title = $"Planta {PlantTarget} semillas ({Mathf.Min(Planted, PlantTarget)}/{PlantTarget})",
                           Hint = "Elige la bolsa de semillas con Q / E y úsala sobre la tierra labrada.",
                           Guide = Guide.Field, Done = Planted >= PlantTarget },
                new Goal { Title = $"Riega las plantas ({Mathf.Min(Watered, WaterTarget)}/{WaterTarget})",
                           Hint = "Elige la regadera con Q / E. Sin agua, las plantas se secan.",
                           Guide = Guide.Field, Done = Watered >= WaterTarget },
                new Goal { Title = "Mira cómo está el hijo",
                           Hint = "Pulsa Tab para cambiar de personaje y vuelve a pulsarlo para regresar con la madre.",
                           Done = SwitchedToHijo },
            };

            // Con el huerto en marcha se abre la segunda parte de la jornada.
            if (Tilled >= TillTarget && Planted >= PlantTarget && Watered >= WaterTarget)
            {
                list.Add(new Goal { Title = $"Cosecha lo que madure ({Mathf.Min(Harvested, HarvestTarget)}/{HarvestTarget})",
                                    Hint = "Elige la cesta con Q / E y úsala sobre las plantas ya crecidas. Si se secan, riégalas otra vez.",
                                    Guide = Guide.Field, Done = Harvested >= HarvestTarget });
                list.Add(new Goal { Title = $"Charla con el hijo ({Mathf.Min(Chats, ChatTarget)}/{ChatTarget})",
                                    Hint = "Acércate al hijo (Tab te deja verlo) y pulsa F para hablar con él.",
                                    Guide = Guide.Son, Done = Chats >= ChatTarget });
            }

            if (NeighborNpcCount() > 0)
                list.Add(new Goal { Title = $"Saluda a los vecinos ({Mathf.Min(Met.Count, NeighborTarget)}/{NeighborTarget})",
                                    Hint = "Acércate a un vecino mientras pasea y pulsa F para charlar con él.",
                                    Guide = Guide.Neighbor, Done = Met.Count >= NeighborTarget });

            list.Add(new Goal { Title = "Al atardecer, deja la casa cerrada",
                                Hint = "Con la madre, acércate a la casa a partir de las 17:00 y pulsa F. Comprueba cada cosa una vez.",
                                Done = HouseChecked, Waits = Hour() < 17f });
            list.Add(new Goal { Title = "Con el hijo, construye el riego del jardín",
                                Hint = "Pulsa Tab, con el hijo, acércate a la zona de riego y pulsa F. El huerto aguantará más con agua.",
                                Done = IrrigationBuilt });
            list.Add(new Goal { Title = "Por la noche, acompaña al hijo si no duerme",
                                Hint = "Si ves luz en el taller de madrugada, acércate a él y quédate a su lado.",
                                Guide = Guide.Son, Done = crisisDone, Waits = true });
            return list.ToArray();
        }
    }
}
