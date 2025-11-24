using CsvHelper.Configuration.Attributes;

namespace TextureReplacer.Utility.Deathcards.Saves.Objects
{
	public class Saves_CSV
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
		[Name("portrait")]
		public string portraitbase64 { get; set; }
		[Name("emission")]
		public string emissionbase64 { get; set; }
	}
}