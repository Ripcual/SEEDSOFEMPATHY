#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace SeedsOfEmpathy
{
    /// <summary>Crea Resources/NpcSkins.asset con las pieles de las plantillas (se hace solo al abrir el proyecto).</summary>
    public static class NpcSkinsSetup
    {
        private const string Dir = "Assets/HappyHarvest/Art/Characters/SpriteLibrary/";
        private const string Out = "Assets/HappyHarvest/Resources/NpcSkins.asset";

        [InitializeOnLoadMethod]
        private static void Auto()
        {
            EditorApplication.delayCall += () => { if (AssetDatabase.LoadAssetAtPath<NpcSkins>(Out) == null) Build(); };
        }

        [MenuItem("Seeds/Preparar pieles de vecinos")]
        public static void Build()
        {
            var s = AssetDatabase.LoadAssetAtPath<NpcSkins>(Out);
            bool isNew = s == null;
            if (isNew) s = ScriptableObject.CreateInstance<NpcSkins>();
            s.Base = AssetDatabase.LoadAssetAtPath<SpriteLibraryAsset>(Dir + "SpriteLib_PSD_character_base.spriteLib");
            s.Boy = AssetDatabase.LoadAssetAtPath<SpriteLibraryAsset>(Dir + "SpriteLib_PSD_character_boy.spriteLib");
            s.Boy2 = AssetDatabase.LoadAssetAtPath<SpriteLibraryAsset>(Dir + "SpriteLib_PSD_character_boy2.spriteLib");
            s.Farmer = AssetDatabase.LoadAssetAtPath<SpriteLibraryAsset>(Dir + "SpriteLib_PSD_character_farming.spriteLib");
            if (isNew) AssetDatabase.CreateAsset(s, Out); else EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
            Debug.Log("NpcSkins.asset listo: Boy=" + (s.Boy != null) + " Boy2=" + (s.Boy2 != null) + " Farmer=" + (s.Farmer != null));
        }
    }
}
#endif
