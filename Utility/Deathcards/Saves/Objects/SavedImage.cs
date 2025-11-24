namespace TextureReplacer.Utility.Deathcards.Saves.Objects
{
	/// <summary>
	/// A object representing the saved images
	/// </summary>
	/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
	public class SavedImage
	{
		/// <summary>
		/// The Base64 Portrait Image
		/// </summary>
		public string PortraitImage;
		/// <summary>
		/// The Base64 Emission Image
		/// </summary>
		public string EmissionImage;
		
		/// <summary>
		/// Created the Saved Images Object
		/// </summary>
		/// <param name="PortraitImage">The Portrait base64</param>
		/// <param name="EmissionImage">The Emission base64</param>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public SavedImage(string PortraitImage, string EmissionImage)
		{
			this.PortraitImage = PortraitImage;
			this.EmissionImage = EmissionImage;
		}
	}
}