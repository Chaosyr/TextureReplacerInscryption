using DiskCardGame;
using System.Linq;
using TextureReplacer.Utility.Deathcards.Presets.Objects;

namespace TextureReplacer.Utility.Deathcards
{
	public class CheckConditions
	{
		public static bool Check(string name, Conditions conditions, CardInfo info, CardModificationInfo modificationInfo)
		{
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