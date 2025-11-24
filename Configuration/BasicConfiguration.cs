using BepInEx.Configuration;
using TextureReplacer.Utility.Reloading;
using TextureReplacer.Utility.Reloading.Deathcards;

namespace TextureReplacer.Configuration
{
    public static class BasicConfiguration
    {
        public static ConfigFile Config;
        
        /// <summary>
        /// Whether the death card replacement module is enabled.
        /// </summary>
        public static ConfigEntry<bool> enableDeathcardReplacement;
        /// <summary>
        /// The deathcard system to utilize.
        /// </summary>
        public static ConfigEntry<string> deathcardSystem;
        
        /// <summary>
        /// Initializes the config and starts the reload processes.
        /// </summary>
        /// <returns>A Generated Config File.</returns>
        /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
        public static void Init()
        {
            // Modulation 
            enableDeathcardReplacement = Config.Bind<bool>("Modules", "Deathcards Module", true, "Should the deathcards module be enabled. This should be changeable within the game.");
            // Deathcards
            deathcardSystem = Config.Bind<string>("Deathcards", "Portrait System", "Base-Game", "Set the mode for Texture Replacer to use for handling portraits. For options check Config/TextureReplacer/Deathcards and choose a folder name anything prefixed with RESERVED may not be used. This should be changeable within the game.");
            
            ReloadClass.Initialize<string>(ReloadDeathcardsClass.ReloadDeathcards, deathcardSystem);
            ReloadClass.Initialize<bool>(ReloadDeathcardsClass.ReloadDeathcards, enableDeathcardReplacement);
        }
    }
}