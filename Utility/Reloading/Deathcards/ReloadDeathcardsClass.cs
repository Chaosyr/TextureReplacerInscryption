using BepInEx.Configuration;
using DeathcardGenerator.Helpers.Logging;
using System;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards;
using TextureReplacer.Utility.Deathcards.LostEye;
using TextureReplacer.Utility.Deathcards.Presets;
using TextureReplacer.Utility.Deathcards.Saves;
using TimeElapsingConsolePlugin.Util;

namespace TextureReplacer.Utility.Reloading.Deathcards
{
	public class ReloadDeathcardsClass
	{
		/// <summary>
		/// A reloader for the deathcard system
		/// </summary>
		/// <param name="sender">The Config passed in for the update.</param>
		/// <param name="args">Required extra info about the update, it doesnt do anything.</param>
		/// <returns>Reloads the Deathcard system.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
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