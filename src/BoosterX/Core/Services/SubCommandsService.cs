using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class SubCommandsService
{
	private readonly IRegistry5 _registry5;

	private readonly Func<bool> _factory;

	internal SubCommandsService()
		: this(new RegistryService(), () => LicenseStateStore.IsProActive())
	{
	}

	internal SubCommandsService(IRegistry5 registry5, Func<bool> selector)
	{
		_registry5 = registry5 ?? throw new ArgumentNullException("registry");
		_factory = selector ?? throw new ArgumentNullException("isLicenseValid");
	}

	internal void ApplyCoreController29(CoreController29 coreController29, string text, string text2)
	{
		ApplyCoreController292(coreController29);
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("The BoosterX menu text cannot be empty.", "boosterXMenuText");
		}
		if (string.IsNullOrWhiteSpace(text2))
		{
			throw new ArgumentException("The icon path cannot be empty.", "iconPath");
		}
		RunActionString(coreController29.GetText());
		CleanupResources();
		_registry5.CleanupResources(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\shell", RegistryView.Default);
		_registry5.ReadRegistryValue4(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", string.Empty, RegistryView.Default);
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "MUIVerb", text, RegistryValueKind.String, RegistryView.Default);
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "Icon", text2, RegistryValueKind.String, RegistryView.Default);
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "SubCommands", string.Empty, RegistryValueKind.String, RegistryView.Default);
		string text3 = FormatText(coreController29.GetText());
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "MUIVerb", coreController29.GetText2(), RegistryValueKind.String, RegistryView.Default);
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "Icon", coreController29.GetText3(), RegistryValueKind.String, RegistryView.Default);
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3 + "\\command", string.Empty, coreController29.GetText4(), RegistryValueKind.String, RegistryView.Default);
		_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "SortOrder", coreController29.GetNumber(), RegistryValueKind.DWord, RegistryView.Default);
	}

	internal IReadOnlyList<CoreController29> GetCoreController29()
	{
		CleanupResources();
		List<CoreController29> list = new List<CoreController29>();
		foreach (string item in _registry5.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\shell", RegistryView.Default))
		{
			string text = FormatText(item);
			CoreController29 coreController = new CoreController29();
			coreController.SetText(item);
			coreController.SetTextString(_registry5.ReadRegistryValue2(RegistryHive.CurrentUser, text, "MUIVerb", RegistryView.Default) as string);
			coreController.SetText2(_registry5.ReadRegistryValue2(RegistryHive.CurrentUser, text, "Icon", RegistryView.Default) as string);
			coreController.SetText3(_registry5.ReadRegistryValue2(RegistryHive.CurrentUser, text + "\\command", string.Empty, RegistryView.Default) as string);
			coreController.SetNumber((!(_registry5.ReadRegistryValue2(RegistryHive.CurrentUser, text, "SortOrder", RegistryView.Default) is int num)) ? CalculateValue(item) : num);
			CoreController29 coreController2 = coreController;
			ApplyCoreController292(coreController2);
			list.Add(coreController2);
		}
		return list;
	}

	internal void RunAction(bool enabled)
	{
		if (_registry5.IsValidRegistryHive(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", RegistryView.Default))
		{
			if (enabled)
			{
				_registry5.ReadRegistryValue4(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "LegacyDisable", RegistryView.Default);
			}
			else
			{
				_registry5.WriteRegistryValue(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "LegacyDisable", string.Empty, RegistryValueKind.String, RegistryView.Default);
			}
		}
	}

	private static int CalculateValue(string value)
	{
		return value switch
		{
			"PowerSchemeContextMenu" => 40, 
			"JunkCleanupContextMenu" => 30, 
			"RamCacheContextMenu" => 20, 
			"DualBootContextMenu" => 10, 
			_ => 0, 
		};
	}

	internal bool IsValidCoreController29(CoreController29 coreController29, string text, string text2)
	{
		ApplyCoreController292(coreController29);
		string text3 = FormatText(coreController29.GetText());
		if (Matches("Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "MUIVerb", text) && Matches("Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "Icon", text2) && Matches("Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "SubCommands", string.Empty) && Matches(text3, "MUIVerb", coreController29.GetText2()) && Matches(text3, "Icon", coreController29.GetText3()))
		{
			return Matches(text3 + "\\command", string.Empty, coreController29.GetText4());
		}
		return false;
	}

	internal bool Validate(string value)
	{
		RunAction2(value);
		_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, FormatText(value), RegistryView.Default);
		_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell\\" + value, RegistryView.Default);
		if (_registry5.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\shell", RegistryView.Default).Any() || _registry5.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell", RegistryView.Default).Any())
		{
			return false;
		}
		_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", RegistryView.Default);
		return true;
	}

	internal bool Validate2()
	{
		if (!_registry5.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\shell", RegistryView.Default).Any())
		{
			return _registry5.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell", RegistryView.Default).Any();
		}
		return true;
	}

	internal bool ValidateString(string value)
	{
		RunAction2(value);
		if (!_registry5.IsValidRegistryHive(RegistryHive.CurrentUser, FormatText(value), RegistryView.Default))
		{
			return _registry5.IsValidRegistryHive(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell\\" + value, RegistryView.Default);
		}
		return true;
	}

	internal void RunActionString(string value)
	{
		if (!ValidateString(value) && !_factory())
		{
			throw new InvalidOperationException("prorequired");
		}
	}

	private void CleanupResources()
	{
		if (!_registry5.IsValidRegistryHive(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell", RegistryView.Default))
		{
			return;
		}
		foreach (string item in _registry5.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell", RegistryView.Default))
		{
			string text = "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\shell\\" + item;
			if (!_registry5.IsValidRegistryHive(RegistryHive.CurrentUser, text, RegistryView.Default))
			{
				CleanupResourcesString("Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey\\Shell\\" + item, text);
			}
		}
		_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\ExtendedSubCommandsKey", RegistryView.Default);
	}

	private void CleanupResourcesString(string value, string text)
	{
		_registry5.CleanupResources(RegistryHive.CurrentUser, text, RegistryView.Default);
		foreach (NameModel3 value2 in _registry5.ReadRegistryValue(RegistryHive.CurrentUser, value, RegistryView.Default).Values)
		{
			_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text, value2.Name, value2.GetValue(), value2.GetRegistryValueKind(), RegistryView.Default);
		}
		foreach (string item in _registry5.ResolveString(RegistryHive.CurrentUser, value, RegistryView.Default))
		{
			CleanupResourcesString(value + "\\" + item, text + "\\" + item);
		}
	}

	private bool Matches(string value, string text, string text2)
	{
		return string.Equals(_registry5.ReadRegistryValue2(RegistryHive.CurrentUser, value, text, RegistryView.Default)?.ToString(), text2, StringComparison.Ordinal);
	}

	private static string FormatText(string value)
	{
		RunAction2(value);
		return "Software\\Classes\\DesktopBackground\\Shell\\BoosterX\\shell\\" + value;
	}

	private static void ApplyCoreController292(CoreController29 coreController29)
	{
		if (coreController29 == null)
		{
			throw new ArgumentNullException("registration");
		}
		RunAction2(coreController29.GetText());
		if (string.IsNullOrWhiteSpace(coreController29.GetText2()))
		{
			throw new ArgumentException("The menu text cannot be empty.", "registration");
		}
		if (string.IsNullOrWhiteSpace(coreController29.GetText3()))
		{
			throw new ArgumentException("The item icon path cannot be empty.", "registration");
		}
		if (string.IsNullOrWhiteSpace(coreController29.GetText4()))
		{
			throw new ArgumentException("The command cannot be empty.", "registration");
		}
	}

	private static void RunAction2(string value)
	{
		if (string.IsNullOrWhiteSpace(value) || value.IndexOfAny(new char[2] { '\\', '/' }) >= 0)
		{
			throw new ArgumentException("The owner id must be a single registry key name.", "value");
		}
	}
}
