using DeathcardGenerator.Helpers.Logging;
using DiskCardGame;
using System.Linq;
using TextureReplacer.Utility.Deathcards.Presets.Objects;

namespace TextureReplacer.Utility.Deathcards
{
	public class CheckConditions
	{
		/// <summary>
		/// Checks whether the passed in cardmods match the passed in conditions. NOTE FOR MODDERS, FOR THINGS HANDLED BY API'S DEATHCARDSYSTEM YOU WILL NEED TO PATCH YOUR CONDITIONS INTO MINE.
		/// </summary>
		/// <param name="name">The name to check against the card modification name.</param>
		/// <param name="conditions">The conditions to check against the modifications.</param>
		/// <param name="modificationInfo">The modifications to check against the conditions.</param>
		/// <returns>A true or false for whether the conditions and cardmods match.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static bool Check(string name, Conditions conditions, CardModificationInfo modificationInfo)
		{
			Logger.Log("Check", "Info", $"Name Check Evaluates to {name == modificationInfo.nameReplacement}");
			Logger.Log("Check", "Info", $"Attack Check Evaluates to {conditions.attack == modificationInfo.attackAdjustment}");
			Logger.Log("Check", "Info", $"Health Check Evaluates to {conditions.health == modificationInfo.healthAdjustment}");
			Logger.Log("Check", "Info", $"Abilities Check Evaluates to {modificationInfo.abilities.All(conditions.abilities.Contains)}");
			Logger.Log("Check", "Info", $"Blood Cost Check Evaluates to {conditions.bloodCost == modificationInfo.bloodCostAdjustment}");
			Logger.Log("Check", "Info", $"Bone Cost Check Evaluates to {conditions.boneCost == modificationInfo.bonesCostAdjustment}");
			Logger.Log("Check", "Info", $"Stat Icon Check Evaluates to {conditions.statIcon == modificationInfo.statIcon}");
			Logger.Log("Check", "Info", $"Special Abilities Check Evaluates to {modificationInfo.specialAbilities.All(conditions.specialAbilities.Contains)}");
			Logger.Log("Check", "Info", $"Lost Eye Check Evaluates to {conditions.lostEye == modificationInfo.deathCardInfo.lostEye}");
			return (name == modificationInfo.nameReplacement 
			        && conditions.attack == modificationInfo.attackAdjustment 
			        && conditions.health == modificationInfo.healthAdjustment
			        && modificationInfo.abilities.All(conditions.abilities.Contains)
			        && conditions.bloodCost == modificationInfo.bloodCostAdjustment
			        && conditions.boneCost == modificationInfo.bonesCostAdjustment
			        && conditions.statIcon == modificationInfo.statIcon
			        && modificationInfo.specialAbilities.All(conditions.specialAbilities.Contains)
			        && conditions.lostEye == modificationInfo.deathCardInfo.lostEye
				);
		}
	}
}