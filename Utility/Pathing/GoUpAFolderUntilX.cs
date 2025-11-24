using DeathcardGenerator.Helpers.Logging;
using System.IO;

namespace TextureReplacer.Utility.Pathing
{
	public class GoUpAFolderUntilX
	{
		/// <summary>
		/// Gets the path backward from the inputted path to the inputted X value
		/// </summary>
		/// <param name="X">What directory to look for.</param>
		/// <param name="path">The path you want to trace from.</param>
		/// <returns>The final path after getting back to where the current directory is X.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static string Approach(string X, string path)
		{
			while (Path.GetFileName(Path.GetFullPath(path)) != X)
			{
				Logger.Log("Approach", "Info", $"Currently attempting path; {Path.GetFullPath(path)}");
				path += "\\..";
			}
			Logger.Log("Approach", "Info", $"Found path where end equals {X}; {Path.GetFullPath(path)}");
			return path;
		}
	}
}