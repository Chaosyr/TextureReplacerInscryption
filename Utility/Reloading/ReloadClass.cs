using BepInEx.Configuration;
using DeathcardGenerator.Helpers.Logging;
using System;
using System.Threading.Tasks;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards;
using TextureReplacer.Utility.Deathcards.LostEye;
using TextureReplacer.Utility.Deathcards.Presets;
using TextureReplacer.Utility.Deathcards.Saves;
using TimeElapsingConsolePlugin.Util;

namespace TextureReplacer.Utility.Reloading
{
	public class ReloadClass
	{
		public static void Initialize()
		{
			BasicConfiguration.enableDeathcardReplacement.SettingChanged += ReloadDeathcards;
			BasicConfiguration.deathcardSystem.SettingChanged += ReloadDeathcards;
		}

		public static void ReloadDeathcards (object sender, EventArgs args)
		{
			if (BasicConfiguration.enableDeathcardReplacement.Value)
			{
				Logger.Log("Reload", "Info", $"Spotted a change in configuration specifically {((ConfigEntryBase)sender).Definition.Key} for Deathcards, reloading base directories associated with Deathcards Please Hold...");
				Information info2 = Logging.StartWaitTime("Handling Local Files; Deathcards", "ms", "Texture Replacer");
				LoadNORight.Load();
				HandleTrees.LoadPeices();
				LoadPresets.load();
				LoadSaves.Load();
				Logging.StopWaitTime(info2);
			}
		}
	}
}