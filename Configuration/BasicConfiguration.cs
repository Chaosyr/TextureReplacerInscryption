using BepInEx.Configuration;

namespace TextureReplacer.Configuration
{
    public static class BasicConfiguration
    {
        public static ConfigFile Config;
        
        // Config Vars
        public static ConfigEntry<string> deathcardSystem;
        
        public static void Init()
        {
            // Base
            deathcardSystem = Config.Bind<string>("Deathcards", "Portrait System", "Base-Game", "Set the mode for Texture Replacer to use for handling portraits, note see your local file tree under Deathcards for what this can be set to.");
        }
    }
}