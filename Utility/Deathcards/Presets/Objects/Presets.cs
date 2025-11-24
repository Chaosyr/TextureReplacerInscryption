using System.IO;
using TextureReplacer.Configuration;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	/// <summary>
	/// A object representing the presets
	/// </summary>
	/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
	public class Preset
	{
		/// <summary>
		/// The Portrait Path
        /// </summary>
		public string PortraitPath;
		/// <summary>
		/// The Emission Path of the Preset
		/// </summary>
		public string EmissionPath;
		/// <summary>
		/// The Portrait Name of the Preset
		/// </summary>
		public string PortraitName;
		/// <summary>
		/// The Emission Name of the Preset
		/// </summary>
		public string EmissionName;
		
		/// <summary>
		/// Creates the Presets Object
		/// </summary>
		/// <param name="PortraitName">The portrait file name including the .png</param>
		/// <param name="EmissionName">The emission file name including the .png</param>
		/// <returns>A Constructed Preset.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public Preset(string PortraitName, string EmissionName)
		{
			this.PortraitPath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-Presets");
			this.EmissionPath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-Presets");
			this.PortraitName = PortraitName;
			this.EmissionName = EmissionName;
		}
	}
}