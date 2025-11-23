using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Collections.Generic;
using System.IO;
using TextureReplacer.Configuration;
using UnityEngine;

namespace TextureReplacer.Utility.Deathcards
{
	public class CompilePortrait
	{
		public static void compile(List<Image<Rgba32>> compiledPieces, List<Image<Rgba32>> compiledEPieces, List<Image<Rgba32>> compiledEPiecesRightERASED, string Name, bool Losteye)
		{
			Image<Rgba32> image = new Image<Rgba32>(114, 94);
			image.Mutate(img =>
			{
				foreach (Image<Rgba32> imag in compiledPieces)
				{
					img.DrawImage(imag, new Point(0, 0), 1.0f);
				}
				if (Losteye == true)
				{
					Image<Rgba32> lostEye = Image.Load<Rgba32>(Path.GetFullPath(TextureReplacer.DLLPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}" + "\\RESERVED-EyeBlocker.png"));
					img.DrawImage(lostEye, new Point(0, 0), 1.0f);
				}
			});
			image.SaveAsPng(Path.GetFullPath(TextureReplacer.DLLPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}.png"));
			image.Dispose();

			if (compiledEPieces.Count > 0)
			{
				Image<Rgba32> image2 = new Image<Rgba32>(114, 94);
				image2.Mutate(img =>
				{
					if (Losteye == true)
					{
						foreach (Image<Rgba32> imag in compiledEPiecesRightERASED)
						{
							img.DrawImage(imag, new Point(0, 0), 1.0f);
						}
					}
					else
					{
						foreach (Image<Rgba32> imag in compiledEPieces)
						{
							img.DrawImage(imag, new Point(0, 0), 1.0f);
						}
					}
				});
				image2.SaveAsPng(Path.GetFullPath(TextureReplacer.DLLPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}_Emissive.png"));
				image2.Dispose();
			}
			else
			{
				Image<Rgba32> image2 = new Image<Rgba32>(114, 94);
				image2.SaveAsPng(Path.GetFullPath(TextureReplacer.DLLPath + $"\\Deathcards\\RESERVED-Portraits\\{Name}_Emissive.png"));
				image2.Dispose();
			}
		}
	}
}