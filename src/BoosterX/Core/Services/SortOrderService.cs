using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class SortOrderService
{
	private readonly IRegistry5 _registry5;

	private readonly IPowershell _powershell;

	private readonly Func<bool> _factory;

	private readonly Func<bool> _factory2;

	internal SortOrderService()
		: this(new RegistryService(), new PowershellService(), () => WmiQueryHelper7.ReadRegistryValue() >= 22000, () => LicenseStateStore.IsProActive())
	{
	}

	internal SortOrderService(IRegistry5 registry5, IPowershell powershell, Func<bool> selector, Func<bool> selector2)
	{
		_registry5 = registry5 ?? throw new ArgumentNullException("registry");
		_powershell = powershell ?? throw new ArgumentNullException("deployment");
		_factory = selector ?? throw new ArgumentNullException("isWindows11");
		_factory2 = selector2 ?? throw new ArgumentNullException("isLicenseValid");
	}

	internal void AddEntry()
	{
		SubCommandsService subCommandsService = new SubCommandsService(_registry5, _factory2);
		try
		{
			if (!subCommandsService.Validate2())
			{
				ApplySubCommandsService(subCommandsService);
				if (_registry5.IsValidRegistryHive(RegistryHive.CurrentUser, "Software\\BoosterX\\ShellExtension", RegistryView.Default))
				{
					_powershell.RunAction();
					_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, "Software\\BoosterX\\ShellExtension", RegistryView.Default);
				}
				return;
			}
			if (!_factory())
			{
				ApplySubCommandsService(subCommandsService);
				return;
			}
			IReadOnlyList<CoreController29> coreController = subCommandsService.GetCoreController29();
			string text = _registry5.ReadRegistryValue2(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "MUIVerb", RegistryView.Default) as string;
			string text2 = _registry5.ReadRegistryValue2(RegistryHive.CurrentUser, "Software\\Classes\\DesktopBackground\\Shell\\BoosterX", "Icon", RegistryView.Default) as string;
			foreach (CoreController29 item in coreController)
			{
				ApplyCoreController29(item, text, text2);
			}
			if (!_powershell.Validate())
			{
				ApplySubCommandsService(subCommandsService);
				if (!_factory2())
				{
					return;
				}
				_powershell.EnsureDirectory();
			}
			subCommandsService.RunAction(enabled: false);
			_registry5.WriteRegistryValue(RegistryHive.CurrentUser, "Software\\BoosterX\\ShellExtension", "Title", text, RegistryValueKind.String, RegistryView.Default);
			_registry5.WriteRegistryValue(RegistryHive.CurrentUser, "Software\\BoosterX\\ShellExtension", "Icon", text2, RegistryValueKind.String, RegistryView.Default);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (CoreController29 item2 in coreController)
			{
				string text3 = FormatText(item2.GetText());
				hashSet.Add(item2.GetText());
				_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "Title", item2.GetText2(), RegistryValueKind.String, RegistryView.Default);
				_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "Icon", item2.GetText3(), RegistryValueKind.String, RegistryView.Default);
				_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "Command", item2.GetText4(), RegistryValueKind.String, RegistryView.Default);
				_registry5.WriteRegistryValue(RegistryHive.CurrentUser, text3, "SortOrder", item2.GetNumber(), RegistryValueKind.DWord, RegistryView.Default);
			}
			foreach (string item3 in _registry5.ResolveString(RegistryHive.CurrentUser, "Software\\BoosterX\\ShellExtension\\Commands", RegistryView.Default))
			{
				if (!hashSet.Contains(item3))
				{
					_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, FormatText(item3), RegistryView.Default);
				}
			}
		}
		catch (Exception ex)
		{
			try
			{
				ApplySubCommandsService(subCommandsService);
			}
			catch (Exception ex2)
			{
				throw new AggregateException(ex, ex2);
			}
			throw;
		}
	}

	private void ApplySubCommandsService(SubCommandsService subCommandsService)
	{
		_registry5.ReadRegistryValue5(RegistryHive.CurrentUser, "Software\\BoosterX\\ShellExtension\\Commands", RegistryView.Default);
		subCommandsService.RunAction(enabled: true);
	}

	internal bool Validate()
	{
		if (_factory())
		{
			return _powershell.Validate();
		}
		return true;
	}

	private static string FormatText(string value)
	{
		RunAction(value);
		return "Software\\BoosterX\\ShellExtension\\Commands\\" + value;
	}

	private static void ApplyCoreController29(CoreController29 coreController29, string text, string text2)
	{
		if (coreController29 == null)
		{
			throw new ArgumentNullException("registration");
		}
		RunAction(coreController29.GetText());
		if (!string.IsNullOrWhiteSpace(coreController29.GetText2()) && !string.IsNullOrWhiteSpace(coreController29.GetText3()) && !string.IsNullOrWhiteSpace(coreController29.GetText4()))
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new ArgumentException("The BoosterX menu text cannot be empty.", "boosterXMenuText");
			}
			if (string.IsNullOrWhiteSpace(text2))
			{
				throw new ArgumentException("The BoosterX icon path cannot be empty.", "iconPath");
			}
			return;
		}
		throw new ArgumentException("The Windows 11 context-menu registration is incomplete.", "registration");
	}

	private static void RunAction(string value)
	{
		if (string.IsNullOrWhiteSpace(value) || value.IndexOfAny(new char[2] { '\\', '/' }) >= 0)
		{
			throw new ArgumentException("The owner id must be a single registry key name.", "value");
		}
	}
}
