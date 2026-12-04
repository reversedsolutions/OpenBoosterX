using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.ExpApplying;
using BoosterX.Modules.PcBenchmark.Optimizationflow;

namespace BoosterX.Core;

internal static class OptimizationStartHelper
{
	public static void RunAction()
	{
		NavigateToPreoptimizationbenchmarkPageAsync().ApplyTask(flag: false);
	}

	public static Task NavigateToPreoptimizationbenchmarkPageAsync()
	{
		if (Validate())
		{
			return NavigationService.GetInstance().NavigateAsync<PreoptimizationbenchmarkPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		}
		return NavigateToExpApplyingPageAsync();
	}

	public static void RunAction2()
	{
		StateModel3.RunAction2();
		RunAction3();
	}

	public static void RunActionString(string value)
	{
		StateModel3.RunAction(value);
		RunAction3();
	}

	internal static bool Validate()
	{
		if (StateModel3.State != 0)
		{
			return false;
		}
		if (StartedOptimizationModel.AppliedOptimization)
		{
			return false;
		}
		return !Validate2();
	}

	private static bool Validate2()
	{
		try
		{
			return Directory.Exists(DisabledDevicesService.Text20) && Directory.EnumerateFiles(DisabledDevicesService.Text20, "*.buxz").Any();
		}
		catch (IOException exception)
		{
			AppLogger.WarnString("[OptimizationStart] Failed to inspect existing backup profiles.", exception);
			return false;
		}
		catch (UnauthorizedAccessException exception2)
		{
			AppLogger.WarnString("[OptimizationStart] Access to backup profiles was denied.", exception2);
			return false;
		}
	}

	private static void RunAction3()
	{
		NavigateToExpApplyingPageAsync().ApplyTask(flag: false);
	}

	private static Task NavigateToExpApplyingPageAsync()
	{
		StartedOptimizationModel.RunAction2();
		BackEndService.IsEnabled = true;
		return NavigationService.GetInstance().NavigateAsync<ExpApplyingPage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}
}
