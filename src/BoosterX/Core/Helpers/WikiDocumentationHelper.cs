using System;
using System.Diagnostics;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class WikiDocumentationHelper
{
	private static readonly Lazy<JObject> _lazy = new Lazy<JObject>(() => JObject.CreateString(CoreItem45.FormatText("BoosterX.Resources.Data.WikiLinks.json") ?? throw new InvalidOperationException("Wiki link catalog is missing.")));

	internal static string FormatText(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return (string)_lazy.Value["Tweaks"]?[value];
		}
		return null;
	}

	internal static bool Validate(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return _lazy.Value["Articles"]?[value] != null;
		}
		return false;
	}

	internal static string FormatTextString(string value, string text)
	{
		if (!Validate(value))
		{
			return null;
		}
		string text2 = (text ?? string.Empty).Replace('_', '-').ToLowerInvariant();
		string[] source = ((string)_lazy.Value["Articles"][value]).Split(',');
		string text3 = (source.Contains(text2) ? text2 : text2.Split('-')[0]);
		if (!source.Contains(text3))
		{
			text3 = "ru";
		}
		return "https://wiki.boosterx.org/" + text3 + "/" + value + "/";
	}

	internal static void LaunchProcess(string value)
	{
		try
		{
			string text = FormatTextString(value, LocalizationService.GetString("CurrentLocalization"));
			if (text != null)
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				})?.Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[WikiDocumentation] Failed to open documentation", exception);
		}
	}
}
