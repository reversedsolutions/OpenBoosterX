using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ProcessService2 : NameModel16
{
	protected override void DeletePath(object value)
	{
		if (!(value is DisplayNameModel displayNameModel))
		{
			return;
		}
		if (BackgroundProcessSafetyHelper.IsValidStableIdModelManager(displayNameModel.GetStableIdModelManager()))
		{
			throw new InvalidOperationException("[BackgroundProcessAppUninstallTweak] Refusing to uninstall a group with protected or unverifiable targets");
		}
		foreach (string item in displayNameModel.GetList3() ?? new List<string>())
		{
			BackgroundProcessSafetyHelper.RunAction(item);
		}
		if ((displayNameModel.GetList2() ?? new List<KeyModel4>()).Any(BackgroundProcessSafetyHelper.IsValidKeyModel4))
		{
			throw new InvalidOperationException("[BackgroundProcessAppUninstallTweak] Refusing to delete protected startup sources");
		}
		foreach (DisplayNameModel7 item2 in (displayNameModel.GetList() ?? new List<DisplayNameModel7>()).Where((DisplayNameModel7 displayNameMod3) => displayNameMod3 != null).OrderBy((DisplayNameModel7 displayNameMod4) => (displayNameMod4.Source != RegistryMode.Uwp) ? 1 : 0))
		{
			RunAction2(LocalizationService.GetString("Deleting") + " " + item2.DisplayName, (ProcessOption)0);
			if (item2.Source == RegistryMode.Uwp)
			{
				ApplyDisplayNameModel7(item2);
			}
			else
			{
				LaunchProcess(item2);
			}
		}
		if (displayNameModel.GetFlag() && AppSettings.Stored.GetTweakerMode().GetValueOrDefault() && LicenseStateStore.IsProActive())
		{
			CleanupResources(displayNameModel.GetList2());
			CleanupResourcesString(displayNameModel.GetList3());
		}
	}

	private void CleanupResources(IEnumerable<KeyModel4> items)
	{
		foreach (KeyModel4 item in (items ?? Enumerable.Empty<KeyModel4>()).Where((KeyModel4 keyModel45) => keyModel45 != null && keyModel45.Type != FileMode.Service).GroupBy((KeyModel4 keyModel46) => keyModel46.Key, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, KeyModel4> grouping7) => grouping7.First()))
		{
			AutorunsTweakService autorunsTweakService = new AutorunsTweakService(new AutorunVMService
			{
				Type = item.Type,
				Name = item.Name,
				ARPath = item.Path,
				Runs = item.Runs,
				Description = item.Name
			}, flag: true);
			autorunsTweakService.SetString(RunActionString);
			autorunsTweakService?.RunAction("Delete");
		}
	}

	private void CleanupResourcesString(IEnumerable<string> items)
	{
		foreach (string item in (items ?? Enumerable.Empty<string>()).Where((string value8) => !string.IsNullOrWhiteSpace(value8)).Distinct(StringComparer.OrdinalIgnoreCase))
		{
			BackgroundServiceDeleteTweakService backgroundServiceDeleteTweakService = new BackgroundServiceDeleteTweakService();
			backgroundServiceDeleteTweakService.SetString(RunAction4);
			backgroundServiceDeleteTweakService?.RunAction(item);
		}
	}

	private static void LaunchProcess(DisplayNameModel7 displayNameModel7)
	{
		CoreController22 coreController = CoreController22Helper.ResolveCoreController22(displayNameModel7.Command);
		if (coreController == null)
		{
			return;
		}
		if (coreController.GetFlag())
		{
			ProcessUtilsHelper.LaunchProcess3(coreController.GetText());
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = coreController.GetText(),
				Arguments = coreController.GetText2(),
				UseShellExecute = true,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Normal
			})?.WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcessAppUninstallTweak] Failed to start parsed uninstall command, falling back to cmd", exception);
			ProcessUtilsHelper.LaunchProcess3(displayNameModel7.Command);
		}
	}

	private static void ApplyDisplayNameModel7(DisplayNameModel7 displayNameModel7)
	{
		if (!string.IsNullOrWhiteSpace(displayNameModel7.GetText()))
		{
			string text = displayNameModel7.GetText().Replace("'", "''");
			ProcessUtilsHelper.LaunchProcess10("-NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxPackage -Name '" + text + "' | Remove-AppxPackage -ErrorAction SilentlyContinue\"");
		}
	}

	private void RunActionString(string value, ProcessOption processOption)
	{
		RunAction2(value, processOption);
	}

	private void RunAction4(string value, ProcessOption processOption)
	{
		RunAction2(value, processOption);
	}
}
