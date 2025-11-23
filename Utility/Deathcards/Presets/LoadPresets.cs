using DiskCardGame;
using System.Collections.Generic;
using System.IO;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards.Presets.Objects;

namespace TextureReplacer.Utility.Deathcards.Presets
{
	public class LoadPresets
	{
		public static Dictionary<string, Conditions> conditionals = new Dictionary<string, Conditions>();
		public static Dictionary<string, Objects.Presets> presetals = new Dictionary<string, Objects.Presets>();
		public static List<string> presetNames = new List<string>();
		
		public static void load()
		{
			conditionals.Clear();
			presetals.Clear();
			presetNames.Clear();
			string basePath = Path.GetFullPath(TextureReplacer.DLLPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			foreach (string line in File.ReadAllLines(basePath + "\\RESERVED-Presets.csv"))
			{
				if (line == "name,attack,health,abilities[],blood,bones,statIcon,specialAbilities[],lostEye,preset,preset_emission")
				{
					continue;
				}
				string[] linePieces = line.Split(',');
				string name = linePieces[0];
				int attack = int.Parse(linePieces[1]);
				int health = int.Parse(linePieces[2]);
				List<Ability> abilitiesList = new List<Ability>();
				if (linePieces[3] != "null")
				{
					string[] abilities = linePieces[3].Replace("[", "").Replace("]", "").Split(';');
					foreach (string ability in abilities)
					{
						Ability.TryParse(ability, out Ability ability2);
						abilitiesList.Add(ability2);
					}
				}
				int blood = int.Parse(linePieces[4]);
				int bones = int.Parse(linePieces[5]);
				SpecialStatIcon icon = SpecialStatIcon.None;
				if (linePieces[7] != "null")
				{
					SpecialStatIcon.TryParse(linePieces[6], out SpecialStatIcon icon2);
					icon = icon2;
				}
				List<SpecialTriggeredAbility> spabilitiesList = new List<SpecialTriggeredAbility>();
				if (linePieces[7] != "null")
				{
					string[] spabilities = linePieces[7].Replace("[", "").Replace("]", "").Split(';');
					foreach (string spability in spabilities)
					{
						SpecialTriggeredAbility.TryParse(spability, out SpecialTriggeredAbility spability2);
						spabilitiesList.Add(spability2);
					}
				}
				bool LostEye = bool.Parse(linePieces[8]);
				Conditions conditions = new Conditions(attack, health, abilitiesList, blood, bones, icon, spabilitiesList, LostEye);
				string portrait = linePieces[9];
				string emission = linePieces[10];
				Objects.Presets preset = new Objects.Presets(portrait, emission);
				conditionals.Add(name, conditions);
				presetals.Add(name, preset);
				presetNames.Add(name);
			}
		}
	}
}