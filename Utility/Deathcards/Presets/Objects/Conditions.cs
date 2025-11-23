using DiskCardGame;
using System.Collections.Generic;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	public class Conditions
	{
		public int attack { get; set; }
		public int health { get; set; }
		public List<Ability> abilities { get; set; }
		public int bloodCost { get; set; }
		public int boneCost {get;set;}
		public SpecialStatIcon statIcon { get; set; }
		public List<SpecialTriggeredAbility> specialAbilities { get; set; }
		public bool lostEye { get; set; }

		public Conditions(int attack, int health, List<Ability> abilities, int bloodCost, int boneCost, SpecialStatIcon statIcon, List<SpecialTriggeredAbility> specialAbilities, bool lostEye)
		{
			this.attack = attack;
			this.health = health;
			this.abilities = abilities;
			this.bloodCost = bloodCost;
			this.boneCost = boneCost;
			this.statIcon = statIcon;
			this.specialAbilities = specialAbilities;
			this.lostEye = lostEye;
		}
	}
}