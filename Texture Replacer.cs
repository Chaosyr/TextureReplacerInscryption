using BepInEx;
using HarmonyLib;
using System.IO;
using System.Reflection;
using TextureReplacer.Configuration;
using TextureReplacer.PATCHES.Deathcards;
using TextureReplacer.Utility.Deathcards;
using TextureReplacer.Utility.Deathcards.Presets;

namespace TextureReplacer
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class TextureReplacer : BaseUnityPlugin
    {
        public const string PluginGuid = "creator.inscryption.TextureReplacerInscryption";
        public const string PluginName = "Texture Replacer";
        public const string PluginVersion = "1.0.0";
        public const string PluginPrefix = "Texture_Replacer";
        
        public static Harmony Harmony = new(PluginGuid);
        public static Assembly assembly = Assembly.GetExecutingAssembly();
        public static string DLLPath = Path.GetDirectoryName(assembly.Location);
        
        public void Awake()
        {
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", "Began loading for Texture Replacer.");
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", "Make sure the the Deathcard System config is set otherwise the mod will bork.");
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Currently loading version: {PluginVersion}");
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Creating the config...");
            BasicConfiguration.Config = Config;
            BasicConfiguration.Init();
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Runtime stuff...");
            HandleTrees.LoadPeices();
            LoadPresets.load();
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Patching...");
            Harmony.PatchAll(typeof(DeathCardPortraitPatches));
        }
    }
}