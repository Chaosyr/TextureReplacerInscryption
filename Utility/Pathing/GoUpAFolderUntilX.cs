using DeathcardGenerator.Helpers.Logging;
using System.IO;

namespace TextureReplacer.Utility.Pathing
{
	public class GoUpAFolderUntilX
	{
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