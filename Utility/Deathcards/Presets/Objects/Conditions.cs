using DiskCardGame;
using System.Collections.Generic;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	/// <summary>
	/// A object representing the conditions
	/// </summary>
	/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
	public class Conditions
	{
		/// <summary>
		/// The Attack Condition
		/// </summary>
		public int attack { get; set; }
		/// <summary>
		/// The Health Condition
		/// </summary>
		public int health { get; set; }
		/// <summary>
		/// The Abilities Condition
		/// </summary>
		public List<Ability> abilities { get; set; }
		/// <summary>
		/// The Blood Cost Condition
		/// </summary>
		public int bloodCost { get; set; }
		/// <summary>
		/// The Bone Cost Condition
		/// </summary>
		public int boneCost {get;set;}
		/// <summary>
		/// The Stat Icon Condition
		/// </summary>
		public SpecialStatIcon statIcon { get; set; }
		/// <summary>
		/// The Special Abilities Condition
		/// </summary>
		public List<SpecialTriggeredAbility> specialAbilities { get; set; }
		/// <summary>
		/// The Lost Eye Condition
		/// </summary>
		public bool lostEye { get; set; }

		/// <summary>
		/// Creates the Conditions Object
		/// </summary>
		/// <param name="attack">The attack condition.</param>
		/// <param name="health">The health condition.</param>
		/// <param name="abilities">The abilities condition.</param>
		/// <param name="bloodCost">The blood cost condition.</param>
		/// <param name="boneCost">The bone cost condition.</param>
		/// <param name="statIcon">The stat icon condition.</param>
		/// <param name="specialAbilities">The special abilities condition.</param>
		/// <param name="lostEye">The lost eye condition.</param>
		/// <returns>A Constructed Preset.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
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