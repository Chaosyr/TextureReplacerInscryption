using DeathcardGenerator.Helpers.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;

namespace TextureReplacer.Utility.Deathcards
{
	public class ChooseRandomPeices
	{
		/// <summary>
		/// Gets a randomized portrait peice and emission peice to add to a finalized set which we pass back.
		/// </summary>
		/// <returns>A list of emission and portrait peices to compile.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static (List<Image<Rgba32>>, List<Image<Rgba32>>) PeiceSelection()
		{
			Logger.Log("PeiceSelection", "Info", "Randomly selecting peices from the pool.");
			List<Image<Rgba32>> chosen = new List<Image<Rgba32>>();
			List<Image<Rgba32>> chosene = new List<Image<Rgba32>>();
			int iterator = 0;
			Random random = new Random();
			foreach (List<Image<Rgba32>> set in HandleTrees.Peices)
			{
				int randNum = random.Next(0, set.Count);
				chosen.Add(set[randNum]);
				Logger.Log("PeiceSelection", "Info", $"Selected peice {randNum} from current set {iterator} of peices.");
				try
				{
					chosene.Add(HandleTrees.EmissivePeices[iterator][randNum]);
					iterator++;
				}
				catch
				{
					iterator++;
				}
			}
			return (chosen, chosene);
		}
	}
}