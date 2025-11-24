using CsvHelper.Configuration.Attributes;

namespace TextureReplacer.Utility.Deathcards.Presets.Objects
{
	public class Presets_CSV
	{
		public string name { get; set; }
		public string attack { get; set; }
		public string health { get; set; }
		[Name("abilities[]")]
		public string abilities { get; set; }
		public string blood { get; set; }
		[Name("bones")]
		public string bone { get; set; }
		public string statIcon { get; set; }
		[Name("specialAbilities[]")]
		public string specialAbilities { get; set; }
		public string lostEye { get; set; }
		[Name("preset")]
		public string portraitFile { get; set; }
		[Name("preset_emission")]
		public string emissionFile { get; set; }
	}
}