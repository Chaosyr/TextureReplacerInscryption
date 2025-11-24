using DeathcardGenerator.Helpers.Logging;
using DiskCardGame;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.CSVs;
using TextureReplacer.Utility.Deathcards.Presets.Objects;
using TextureReplacer.Utility.Deathcards.Saves.Objects;
using TimeElapsingConsolePlugin.Util;

namespace TextureReplacer.Utility.Deathcards.Saves
{
	public class LoadSaves
	{
		public static Dictionary<string, Conditions> conditionals = new Dictionary<string, Conditions>();
		public static Dictionary<string, SavedImage> saveimagals = new Dictionary<string, SavedImage>();
		public static List<string> savedNames = new List<string>();

		/// <summary>
		/// Loads the saved names, images and conditions
		/// </summary>
		/// <returns>A Dictionary of Name -> Condtions, Name -> SavedImage and a List of Names all Constructed to this class.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void Load()
		{
			Information information = Logging.StartWaitTime("List Clearence", "ms", "Texture Replacer");
			conditionals.Clear();
			saveimagals.Clear();
			savedNames.Clear();
			Logging.StopWaitTime(information);
			string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			string fullPath = Path.GetFullPath(basePath + "\\RESERVED-Saves.csv");
			Logger.Log("Load", "Info", $"Loading Saved Associations from {fullPath}");
			if (File.Exists(fullPath))
			{
				var csv = ParseCSVClass.ParseCSV<Saves_CSV>(fullPath);
				foreach (var line in csv)
				{
					if (line.name == "name")
					{
						Logger.Log("Load", "Info", $"Skipping, this is for those that read the file.");
						continue;
					}
					string name = line.name;
					Logger.Log("Load", "Info", $"Name set to {name}");
					int attack = int.Parse(line.attack);
					Logger.Log("Load", "Info", $"{name}); Attack set to {attack}");
					int health = int.Parse(line.health);
					Logger.Log("Load", "Info", $"{name}); Health set to {health}");
					List<Ability> abilitiesList = new List<Ability>();
					if (line.abilities != "[]")
					{
						string[] abilities = line.abilities.Replace("[", "").Replace("]", "").Split(';');
						foreach (string ability in abilities)
						{
							Ability.TryParse(ability, out Ability ability2);
							Logger.Log("Load", "Info", $"{name}); Adding ability {ability2.ToString()} to the Ability list.");
							abilitiesList.Add(ability2);
						}
					}
					int blood = int.Parse(line.blood);
					Logger.Log("Load", "Info", $"{name}); Blood Cost set to {blood}");
					int bones = int.Parse(line.bone);
					Logger.Log("Load", "Info", $"{name}); Bone Cost set to {bones}");
					SpecialStatIcon icon = SpecialStatIcon.None;
					if (line.statIcon != "None")
					{
						SpecialStatIcon.TryParse(line.statIcon, out SpecialStatIcon icon2);
						Logger.Log("Load", "Info", $"{name}); Stat Icon set to {icon2.ToString()}");
						icon = icon2;
					}
					List<SpecialTriggeredAbility> spabilitiesList = new List<SpecialTriggeredAbility>();
					if (line.specialAbilities != "[]")
					{
						string[] spabilities = line.specialAbilities.Replace("[", "").Replace("]", "").Split(';');
						foreach (string spability in spabilities)
						{
							SpecialTriggeredAbility.TryParse(spability, out SpecialTriggeredAbility spability2);
							Logger.Log("Load", "Info", $"{name}); Special Ability {spability2.ToString()} added to Special Ability list");
							spabilitiesList.Add(spability2);
						}
					}
					bool LostEye = bool.Parse(line.lostEye);
					Logger.Log("Load", "Info", $"{name}); Lost Eye set to {LostEye.ToString()}");
					Conditions conditions = new Conditions(attack, health, abilitiesList, blood, bones, icon, spabilitiesList, LostEye);
					string portrait = line.portraitbase64;
					Logger.Log("Load", "Info", $"{name}); Portrait set to {portrait}");
					string emission = line.emissionbase64;
					Logger.Log("Load", "Info", $"{name}); Portrait set to {emission}");
					SavedImage savedImage = new SavedImage(portrait, emission);
					Logger.Log("Load", "Info", $"Adding afforementioned conditions, and images to the Lists");
					conditionals.Add(name, conditions);
					saveimagals.Add(name, savedImage);
					savedNames.Add(name);
				}
			}
		}

		public static void LoadLast()
		{
			string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			string fullPath = Path.GetFullPath(basePath + "\\RESERVED-Saves.csv");
			Logger.Log("Write", "Info", $"Loading Last Saved Association from {fullPath}");
			var csv = ParseCSVClass.ParseCSV<Saves_CSV>(fullPath);
			var line = csv.Last();
			string name = line.name;
			Logger.Log("Load", "Info", $"Name set to {name}");
			int attack = int.Parse(line.attack);
			Logger.Log("Load", "Info", $"{name}); Attack set to {attack}");
			int health = int.Parse(line.health);
			Logger.Log("Load", "Info", $"{name}); Health set to {health}");
			List<Ability> abilitiesList = new List<Ability>();
			if (line.abilities != "[]")
			{
				string[] abilities = line.abilities.Replace("[", "").Replace("]", "").Split(';');
				foreach (string ability in abilities)
				{
					Ability.TryParse(ability, out Ability ability2);
					Logger.Log("Load", "Info", $"{name}); Adding ability {ability2.ToString()} to the Ability list.");
					abilitiesList.Add(ability2);
				}
			}
			int blood = int.Parse(line.blood);
			Logger.Log("Load", "Info", $"{name}); Blood Cost set to {blood}");
			int bones = int.Parse(line.bone);
			Logger.Log("Load", "Info", $"{name}); Bone Cost set to {bones}");
			SpecialStatIcon icon = SpecialStatIcon.None;
			if (line.statIcon != "None")
			{
				SpecialStatIcon.TryParse(line.statIcon, out SpecialStatIcon icon2);
				Logger.Log("Load", "Info", $"{name}); Stat Icon set to {icon2.ToString()}");
				icon = icon2;
			}
			List<SpecialTriggeredAbility> spabilitiesList = new List<SpecialTriggeredAbility>();
			if (line.specialAbilities != "[]")
			{
				string[] spabilities = line.specialAbilities.Replace("[", "").Replace("]", "").Split(';');
				foreach (string spability in spabilities)
				{
					SpecialTriggeredAbility.TryParse(spability, out SpecialTriggeredAbility spability2);
					Logger.Log("Load", "Info", $"{name}); Special Ability {spability2.ToString()} added to Special Ability list");
					spabilitiesList.Add(spability2);
				}
			}
			bool LostEye = bool.Parse(line.lostEye);
			Logger.Log("Load", "Info", $"{name}); Lost Eye set to {LostEye.ToString()}");
			Conditions conditions = new Conditions(attack, health, abilitiesList, blood, bones, icon, spabilitiesList, LostEye);
			string portrait = line.portraitbase64;
			Logger.Log("Load", "Info", $"{name}); Portrait set to {portrait}");
			string emission = line.emissionbase64;
			Logger.Log("Load", "Info", $"{name}); Portrait set to {emission}");
			SavedImage savedImage = new SavedImage(portrait, emission);
			Logger.Log("Load", "Info", $"Adding afforementioned conditions, and images to the Lists");
			conditionals.Add(name, conditions);
			saveimagals.Add(name, savedImage);
			savedNames.Add(name);
		}
	}
}