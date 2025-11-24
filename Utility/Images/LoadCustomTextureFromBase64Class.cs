using DeathcardGenerator.Helpers.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;

namespace TextureReplacer.Utility.Images
{
	public class LoadCustomTextureFromBase64Class
	{
		/// <summary>
		/// Loads a custom texture from base 64 and saves it.
		/// </summary>
		/// <param name="filename">The name of the file.</param>
		/// <param name="base64">The images base64 which will be converted into a image.</param>
		/// <returns>A saved png file from the passed filename from the base64 passed in</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void LoadCustomTextureFromBase64(string base64, string filename)
		{
			Logger.Log("LoadCustomTextureFromBase64", "Info", $"Converting base64: {base64} into a png.");
			byte[] imageBytes = Convert.FromBase64String(base64);
			Image<Rgba32> image = Image.Load<Rgba32>(imageBytes);
			image.SaveAsPng(Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits\\{filename}.png"));
		}
	}
}