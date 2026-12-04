using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class CryptoHelper5
{
	private sealed class AppItem
	{
		public StableIdModel App { get; set; }

		public List<KeyModel4> Sources { get; set; } = new List<KeyModel4>();

	}

	private static readonly string _name = DisabledDevicesService.Text19;

	public static void WriteFile(StableIdModelManager stableIdModelManager)
	{
		if (stableIdModelManager?.GetStableIdModel() != null && stableIdModelManager.GetList3().Count != 0)
		{
			try
			{
				Directory.CreateDirectory(_name);
				AppItem value = new AppItem
				{
					App = stableIdModelManager.GetStableIdModel(),
					Sources = stableIdModelManager.GetList3().Select(ResolveKeyModel4).ToList()
				};
				File.WriteAllText(ComputeHash(stableIdModelManager.GetStableIdModel().StableId), JsonConvert.FormatText13(value, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[BackgroundActivityDisabledStore] Failed to save " + stableIdModelManager.GetStableIdModel().StableId, exception);
			}
		}
	}

	public static void DeletePath(string value)
	{
		try
		{
			string path = ComputeHash(value);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundActivityDisabledStore] Failed to delete " + value, exception);
		}
	}

	public static IReadOnlyList<StableIdModelManager> ReadFile()
	{
		List<StableIdModelManager> list = new List<StableIdModelManager>();
		if (!Directory.Exists(_name))
		{
			return list;
		}
		foreach (string item in Directory.EnumerateFiles(_name, "*.json", SearchOption.TopDirectoryOnly))
		{
			try
			{
				AppItem appItem = JsonConvert.DeserializeObject<AppItem>(File.ReadAllText(item, Encoding.UTF8));
				if (appItem?.App != null && !string.IsNullOrWhiteSpace(appItem.App.StableId) && appItem.Sources.Count != 0)
				{
					StableIdModelManager stableIdModelManager = new StableIdModelManager();
					stableIdModelManager.SetStableIdModel(appItem.App);
					stableIdModelManager.SetFlag(enabled: true);
					StableIdModelManager stableIdModelManager2 = stableIdModelManager;
					stableIdModelManager2.GetList3().AddRange(appItem.Sources.Select(ResolveKeyModel4));
					list.Add(stableIdModelManager2);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[BackgroundActivityDisabledStore] Failed to load " + item, exception);
			}
		}
		return list;
	}

	private static KeyModel4 ResolveKeyModel4(KeyModel4 keyModel4)
	{
		return new KeyModel4
		{
			Key = keyModel4.Key,
			Name = keyModel4.Name,
			Path = keyModel4.Path,
			Runs = keyModel4.Runs,
			CleanLaunchPath = keyModel4.CleanLaunchPath,
			IsEnabled = false,
			Type = keyModel4.Type
		};
	}

	private static string ComputeHash(string value)
	{
		string s = value ?? string.Empty;
		using SHA256 sHA = SHA256.Create();
		string text = string.Concat(sHA.ComputeHash(Encoding.UTF8.GetBytes(s)).Select((byte data3) => data3.ToString("x2")));
		return Path.Combine(_name, text + ".json");
	}
}
