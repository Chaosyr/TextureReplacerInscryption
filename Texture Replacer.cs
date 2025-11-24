using BepInEx;
using HarmonyLib;
using System.IO;
using System.Reflection;
using TextureReplacer.Configuration;
using TextureReplacer.PATCHES.Deathcards;
using TextureReplacer.Utility.Deathcards;
using TextureReplacer.Utility.Deathcards.LostEye;
using TextureReplacer.Utility.Deathcards.Presets;
using TextureReplacer.Utility.Deathcards.Saves;
using TextureReplacer.Utility.Pathing;
using TimeElapsingConsolePlugin.Util;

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
        public static string ConfigPath = GoUpAFolderUntilX.Approach("BepInEx", DLLPath) + "\\config\\TextureReplacer";

        public void Awake()
        {
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", "Began loading for Texture Replacer.");
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", "Make sure the the Deathcard System config is set otherwise the mod will bork.");
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Currently loading version: {PluginVersion}");
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Creating the config...");
            Information info1 = Logging.StartWaitTime("Creating Basic Configuration", "ms", "Texture Replacer");
            BasicConfiguration.Config = Config;
            BasicConfiguration.Init();
            Logging.StopWaitTime(info1);
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Runtime stuff...");
            if (BasicConfiguration.enableDeathcardReplacement.Value)
            {
                Information info2 = Logging.StartWaitTime("Handling Local Files; Deathcards", "ms", "Texture Replacer");
                LoadNORight.Load();
                HandleTrees.LoadPeices();
                LoadPresets.load();
                LoadSaves.Load();
                Logging.StopWaitTime(info2);
            }
            DeathcardGenerator.Helpers.Logging.Logger.Log("Texture Replacer", "Info", $"Patching...");
            Information info3 = Logging.StartWaitTime("Patching The Game", "ms", "Texture Replacer");
            Harmony.PatchAll(typeof(DeathCardPortraitPatches));
            Harmony.PatchAll(typeof(SaveFilePatches));
            Logging.StopWaitTime(info3);
        }
    }
}