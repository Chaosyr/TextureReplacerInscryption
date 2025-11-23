using System.IO;
using TextureReplacer.Configuration;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	public class Presets
	{
		public string PortraitPath;
		public string EmissionPath;
		public string PortraitName;
		public string EmissionName;

		public Presets(string PortraitName, string EmissionName)
		{
			this.PortraitPath = Path.GetFullPath(TextureReplacer.DLLPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-Presets");
			this.EmissionPath = Path.GetFullPath(TextureReplacer.DLLPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-Presets");
			this.PortraitName = PortraitName;
			this.EmissionName = EmissionName;
		}
	}
}