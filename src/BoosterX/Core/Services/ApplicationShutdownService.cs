using System;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.PcBenchmark;

namespace BoosterX.Core;

internal sealed class ApplicationShutdownService
{
	private static readonly object _syncRoot = new object();

	private static bool _isEnabled;

	internal static bool Validate()
	{
		lock (_syncRoot)
		{
			return _isEnabled;
		}
	}

	public static void RunAction()
	{
		lock (_syncRoot)
		{
			if (_isEnabled)
			{
				return;
			}
			_isEnabled = true;
		}
		Application current = Application.Current;
		if (current != null && (current.Dispatcher?.CheckAccess()).GetValueOrDefault() && !Application.Current.Dispatcher.HasShutdownStarted)
		{
			UpdateAsync();
			return;
		}
		CleanupResources();
		RunAction2();
	}

	private static async Task UpdateAsync()
	{
		await Task.Run((Action)CleanupResources);
		RunAction2();
	}

	private static void CleanupResources()
	{
		if (!BoosterX.Modules.PcBenchmark.PcBenchmarkService2.IsValidTimeSpan(TimeSpan.FromSeconds(18.0)))
		{
			AppLogger.Warn("[ApplicationUtils] PC Benchmark X did not stop in time; shutdown continues after the bounded wait.");
		}
		AmdCurrentStateService.RunAction4();
		try
		{
			using (AmdOperationHelper.RunSynchronizedTimeSpan(TimeSpan.FromSeconds(5.0)))
			{
				if (LibreHardwareService.CancelOperationTimeSpan(TimeSpan.FromSeconds(5.0)))
				{
					LibreHardwareService.Close();
				}
				else
				{
					AppLogger.Warn("[ApplicationUtils] LibreHardware monitoring did not stop in time; close was skipped to avoid a Close/Open race.");
				}
			}
		}
		catch (TimeoutException exception)
		{
			AppLogger.WarnString("[ApplicationUtils] Active AMD PBO operation did not stop in time; hardware close was skipped.", exception);
		}
		try
		{
			BoostingFPSService.CleanupResources2();
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("Failed to dispose DiscordRPC", exception2);
		}
		try
		{
			RunAction3();
		}
		catch (Exception exception3)
		{
			AppLogger.WarnString("[ApplicationUtils] Failed to clean up temporary files on shutdown", exception3);
		}
	}

	private static void RunAction2()
	{
		try
		{
			VisualUtils.GoDark(NavigationService.GetInstance().GetMainWindow())?.Wait(500);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to apply dark mode on shutdown", exception);
		}
		try
		{
			Application.Current.Shutdown();
		}
		catch
		{
			Environment.Exit(0);
		}
	}

	public static void RunAction3()
	{
		ProcessUtilsHelper.LaunchProcess6("sc stop inpoutx64 & sc delete inpoutx64");
		ProcessUtilsHelper.LaunchProcess6("del /f /q \"" + DisabledDevicesService.Text11 + "\\*\"");
	}
}
