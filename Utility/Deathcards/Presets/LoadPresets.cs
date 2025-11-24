using DeathcardGenerator.Helpers.Logging;
using DiskCardGame;
using System.Collections.Generic;
using System.IO;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.CSVs;
using TextureReplacer.Utility.Deathcards.Presets.Objects;
using TimeElapsingConsolePlugin.Util;

namespace TextureReplacer.Utility.Deathcards.Presets
{
	public class LoadPresets
	{
		public static Dictionary<string, Conditions> conditionals = new Dictionary<string, Conditions>();
		public static Dictionary<string, Preset> presetals = new Dictionary<string, Preset>();
		public static List<string> presetNames = new List<string>();
		
		/// <summary>
		/// Loads the presets, names, and conditions.
		/// </summary>
		/// <returns>A Dictionary of Name -> Preset, Name -> Condtions, and a List of Names.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void load()
		{
			Information information = Logging.StartWaitTime("List Clearence", "ms", "Texture Replacer");
			conditionals.Clear();
			presetals.Clear();
			presetNames.Clear();
			Logging.StopWaitTime(information);
			string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			string fullPath = Path.GetFullPath(basePath + "\\RESERVED-Presets.csv");
			var csv = ParseCSVClass.ParseCSV<Presets_CSV>(fullPath);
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
                Logger.Log("Load", "Info", $"{name}); Attack set to {health}");
                List<Ability> abilitiesList = new List<Ability>();
                if (line.abilities != "null")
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
                if (line.statIcon != "null")
                {
                	SpecialStatIcon.TryParse(line.statIcon, out SpecialStatIcon icon2);
                	Logger.Log("Load", "Info", $"{name}); Stat Icon set to {icon2.ToString()}");
                	icon = icon2;
                }
                List<SpecialTriggeredAbility> spabilitiesList = new List<SpecialTriggeredAbility>();
                if (line.specialAbilities != "null")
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
				string portrait = line.portraitFile;
				Logger.Log("Load", "Info", $"{name}); Portrait Name set to {portrait}");
				string emission = line.emissionFile;
				Logger.Log("Load", "Info", $"{name}); Emission Name set to {portrait}");
				Preset preset = new Preset(portrait, emission);
				Logger.Log("Load", "Info", $"Adding afforementioned conditions, and presets to the Lists");
				conditionals.Add(name, conditions);
				presetals.Add(name, preset);
				presetNames.Add(name);
			}
		}
	}
}