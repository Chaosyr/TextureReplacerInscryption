using DeathcardGenerator.Helpers.Logging;
using System.Collections.Generic;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;
using System.Reflection;
using TextureReplacer.Configuration;
using TimeElapsingConsolePlugin.Util;

namespace TextureReplacer.Utility.Deathcards
{
	public class HandleTrees
	{
		public static List<List<Image<Rgba32>>> Peices = new List<List<Image<Rgba32>>>();
		public static List<List<Image<Rgba32>>> EmissivePeices = new List<List<Image<Rgba32>>>();
		
		/// <summary>
		/// Loads the Peices for the chosen deathcard system.
		/// </summary>
		/// <returns>A List of a Set of Peices for the base portrait and emissions which are constructed to this class.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void LoadPeices()
		{
			Logger.Log("LoadPeices", "Info", "Clearing Lists");
			Information information = Logging.StartWaitTime("List Clearence", "ms", "Texture Replacer");
			Peices.Clear();
			EmissivePeices.Clear();
			Logging.StopWaitTime(information);
			
			foreach (string subPath in Directory.GetDirectories(Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}")))
			{
				if (Path.GetFileName(subPath).StartsWith("RESERVED-"))
				{
					Logger.Log("LoadPeices", "Info", "Found a reserved prefixed item, skipping.                                                                                                             ");
					continue;
				}
				Logger.Log("LoadPeices", "Info", $"Scanning through {Path.GetFileName(subPath)}.                                                                                                             ");
				List<Image<Rgba32>> peices = new List<Image<Rgba32>>();
				List<Image<Rgba32>> emissivepeices = new List<Image<Rgba32>>();
				
				foreach (string file in Directory.GetFiles(Path.GetFullPath(subPath)))
				{
					if (file.EndsWith(".png") && !Path.GetFileName(file).StartsWith("RESERVED-"))
					{
						Logger.Log("LoadPeices", "Info", $"Found a piece item, named/at {file}.                         ");
						peices.Add(Image.Load<Rgba32>(file));
					}
				}
				
				string emissiveFolder = Path.Combine(subPath, "Emissive");
				if (Directory.Exists(emissiveFolder))
				{
					foreach (string file in Directory.GetFiles(emissiveFolder))
					{
						if (file.EndsWith(".png") && !Path.GetFileName(file).StartsWith("RESERVED-"))
						{
							Logger.Log("LoadPeices", "Info", $"Found a piece item, named/at {file}.                         ");
							emissivepeices.Add(Image.Load<Rgba32>(file));
						}
					}
				}
				
				Peices.Add(peices);
				EmissivePeices.Add(emissivepeices);
			}
		}
	}
}