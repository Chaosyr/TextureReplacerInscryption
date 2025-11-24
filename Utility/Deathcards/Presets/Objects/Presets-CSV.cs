using CsvHelper.Configuration.Attributes;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	/// <summary>
	/// A object representing the presets CSV
	/// </summary>
	/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
	public class Presets_CSV
	{
		/// <summary>
		/// The Name of the Preset
		/// </summary>
		public string name { get; set; }
		/// <summary>
		/// The Attack of the Preset
        /// </summary>
		public string attack { get; set; }
		/// <summary>
		/// The Health of the Preset
		/// </summary>
		public string health { get; set; }
		/// <summary>
		/// The Ability List of the Preset
		/// </summary>
		[Name("abilities[]")]
		public string abilities { get; set; }
		/// <summary>
		/// The Blood Cost of the Preset
		/// </summary>
		public string blood { get; set; }
		/// <summary>
		/// The Bone Cost of the Preset
		/// </summary>
		[Name("bones")]
		public string bone { get; set; }
		/// <summary>
		/// The Stat Icon of the Preset
		/// </summary>
		public string statIcon { get; set; }
		/// <summary>
		/// The Special Abilities of the Preset
		/// </summary>
		[Name("specialAbilities[]")]
		public string specialAbilities { get; set; }
		/// <summary>
		/// The Lost Eye of the Preset
		/// </summary>
		public string lostEye { get; set; }
		/// <summary>
		/// The Portrait of the Preset
		/// </summary>
		[Name("preset")]
		public string portraitFile { get; set; }
		/// <summary>
		/// The Emission of the Preset
		/// </summary>
		[Name("preset_emission")]
		public string emissionFile { get; set; }
	}
}