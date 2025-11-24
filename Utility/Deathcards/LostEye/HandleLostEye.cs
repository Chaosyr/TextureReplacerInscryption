using DeathcardGenerator.Helpers.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Advanced;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards.LostEye;

namespace TextureReplacer.Utility.Deathcards.LostEye
{
	public class HandleLostEye
	{
		/// <summary>
		/// Handles the case of a lost eye
		/// </summary>
		/// <param name="basePortrait">The base portrait in which the lost eye will take affect to.</param>
		/// <param name="baseEmission">The base emission in which the lost eye will take affect to.</param>
		/// <return name="basePortrait">The base portrait after the lost right eye applies.</return>
		/// <return name="baseEmission">The base emission after the lost right eye applies.</return>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static (Image<Rgba32> basePortrait, Image<Rgba32> baseEmission) LOSTMAEYE(Image<Rgba32> basePortrait, Image<Rgba32> baseEmission)
		{
			string basePath = Path.GetFullPath(TextureReplacer.ConfigPath + "\\Deathcards" + $"\\{BasicConfiguration.deathcardSystem.Value}");
			string fileName = "RESERVED-NORIGHT.txt";
			string FULLPATH = Path.GetFullPath(basePath + $"\\{fileName}");

			Logger.Log("HandleLostEye", "Info", "Parsing the NoRight Subpaths provided.");
			foreach (KeyValuePair<string, List<bool>> kvp in LoadNORight.subPaths)
			{
				Logger.Log("HandleLostEye", "Info", $"Proceed in path {kvp.Key}? result {kvp.Value[0]}.");
				if (kvp.Value[0] == true)
				{
					Logger.Log("HandleLostEye", "Info", $"Get and Load applicable NoRight.");
					string path = Path.GetFullPath(basePath + $"\\{kvp.Key}" + $"\\RESERVED-NoRight.png");
					Image<Rgba32> image = Image.Load<Rgba32>(path);
					Logger.Log("HandleLostEye", "Info", $"Checking if we inverse for {kvp.Key}, result {kvp.Value[1]}.");
					if (kvp.Value[1] == true)
					{
						Logger.Log("HandleLostEye", "Info", $"Inverse portrait alpha");
						basePortrait.ProcessPixelRows(accessor =>
						{
							for (int y = 0; y < accessor.Height; y++)
							{
								Span<Rgba32> row = accessor.GetRowSpan(y);
								for (int x = 0; x < row.Length; x++)
								{
									ref Rgba32 px = ref row[x];
									px.A = (byte)(255 - px.A);
								}
							}
						});

						Logger.Log("HandleLostEye", "Info", $"Paste in No Right");
						basePortrait.Mutate(img =>
						{
							img.DrawImage(image, new Point(0, 0), 1.0f);
						});

						Logger.Log("HandleLostEye", "Info", $"Inverse portrait alpha");
						basePortrait.ProcessPixelRows(accessor =>
						{
							for (int y = 0; y < accessor.Height; y++)
							{
								Span<Rgba32> row = accessor.GetRowSpan(y);
								for (int x = 0; x < row.Length; x++)
								{
									ref Rgba32 px = ref row[x];
									px.A = (byte)(255 - px.A);
								}
							}
						});
					}
					else if (kvp.Value[1] == false)
					{
						Logger.Log("HandleLostEye", "Info", $"Paste in No Right");
						basePortrait.Mutate(img =>
						{
							img.DrawImage(image, new Point(0, 0), 1.0f);
						});
					}
				}
			}

			Logger.Log("HandleLostEye", "Info", "Parsing the NoRight Subpaths provided.");
			foreach (KeyValuePair<string, List<bool>> kvp in LoadNORight.subPathsEmissive)
			{
				Logger.Log("HandleLostEye", "Info", $"Proceed in path {kvp.Key}? result {kvp.Value[0]}.");
				if (kvp.Value[0] == true)
				{
					Logger.Log("HandleLostEye", "Info", $"Get and Load applicable NoRight.");
					string path = Path.GetFullPath(basePath + $"\\{kvp.Key}\\Emissive" + $"\\RESERVED-NoRight.png");
					Image<Rgba32> image = Image.Load<Rgba32>(path);
					Logger.Log("HandleLostEye", "Info", $"Checking if we inverse for {kvp.Key}, result {kvp.Value[1]}.");
					if (kvp.Value[1] == true)
					{
						Logger.Log("HandleLostEye", "Info", $"Inverse portrait alpha");
						baseEmission.ProcessPixelRows(accessor =>
						{
							for (int y = 0; y < accessor.Height; y++)
							{
								Span<Rgba32> row = accessor.GetRowSpan(y);
								for (int x = 0; x < row.Length; x++)
								{
									ref Rgba32 px = ref row[x];
									px.R = (byte)(255 - px.R);
									px.G = (byte)(255 - px.G);
									px.B = (byte)(255 - px.B);
									px.A = (byte)(255 - px.A);
								}
							}
						});

						Logger.Log("HandleLostEye", "Info", $"Paste in No Right");
						baseEmission.Mutate(img =>
						{
							img.DrawImage(image, new Point(0, 0), 1.0f);
						});

						Logger.Log("HandleLostEye", "Info", $"Inverse portrait alpha");
						baseEmission.ProcessPixelRows(accessor =>
						{
							for (int y = 0; y < accessor.Height; y++)
							{
								Span<Rgba32> row = accessor.GetRowSpan(y);
								for (int x = 0; x < row.Length; x++)
								{
									ref Rgba32 px = ref row[x];
									px.A = (byte)(255 - px.A);
									px.R = (byte)(255 - px.R);
									px.G = (byte)(255 - px.G);
									px.B = (byte)(255 - px.B);
								}
							}
						});
					}
					else if (kvp.Value[1] == false)
					{
						Logger.Log("HandleLostEye", "Info", $"Paste in No Right");
						baseEmission.Mutate(img =>
						{
							img.DrawImage(image, new Point(0, 0), 1.0f);
						});
					}
				}
			}
			return (basePortrait, baseEmission);
		}
	}
}