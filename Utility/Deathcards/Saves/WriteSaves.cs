using BepInEx.Logging;
using DiskCardGame;
using System.IO;
using TextureReplacer.Configuration;
using Logger = DeathcardGenerator.Helpers.Logging.Logger;

namespace TextureReplacer.Utility.Deathcards.Saves
{
	public class WriteSaves
	{
		/// <summary>
		/// Writes the save for the deathcard, conditions and portraits association.
		/// </summary>
		/// <param name="mods">The cardmods.</param>
		/// <param name="Portrait">The base64 portrait.</param>
		/// <param name="PortraitEmission">The base64 portrait emission.</param>
		/// <returns>A saved name -> conditions -> portraits association.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void Write(CardModificationInfo mods, string Portrait, string PortraitEmission)
		{
			string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			string fullPath = Path.GetFullPath(basePath + "\\RESERVED-Saves.csv");
			Logger.Log("Write", "Info", $"Saving Deathcard Portrait as a Preset to {Path.GetFullPath(basePath + "\\RESERVED-Saves.csv")}");
			if (!File.Exists(fullPath))
			{
				Logger.Log("Write", "Info", "Creating save file since it is not present");
				StreamWriter fileNonExistant = new StreamWriter(fullPath, false);
				fileNonExistant.WriteLine("name,attack,health,abilities[],blood,bones,statIcon,specialAbilities[],lostEye,portrait,emission");
				fileNonExistant.Close();
			}
			Logger.Log("Write", "Info", "Opening Saves in append mode");
			StreamWriter file = new StreamWriter(fullPath, true);
			string lineToWrite = $"{mods.nameReplacement},{mods.attackAdjustment},{mods.healthAdjustment},";
			string tempLine = "[";
			int tempIterator = 0;
			foreach (Ability ability in mods.abilities)
			{
				if (tempIterator == 0)
				{
					tempLine += ability.ToString();
				}
				else
				{
					tempLine += ";" + ability.ToString();
				}
				tempIterator++;
			}
			tempLine += "]";
			lineToWrite += $"{tempLine},{mods.bloodCostAdjustment},{mods.bonesCostAdjustment},{mods.statIcon},";
			tempLine = "[";
			tempIterator = 0;
			foreach (SpecialTriggeredAbility ability in mods.specialAbilities)
			{
				if (tempIterator == 0)
				{
					tempLine += ability.ToString();
				}
				else
				{
					tempLine += ";" + ability.ToString();
				}
				tempIterator++;
			}
			tempLine += "]";
			lineToWrite += $"{tempLine},{mods.deathCardInfo.lostEye},\"{Portrait.Replace("data:image/png;base64,", "")}\",\"{PortraitEmission.Replace("data:image/png;base64,", "")}\"";
			Logger.Log("Write", "Info", "Writing the following line to save file.");
			Logger.Log("Write", "Info", $"{lineToWrite}");
			file.WriteLine(lineToWrite);
			file.Close();
		}
	}
}