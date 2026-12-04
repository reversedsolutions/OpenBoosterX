using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using PIManagerX;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class SystemManagerService
{
	private static readonly HashSet<string> __set = new HashSet<string>(SteamLauncherOptionsCatalog.GetMaterialIconKindManager2().SelectMany((MaterialIconKindManager2 materialIconKi3) => materialIconKi3.GetString()), StringComparer.OrdinalIgnoreCase);

	private static readonly Regex _regex = new Regex("^[A-Za-z][A-Za-z0-9_-]{1,31}$");

	internal CoreController27 ResolveCoreController27(string value)
	{
		string text = value?.Trim();
		if (!string.IsNullOrWhiteSpace(text) && text.Length <= 80 && FileUtilsService.MatchPattern(text))
		{
			return CoreController27.GetInstance();
		}
		return CoreController27.Create("SteamLauncherInvalidName", null);
	}

	internal CoreController27 MatchPattern(string value)
	{
		string text;
		if (value != null)
		{
			text = value.Trim();
			if (text != null)
			{
				goto IL_0015;
			}
		}
		text = string.Empty;
		goto IL_0015;
		IL_0015:
		string text2 = text;
		if (text2.Length <= 512 && !text2.Any(char.IsControl))
		{
			if (!IsWhitespace(text2, out var items))
			{
				return CoreController27.Create("SteamLauncherUnterminatedQuote", null);
			}
			int num = 0;
			string text3;
			while (true)
			{
				if (num < items.Count)
				{
					text3 = items[num];
					if (!__set.Contains(text3))
					{
						if (!string.Equals(text3, "-language", StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						if (++num >= items.Count || !_regex.IsMatch(items[num]))
						{
							return CoreController27.Create("SteamLauncherInvalidLanguage", null);
						}
					}
					num++;
					continue;
				}
				return CoreController27.GetInstance();
			}
			return CoreController27.Create("SteamLauncherUnknownArgument", text3);
		}
		return CoreController27.Create("SteamLauncherInvalidArguments", null);
	}

	internal CoreController35 ResolveCoreController35(Int64Handler2 int64Handler2, string text, string text2)
	{
		if (int64Handler2 == null || !int64Handler2.Validate())
		{
			return CreateCoreController35("SteamOptimizationNotFound", null);
		}
		CoreController27 coreController = ResolveCoreController27(text);
		if (!coreController.GetFlag())
		{
			return CreateCoreController35(coreController.GetText(), coreController.GetText2());
		}
		CoreController27 coreController2 = MatchPattern(text2);
		if (!coreController2.GetFlag())
		{
			return CreateCoreController35(coreController2.GetText(), coreController2.GetText2());
		}
		string text3 = DisabledDevicesService.Text;
		if (!Directory.Exists(text3))
		{
			return CreateCoreController35("SteamLauncherDesktopUnavailable", null);
		}
		string text4 = FormatText(text3, text.Trim());
		object obj = null;
		try
		{
			obj = new PManagerX.ShellLink();
			PManagerX.IShellLink obj2 = (PManagerX.IShellLink)obj;
			obj2.SetPath(int64Handler2.GetText2());
			string text5;
			if (text2 != null)
			{
				text5 = text2.Trim();
				if (text5 != null)
				{
					goto IL_00bb;
				}
			}
			text5 = string.Empty;
			goto IL_00bb;
			IL_00bb:
			obj2.SetArguments(text5);
			obj2.SetWorkingDirectory(int64Handler2.GetText());
			obj2.SetIconLocation(int64Handler2.GetText2(), 0);
			obj2.SetDescription(Path.GetFileNameWithoutExtension(text4));
			((PManagerX.IPersistFile)obj).Save(text4, fRemember: true);
			CoreController35 coreController3;
			if (!File.Exists(text4))
			{
				coreController3 = CreateCoreController35("SteamLauncherCreateFailed", null);
			}
			else
			{
				coreController3 = new CoreController35();
				coreController3.SetFlag(enabled: true);
				coreController3.SetText(text4);
			}
			return coreController3;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Steam launcher shortcut creation failed.", exception);
			return CreateCoreController35("SteamLauncherCreateFailed", null);
		}
		finally
		{
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.FinalReleaseComObject(obj);
			}
		}
	}

	private static CoreController35 CreateCoreController35(string value, string text)
	{
		CoreController35 coreController = new CoreController35();
		coreController.SetTextString(value);
		coreController.SetText2(text);
		return coreController;
	}

	private static string FormatText(string value, string text)
	{
		string text2 = Path.Combine(value, text + ".lnk");
		int num = 1;
		while (File.Exists(text2))
		{
			text2 = Path.Combine(value, $"{text} {num}.lnk");
			num++;
		}
		return text2;
	}

	private static bool IsWhitespace(string value, out List<string> items)
	{
		items = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (char c in value)
		{
			if (c == '"')
			{
				flag = !flag;
			}
			else if (!flag && char.IsWhiteSpace(c))
			{
				ResetState(items, stringBuilder);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		if (flag)
		{
			return false;
		}
		ResetState(items, stringBuilder);
		return true;
	}

	private static void ResetState(ICollection<string> items, StringBuilder builder)
	{
		if (builder.Length != 0)
		{
			items.Add(builder.ToString());
			builder.Clear();
		}
	}
}
