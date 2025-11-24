using CsvHelper.Configuration.Attributes;

namespace TextureReplacer.Utility.Deathcards.Saves.Objects
{
	/// <summary>
	/// A object representing the saves CSV
	/// </summary>
	/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
	public class Saves_CSV
	{
		/// <summary>
		/// The name of the save
		/// </summary>
		public string name { get; set; }
		/// <summary>
		/// The attack of the save
		/// </summary>
		public string attack { get; set; }
		/// <summary>
		/// The health of the save
		/// </summary>
		public string health { get; set; }
		/// <summary>
		/// The ability list of the save
		/// </summary>
		[Name("abilities[]")]
		public string abilities { get; set; }
		/// <summary>
		/// The blood cost of the save
		/// </summary>
		public string blood { get; set; }
		/// <summary>
		/// The bone cost of the save
		/// </summary>
		[Name("bones")]
		public string bone { get; set; }
		/// <summary>
		/// The stat icon of the save
		/// </summary>
		public string statIcon { get; set; }
		/// <summary>
		/// The special ability list of the save
		/// </summary>
		[Name("specialAbilities[]")]
		public string specialAbilities { get; set; }
		/// <summary>
		/// The lost eye bool of the save
		/// </summary>
		public string lostEye { get; set; }
		/// <summary>
		/// The portrait of the save
		/// </summary>
		[Name("portrait")]
		public string portraitbase64 { get; set; }
		/// <summary>
		/// The emission of the save
		/// </summary>
		[Name("emission")]
		public string emissionbase64 { get; set; }
	}
}