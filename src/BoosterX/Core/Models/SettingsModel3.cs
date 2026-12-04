using System;
using System.Collections.Generic;
using System.Text.Json;

namespace BoosterX.Core;

internal static class SettingsModel3
{
	internal sealed class ProfileNameItem
	{
		public string ProfileName { get; set; }

		public List<SettingIdItem> Settings { get; set; } = new List<SettingIdItem>();

	}

	internal sealed class SettingIdItem
	{
		public uint SettingId { get; set; }

		public string SettingName { get; set; }

		public string GroupName { get; set; }

		public string ValueText { get; set; }
	}

	private static readonly object _syncRoot = new object();

	private static IReadOnlyList<SettingIdItem> _list = Array.Empty<SettingIdItem>();

	internal static string _text = "{\"ProfileName\":\"Base Profile\",\"Settings\":[{\"SettingId\":276652957,\"SettingName\":\"Antialiasing - Gamma Correction\",\"GroupName\":\"Antialiasing\",\"ValueText\":\"Off\"},{\"SettingId\":276757595,\"SettingName\":\"Antialiasing (MSAA) - Mode\",\"GroupName\":\"Antialiasing\",\"ValueText\":\"Override any application setting\"},{\"SettingId\":282555346,\"SettingName\":\"Antialiasing (MSAA) - Setting\",\"GroupName\":\"Antialiasing\",\"ValueText\":\"Application-controlled / Off\"},{\"SettingId\":1343646814,\"SettingName\":\"CUDA - Force P2 State\",\"GroupName\":\"Common\",\"ValueText\":\"Off\"},{\"SettingId\":274197361,\"SettingName\":\"Power Management - Mode\",\"GroupName\":\"Common\",\"ValueText\":\"Prefer maximum performance\"},{\"SettingId\":8102046,\"SettingName\":\"Maximum Pre-Rendered Frames\",\"GroupName\":\"Sync and Refresh\",\"ValueText\":\"1\"},{\"SettingId\":6600001,\"SettingName\":\"Prefered Refreshrate\",\"GroupName\":\"Sync and Refresh\",\"ValueText\":\"Highest available\"},{\"SettingId\":390467,\"SettingName\":\"Ultra Low Latency - CPL State\",\"GroupName\":\"Sync and Refresh\",\"ValueText\":\"On\"},{\"SettingId\":277041152,\"SettingName\":\"Ultra Low Latency - Enabled\",\"GroupName\":\"Sync and Refresh\",\"ValueText\":\"Off\"},{\"SettingId\":15151633,\"SettingName\":\"Anisotropic Filter - Sample Optimization\",\"GroupName\":\"Texture Filtering\",\"ValueText\":\"On\"},{\"SettingId\":13510289,\"SettingName\":\"Texture Filtering - Quality\",\"GroupName\":\"Texture Filtering\",\"ValueText\":\"High performance\"},{\"SettingId\":3066610,\"SettingName\":\"Texture Filtering - Trilinear Optimization\",\"GroupName\":\"Texture Filtering\",\"ValueText\":\"On ( will be ignored if using high quality )\"}]}";

	public static IReadOnlyList<SettingIdItem> Settings
	{
		get
		{
			if (_list.Count == 0)
			{
				RunAction();
			}
			lock (_syncRoot)
			{
				return _list;
			}
		}
	}

	public static void RunAction()
	{
		try
		{
			ProfileNameItem profileNameItem = JsonSerializer.Deserialize<ProfileNameItem>(_text);
			if (profileNameItem?.Settings == null)
			{
				return;
			}
			lock (_syncRoot)
			{
				_list = profileNameItem.Settings;
			}
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
	}
}
