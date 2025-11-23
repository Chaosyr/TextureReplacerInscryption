using System.Collections.Generic;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;
using System.Reflection;
using TextureReplacer.Configuration;

namespace TextureReplacer.Utility.Deathcards
{
	public class HandleTrees
	{
		public static List<List<Image<Rgba32>>> Peices = new List<List<Image<Rgba32>>>();
		public static List<List<Image<Rgba32>>> EmissivePeices = new List<List<Image<Rgba32>>>();
		public static List<List<Image<Rgba32>>> EmissivePeicesRightEradicated = new List<List<Image<Rgba32>>>();
		
		public static void LoadPeices()
		{
			Peices.Clear();
			EmissivePeices.Clear();
			EmissivePeicesRightEradicated.Clear();
			
			foreach (string subPath in Directory.GetDirectories(Path.GetFullPath(TextureReplacer.DLLPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}")))
			{
				if (Path.GetFileName(subPath).StartsWith("RESERVED-"))
				{
					continue;
				}
				List<Image<Rgba32>> peices = new List<Image<Rgba32>>();
				List<Image<Rgba32>> emissivepeices = new List<Image<Rgba32>>();
				List<Image<Rgba32>> emissivepeicesnoright = new List<Image<Rgba32>>();
				
				foreach (string file in Directory.GetFiles(Path.GetFullPath(subPath)))
				{
					if (file.EndsWith(".png"))
					{
						peices.Add(Image.Load<Rgba32>(file));
					}
				}
				
				string emissiveFolder = Path.Combine(subPath, "Emissive");
				if (Directory.Exists(emissiveFolder))
				{
					foreach (string file in Directory.GetFiles(emissiveFolder))
					{
						if (file.EndsWith(".png"))
						{
							emissivepeices.Add(Image.Load<Rgba32>(file));
						}
					}
				}
				
				string noRightFolder = Path.Combine(subPath, emissiveFolder, "NoRight");
				if (Directory.Exists(noRightFolder))
				{
					foreach (string file in Directory.GetFiles(noRightFolder))
					{
						if (file.EndsWith(".png"))
						{
							emissivepeicesnoright.Add(Image.Load<Rgba32>(file));
						}
					}
				}
				Peices.Add(peices);
				EmissivePeices.Add(emissivepeices);
				EmissivePeicesRightEradicated.Add(emissivepeicesnoright);
			}
		}
	}
}