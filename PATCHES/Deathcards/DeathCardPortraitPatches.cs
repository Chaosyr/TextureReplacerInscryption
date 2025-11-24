using DiskCardGame;
using HarmonyLib;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using System.Collections.Generic;
using System.IO;
using TextureReplacer.Configuration;
using TextureReplacer.Utility.Deathcards;
using TextureReplacer.Utility.Deathcards.Presets;
using TextureReplacer.Utility.Deathcards.Presets.Objects;
using TextureReplacer.Utility.Deathcards.Saves;
using TextureReplacer.Utility.Deathcards.Saves.Objects;
using TextureReplacer.Utility.Images;
using UnityEngine;
using Logger = DeathcardGenerator.Helpers.Logging.Logger;

namespace TextureReplacer.PATCHES.Deathcards
{
	[HarmonyPatch]
	public class DeathCardPortraitPatches
	{
		/// <summary>
		/// Patches Apply Card Info, to handle the new logic of randomized portraits/presets and loading/writing saves for them.
		/// </summary>
		/// <param name="card">The referenced card in which we take the mods from to use in our portrait logic.</param>
		/// <param name="__instance">The base class that the patchs function comes from.</param>
		/// <returns>A displayed death card portrait applyed to the card info.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		[HarmonyPrefix, HarmonyPatch(typeof(DeathCardPortrait), nameof(DeathCardPortrait.ApplyCardInfo))]
		public static bool ApplyCardInfoPrepatch(ref CardInfo card, DeathCardPortrait __instance)
		{
			if (BasicConfiguration.enableDeathcardReplacement.Value)
			{
				CardModificationInfo cardModificationInfo = card.Mods.Find((CardModificationInfo x) => x.deathCardInfo != null);
				if (cardModificationInfo == null)
				{
					Logger.Log("ApplyCardInfoPrepatch", "Error", $"No card modification mods?!?!!? How did this occur?");
					return false;
				}

				Sprite empty = GetCustomImageClass.GetCustomImage("Empty", Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits"));

				bool isPreset = LoadPresets.presetNames.Contains(cardModificationInfo.nameReplacement);
				bool isSaved = LoadSaves.savedNames.Contains(cardModificationInfo.nameReplacement);

				LoadPresets.conditionals.TryGetValue(cardModificationInfo.nameReplacement, out Conditions conditions);
				LoadSaves.conditionals.TryGetValue(cardModificationInfo.nameReplacement, out Conditions conditions2);

				if (conditions == null && conditions2 == null)
				{
					Logger.Log("ApplyCardInfoPrepatch", "Error", $"No Conditions associated with {cardModificationInfo.nameReplacement}.");
				}

				LoadPresets.presetals.TryGetValue(cardModificationInfo.nameReplacement, out Preset presets);
				LoadSaves.saveimagals.TryGetValue(cardModificationInfo.nameReplacement, out SavedImage savedimages);

				if (savedimages != null)
				{
					if (CheckConditions.Check(cardModificationInfo.nameReplacement, conditions2, cardModificationInfo))
					{
						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Saved image corralation found.");

						LoadCustomTextureFromBase64Class.LoadCustomTextureFromBase64(savedimages.PortraitImage, "deathcardtemp");
						LoadCustomTextureFromBase64Class.LoadCustomTextureFromBase64(savedimages.EmissionImage, "deathcardtemp_Emissive");

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting Head to Portrait.");
						__instance.head.sprite = GetCustomImageClass.GetCustomImage("deathcardtemp", Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits"));

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting EyeEmission to Emission.");
						__instance.eyesEmission.sprite = GetCustomImageClass.GetCustomImage("deathcardtemp_Emissive", Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits"));

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting Mouth to Empty (its in the portrait already).");
						__instance.mouth.sprite = empty;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting mouth local position back to Vector2.zero");
						__instance.mouth.transform.localPosition = Vector2.zero;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting Eyes to Empty (its in the portrait already).");
						__instance.eyes.sprite = empty;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting eyes local position back to Vector2.zero");
						__instance.eyes.transform.localPosition = Vector2.zero;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting EyeBlocker off (its in the portrait and emission already).");
						__instance.eyeBlocker.SetActive(false);

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Killing base game death card base.");
						__instance.head.transform.parent.Find("Body").gameObject.SetActive(false);

						return false;
					}
				}

				if (presets != null)
				{
					if (CheckConditions.Check(cardModificationInfo.nameReplacement, conditions, cardModificationInfo))
					{
						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Preset has been found, applying preset and saving the corralation.");

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting Head to Portrait.");
						__instance.head.sprite = GetCustomImageClass.GetCustomImage(presets.PortraitName.Replace(".png", ""), presets.PortraitPath);

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting EyeEmission to Emission.");
						__instance.eyesEmission.sprite = GetCustomImageClass.GetCustomImage(presets.EmissionName.Replace(".png", ""), presets.EmissionPath);

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting Mouth to Empty (its in the portrait already).");
						__instance.mouth.sprite = empty;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting mouth local position back to Vector2.zero");
						__instance.mouth.transform.localPosition = Vector2.zero;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting Eyes to Empty (its in the portrait already).");
						__instance.eyes.sprite = empty;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting eyes local position back to Vector2.zero");
						__instance.eyes.transform.localPosition = Vector2.zero;

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Setting EyeBlocker off (its in the portrait and emission already).");
						__instance.eyeBlocker.SetActive(false);

						Logger.Log("ApplyCardInfoPrepatch", "Info", $"Killing base game death card base.");
						__instance.head.transform.parent.Find("Body").gameObject.SetActive(false);

						WriteSaves.Write(cardModificationInfo, $"{Image.Load<Rgba32>(__instance.head.sprite.texture.EncodeToPNG()).ToBase64String(PngFormat.Instance)}", $"{Image.Load<Rgba32>(__instance.eyesEmission.sprite.texture.EncodeToPNG()).ToBase64String(PngFormat.Instance)}");
						LoadSaves.LoadLast();

						return false;
					}
				}
				Logger.Log("ApplyCardInfoPrepatch", "Info", $"Creating Randomized Portrait and Saving since No Preset was Found.");
				__instance.DisplayFace(cardModificationInfo.deathCardInfo.headType, cardModificationInfo.deathCardInfo.mouthIndex, cardModificationInfo.deathCardInfo.eyesIndex, cardModificationInfo.deathCardInfo.lostEye);

				Logger.Log("ApplyCardInfoPrepatch", "Info", $"Killing base game death card base.");
				__instance.head.transform.parent.Find("Body").gameObject.SetActive(false);

				WriteSaves.Write(cardModificationInfo, $"{Image.Load<Rgba32>(__instance.head.sprite.texture.EncodeToPNG()).ToBase64String(PngFormat.Instance)}", $"{Image.Load<Rgba32>(__instance.eyesEmission.sprite.texture.EncodeToPNG()).ToBase64String(PngFormat.Instance)}");
				LoadSaves.LoadLast();

				return false;
			}
			return true;
		}
		
		/// <summary>
		/// Patches Display Face, to handle the new logic of randomized portraits.
		/// </summary>
		/// <param name="headType">A unused reference to the current figurines head.</param>
		/// <param name="mouthIndex">A unused reference to the current mouth number.</param>
		/// <param name="eyesIndex">A unused reference to the current eye number.</param>
		/// <param name="lostEye">A unused reference to the current lost eye state</param>
		/// <param name="__instance">The base class that the patchs function comes from.</param>
		/// <returns>A displayed death card portrait applyed to the card info.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		[HarmonyPrefix, HarmonyPatch(typeof(DeathCardPortrait), nameof(DeathCardPortrait.DisplayFace))]
		public static bool DisplayFacePrepatch(ref CompositeFigurine.FigurineType headType, ref int mouthIndex, ref int eyesIndex, ref bool lostEye, DeathCardPortrait __instance)
		{
			if (BasicConfiguration.enableDeathcardReplacement.Value)
			{
				Logger.Log("DisplayFacePrepatch", "Info", $"Calling piece randomizer.");
				(List<Image<Rgba32>> peices, List<Image<Rgba32>> emissivepeices) = ChooseRandomPeices.PeiceSelection();

				string name = "deathcardtemp";
				Logger.Log("DisplayFacePrepatch", "Info", $"Calling piece compiler.");

				CompilePortrait.compile(peices, emissivepeices, name, lostEye);

				Logger.Log("DisplayFacePrepatch", "Info", $"Turning our images into Unity Sprites.");
				Sprite image = GetCustomImageClass.GetCustomImage(name, Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits"));
				Sprite emissiveImage = GetCustomImageClass.GetCustomImage(name + "_Emissive", Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits"));
				Sprite empty = GetCustomImageClass.GetCustomImage("Empty", Path.GetFullPath(TextureReplacer.ConfigPath + $"\\Deathcards\\RESERVED-Portraits"));

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting Head to Portrait.");
				__instance.head.sprite = image;

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting Mouth to Empty (its in the portrait already).");
				__instance.mouth.sprite = empty;

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting mouth local position back to Vector2.zero");
				__instance.mouth.transform.localPosition = Vector2.zero;

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting Eyes to Empty (its in the portrait already).");
				__instance.eyes.sprite = empty;

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting eyes local position back to Vector2.zero");
				__instance.eyes.transform.localPosition = Vector2.zero;

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting EyeEmission to Emission.");
				__instance.eyesEmission.sprite = emissiveImage;

				Logger.Log("DisplayFacePrepatch", "Info", $"Setting EyeBlocker off (its in the portrait and emission already).");
				__instance.eyeBlocker.SetActive(false);
				return false;
			}
			return true;
		}
	}
}