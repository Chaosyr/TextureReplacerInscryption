using DeathcardGenerator.Helpers.Logging;
using DiskCardGame;
using HarmonyLib;
using System.IO;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards.Saves;

namespace TextureReplacer.PATCHES.Deathcards
{
	public class SaveFilePatches
	{
		/// <summary>
		/// Patches Set Phase to reset our Save Data for the Deathcards as well.
		/// </summary>
		/// <param name="phase">The phase being set.</param>
		/// <returns>A reset save file for deathcards.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		[HarmonyPostfix, HarmonyPatch(typeof(GameProgressConfig), nameof(GameProgressConfig.SetPhase))]
		public static void PostfixSetPhase(GameProgressConfig.GamePhase phase)
		{
			if (BasicConfiguration.enableDeathcardReplacement.Value)
			{
				if (phase != GameProgressConfig.GamePhase.Tutorial1 && phase != GameProgressConfig.GamePhase.PostTutorial && phase != GameProgressConfig.GamePhase.Ascension)
				{
					return;
				}
				string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
				string fullPath = Path.GetFullPath(basePath + "\\RESERVED-Saves.csv");
				if (!File.Exists(fullPath))
				{
					return;
				}
				Logger.Log("PostfixInitializeStarterDeckAndItems", "Info", "Wiping saved deathcard portraits");
				File.Delete(fullPath);
				StreamWriter fileNonExistant = new StreamWriter(fullPath, false);
				fileNonExistant.WriteLine("name,attack,health,abilities[],blood,bones,statIcon,specialAbilities[],lostEye,portrait,emission");
				fileNonExistant.Close();
				LoadSaves.Load();
			}
		}
	}
}