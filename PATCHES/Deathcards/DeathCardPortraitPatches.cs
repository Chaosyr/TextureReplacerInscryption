using DiskCardGame;
using HarmonyLib;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Collections.Generic;
using System.IO;
using TextureReplacer.Utility.Deathcards;
using TextureReplacer.Utility.Deathcards.Presets;
using TextureReplacer.Utility.Deathcards.Presets.Objects;
using TextureReplacer.Utility.Images;
using UnityEngine;

namespace TextureReplacer.PATCHES.Deathcards
{
	[HarmonyPatch]
	public class DeathCardPortraitPatches
	{
		[HarmonyPrefix, HarmonyPatch(typeof(DeathCardPortrait), nameof(DeathCardPortrait.ApplyCardInfo))]
		public static bool ApplyCardInfoPrepatch(ref CardInfo card, DeathCardPortrait __instance)
		{
			CardModificationInfo cardModificationInfo = card.Mods.Find((CardModificationInfo x) => x.deathCardInfo != null);
			if (cardModificationInfo != null)
			{
				__instance.DisplayFace(cardModificationInfo.deathCardInfo.headType, cardModificationInfo.deathCardInfo.mouthIndex, cardModificationInfo.deathCardInfo.eyesIndex, cardModificationInfo.deathCardInfo.lostEye);
				__instance.head.transform.parent.Find("Body").gameObject.SetActive(false);
				foreach (string name in LoadPresets.presetNames)
				{
					Conditions conditions = LoadPresets.conditionals[name];
					Presets presets = LoadPresets.presetals[name];
					if (CheckConditions.Check(name, conditions, card, cardModificationInfo) == true)
					{
						__instance.head.sprite = GetCustomImageClass.GetCustomImage(presets.PortraitName.Replace(".png", ""), presets.PortraitPath);
						__instance.eyesEmission.sprite = GetCustomImageClass.GetCustomImage(presets.EmissionName.Replace(".png", ""), presets.EmissionPath);
						break;
					}
				}
			}
			return false;
		}
		
		[HarmonyPrefix, HarmonyPatch(typeof(DeathCardPortrait), nameof(DeathCardPortrait.DisplayFace))]
		public static bool DisplayFacePrepatch(ref CompositeFigurine.FigurineType headType, ref int mouthIndex, ref int eyesIndex, ref bool lostEye, DeathCardPortrait __instance)
		{
			(List<Image<Rgba32>> peices, List<Image<Rgba32>> emissivepeices, List<Image<Rgba32>> emissivepeicesnoright) = ChooseRandomPeices.PeiceSelection();
			string name = "deathcardtemp";
			CompilePortrait.compile(peices, emissivepeices, emissivepeicesnoright, name, lostEye);
			Sprite image = GetCustomImageClass.GetCustomImage(name, Path.GetFullPath(TextureReplacer.DLLPath + $"\\Deathcards\\RESERVED-Portraits"));
			Sprite emissiveImage = GetCustomImageClass.GetCustomImage(name+"_Emissive", Path.GetFullPath(TextureReplacer.DLLPath + $"\\Deathcards\\RESERVED-Portraits"));
			Sprite empty = GetCustomImageClass.GetCustomImage("Empty", Path.GetFullPath(TextureReplacer.DLLPath + $"\\Deathcards\\RESERVED-Portraits"));
			__instance.head.sprite = image;
			__instance.mouth.sprite = empty;
			__instance.mouth.transform.localPosition = Vector2.zero;
			__instance.eyes.sprite = empty;
			__instance.eyes.transform.localPosition = Vector2.zero;
			__instance.eyesEmission.sprite = emissiveImage;
			__instance.eyeBlocker.SetActive(false);
			return false;
		}
	}
}