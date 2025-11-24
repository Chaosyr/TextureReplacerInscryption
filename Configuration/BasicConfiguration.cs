using BepInEx.Configuration;
using TextureReplacer.Utility.Reloading;

namespace TextureReplacer.Configuration
{
    public static class BasicConfiguration
    {
        public static ConfigFile Config;
        
        // Config Vars
        public static ConfigEntry<bool> enableDeathcardReplacement;
        public static ConfigEntry<string> deathcardSystem;
        
        public static void Init()
        {
            // Modulation 
            enableDeathcardReplacement = Config.Bind<bool>("Modules", "Deathcards Module", true, "Should the deathcards module be enabled. This should be changeable within the game.");
            // Deathcards
            deathcardSystem = Config.Bind<string>("Deathcards", "Portrait System", "Base-Game", "Set the mode for Texture Replacer to use for handling portraits. For options check Config/TextureReplacer/Deathcards and choose a folder name anything prefixed with RESERVED may not be used. This should be changeable within the game.");
            
            ReloadClass.Initialize();
        }
    }
}