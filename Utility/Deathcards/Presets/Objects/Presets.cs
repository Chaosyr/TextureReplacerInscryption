using System.IO;
using TextureReplacer.Configuration;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	public class Preset
	{
		public string PortraitPath;
		public string EmissionPath;
		public string PortraitName;
		public string EmissionName;

		public Preset(string PortraitName, string EmissionName)
		{
			this.PortraitPath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-Presets");
			this.EmissionPath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-Presets");
			this.PortraitName = PortraitName;
			this.EmissionName = EmissionName;
		}
	}
}