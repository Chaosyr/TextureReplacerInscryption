using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;

namespace TextureReplacer.Utility.Deathcards
{
	public class ChooseRandomPeices
	{
		public static (List<Image<Rgba32>>, List<Image<Rgba32>>, List<Image<Rgba32>>) PeiceSelection()
		{
			List<Image<Rgba32>> chosen = new List<Image<Rgba32>>();
			List<Image<Rgba32>> chosene = new List<Image<Rgba32>>();
			List<Image<Rgba32>> chosenenoright = new List<Image<Rgba32>>();
			int iterator = 0;
			Random random = new Random();
			foreach (List<Image<Rgba32>> set in HandleTrees.Peices)
			{
				int randNum = random.Next(0, set.Count);
				chosen.Add(set[randNum]);
				try
				{
					chosene.Add(HandleTrees.EmissivePeices[iterator][randNum]);
					chosenenoright.Add(HandleTrees.EmissivePeicesRightEradicated[iterator][randNum]);
					iterator++;
				}
				catch
				{
					iterator++;
				}
			}
			return (chosen, chosene, chosenenoright);
		}
	}
}