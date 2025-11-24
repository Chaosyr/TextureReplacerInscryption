using BepInEx.Configuration;
using System;

namespace TextureReplacer.Utility.Reloading
{
	public class ReloadClass
	{
		/// <summary>
		/// Initializes config values to the associated reload methods.
		/// </summary>
		/// <param name="reloader">The Reloader to utilize for Reloading.</param>
		/// <param name="configs">The entries to associate with the Reloader</param>
		/// <returns>The passed in configs associated with the passed in reloader</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
		public static void Initialize<T>(EventHandler reloader, params ConfigEntry<T>[] configs)
		{
			foreach (var config in configs)
			{
				config.SettingChanged += reloader;
			}
		}
	}
}