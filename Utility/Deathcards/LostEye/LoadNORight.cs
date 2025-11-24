using DeathcardGenerator.Helpers.Logging;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TextureReplacer.Configuration;
using TimeElapsingConsolePlugin.Util;

namespace TextureReplacer.Utility.Deathcards.LostEye
{
	public class LoadNORight
	{
		public static Dictionary<string, List<bool>> subPaths = new Dictionary<string, List<bool>>();
		public static Dictionary<string, List<bool>> subPathsEmissive = new Dictionary<string, List<bool>>();
		
		/// <summary>
		/// Loads the subPaths, their Emissive variant and whether they should be included in LostEye and whether the LostEye should be inverted from RESERVED-NORIGHT.txt
		/// </summary>
		/// <returns>A Dictionary of Path -> List of Bool for the SubPaths and Emissives under the SubPaths.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void Load()
		{
			Information information = Logging.StartWaitTime("List Clearence", "ms", "Texture Replacer");
			subPaths.Clear();
			subPathsEmissive.Clear();
			Logging.StopWaitTime(information);
			
			string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			string fileName = "RESERVED-NORIGHT.txt";
			string FULLPATH = Path.GetFullPath(basePath + $"\\{fileName}");

			Logger.Log("LoadNORIGHT", "Info", "Parsing the NoRight.txt provided.");
			foreach (string line in File.ReadAllLines(FULLPATH))
			{
				List<bool> subPathBools = new List<bool>();
				List<bool> subPathEmissiveBools = new List<bool>();
				if ((line.StartsWith("/") || line.StartsWith("\\") || line.StartsWith("|") || string.IsNullOrWhiteSpace(line)) && !line.StartsWith("|->"))
				{
					continue;
				}
				List<string> lineSegmento = line.Split('=').ToList();
				if (lineSegmento[0].StartsWith("|->"))
				{
					Logger.Log("LoadNORIGHT", "Info", "Handling Emmissive.");
					bool NoRightApplicable = bool.Parse(lineSegmento[0].Replace("|->", "").Trim());
					bool inverse = false;
					if (NoRightApplicable)
					{
						inverse = bool.Parse(lineSegmento[1].Trim());
					}
					subPathEmissiveBools.Add(NoRightApplicable);
					subPathEmissiveBools.Add(inverse);
					Logger.Log("LoadNORIGHT", "Info", $"NoRight variables for Emissive in {subPaths.Last().Key} set to {bool.Parse(lineSegmento[0].Replace($"|->", "").Trim())} and {bool.Parse(lineSegmento[1].Trim())}.");
					subPathsEmissive.Add(subPaths.Last().Key, subPathEmissiveBools);
				}
				else
				{
					Logger.Log("LoadNORIGHT", "Info", "Handling Subfolder.");
					string pathBit = lineSegmento[0].Trim();
					bool NoRightApplicable = bool.Parse(lineSegmento[1].Trim());
					bool inverse = false;
					if (NoRightApplicable)
					{
						inverse = bool.Parse(lineSegmento[2].Trim());
					}
					subPathBools.Add(NoRightApplicable);
					subPathBools.Add(inverse);
					Logger.Log("LoadNORIGHT", "Info", $"NoRight variables for {pathBit} set to {bool.Parse(lineSegmento[1].Replace($"|->", "").Trim())} and {bool.Parse(lineSegmento[2].Trim())}.");
					subPaths.Add(pathBit, subPathBools);
				}
			}
		}
	}
}