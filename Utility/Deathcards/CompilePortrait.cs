using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Collections.Generic;
using System.IO;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards.LostEye;
using UnityEngine;
using Logger = DeathcardGenerator.Helpers.Logging.Logger;

namespace TextureReplacer.Utility.Deathcards
{
	public class CompilePortrait
	{
		/// <summary>
		/// Compiles the Portrait and Emission for the deathcard.
		/// </summary>
		/// <param name="compiledPieces">The compiled set of peices for the base portrait.</param>
		/// <param name="compiledEPieces">The compiled set of peices for the emission.</param>
		/// <param name="Name">The name to associate with the portrait in our cases its just deathcardtemp.</param>
		/// <param name="Losteye">A bool that allows us to determine whether to handle the eye being lost or not.</param>
		/// <returns>A saved emission and portrait.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void compile(List<Image<Rgba32>> compiledPieces, List<Image<Rgba32>> compiledEPieces, string Name, bool Losteye)
		{
			Logger.Log("Compile", "Info", "Compiling Deathcard Portrait.");
			Image<Rgba32> image = new Image<Rgba32>(114, 94);
			image.Mutate(img =>
			{
				foreach (Image<Rgba32> imag in compiledPieces)
				{
					img.DrawImage(imag, new Point(0, 0), 1.0f);
				}
			});

			Logger.Log("Compile", "Info", "Attempting to Compile Deathcard Emission.");
			Image<Rgba32> image2 = new Image<Rgba32>(114, 94);
			if (compiledEPieces.Count > 0)
			{
				image2.Mutate(img =>
				{
					foreach (Image<Rgba32> imag in compiledEPieces)
					{
						img.DrawImage(imag, new Point(0, 0), 1.0f);
					}
				});
			}
			
			if (Losteye)
			{
				(image, image2) = HandleLostEye.LOSTMAEYE(image, image2);
			}
			
			Logger.Log("Compile", "Info", $"Saving Deathcard Portrait at {Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}.png")}");
			image.SaveAsPng(Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}.png"));
			image.Dispose();
			
			Logger.Log("Compile", "Info", $"Saving Deathcard Emission at {Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}_Emissive.png")}");
			image2.SaveAsPng(Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}_Emissive.png"));
			image2.Dispose();
		}
	}
}