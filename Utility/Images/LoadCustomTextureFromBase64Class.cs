using DeathcardGenerator.Helpers.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;

namespace TextureReplacer.Utility.Images
{
	public class LoadCustomTextureFromBase64Class
	{
		public static void LoadCustomTextureFromBase64(string base64, string filename)
		{
			Logger.Log("LoadCustomTextureFromBase64", "Info", $"Converting base64: {base64} into a png.");
			byte[] imageBytes = Convert.FromBase64String(base64);
			Image<Rgba32> image = Image.Load<Rgba32>(imageBytes);
			image.SaveAsPng(Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits\\{filename}.png"));
		}
	}
}