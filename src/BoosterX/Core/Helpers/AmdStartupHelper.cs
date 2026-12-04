using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal static class AmdStartupHelper
{
	internal static bool Matches(string[] values)
	{
		if (values != null && values.Length == 1)
		{
			return string.Equals(values[0], "-AmdStartupApply", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static AmdStartupService3 ResolveAmdStartupService3(IAmdStartup amdStartup, Func<BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel, IReadOnlyDictionary<AmdPboControl, int>, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4>> selector, StartupProfileService startupProfileService, FirmwareIntentService firmwareIntentService, Func<string> selector2, ExceptionHandler exceptionHandler)
	{
		if (startupProfileService == null)
		{
			startupProfileService = new StartupProfileService();
		}
		return new AmdStartupService3(amdStartup, new AmdStartupSnapshot(startupProfileService.GetText2()), new VersionModelHandler(startupProfileService.GetText3()), startupProfileService, firmwareIntentService ?? FirmwareIntentService.Create(), selector ?? new Func<BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel, IReadOnlyDictionary<AmdPboControl, int>, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4>>(new AmdPboRuntimeService2(null, null, null, null, null, null, AmdRuntimeHelper.IsValidCpuNameModel).ResolveReasonModel4Async2), selector2, exceptionHandler, AmdCoSessionService.ResolveGuidManagerAsyncCpuNameModel);
	}

	internal static async Task<DisabledModeManager> ResolveDisabledModeManagerAsync(CancellationToken cancellationToken)
	{
		try
		{
			BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel = await Task.Run(() => new AmdCompatibilityService().ResolveCpuNameModel(cancellationToken), cancellationToken);
			NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = await Task.Run((Func<NormalizedCoreIndexModelManager>)AmdTopologyHelper.GetNormalizedCoreIndexModelManager, cancellationToken);
			DateTimeManager dateTimeManager = WmiQueryHelper6.ResolveDateTimeManager(null, null, null, null);
			string text = GetText();
			ExecutablePathModel4 executablePathModel = new ExecutablePathModel4();
			executablePathModel.SetCpuNameModel(cpuNameModel);
			executablePathModel.SetNormalizedCoreIndexModelManager(normalizedCoreIndexModelManager);
			executablePathModel.SetDateTimeManager(dateTimeManager);
			executablePathModel.ExecutablePath = text;
			executablePathModel.SetText(string.IsNullOrWhiteSpace(text) ? null : Path.GetDirectoryName(text));
			ExecutablePathModel4 executablePathModel2 = executablePathModel;
			DisabledModeManager disabledModeManager = await ResolveAmdStartupService3(null, null, null, null, null, ExceptionHandler._exceptionHandler).RunSynchronizedAsync(executablePathModel2, cancellationToken);
			ExceptionHandler exceptionHandler = ExceptionHandler._exceptionHandler;
			string[] obj = new string[5] { "[AmdStartup] logon apply finished; outcome=", null, null, null, null };
			object obj2;
			if (disabledModeManager != null)
			{
				obj2 = disabledModeManager.GetDisabledMode3().ToString();
				if (obj2 != null)
				{
					goto IL_0247;
				}
			}
			obj2 = "unknown";
			goto IL_0247;
			IL_0247:
			obj[1] = (string)obj2;
			obj[2] = "; ";
			object obj3;
			if (disabledModeManager != null)
			{
				obj3 = disabledModeManager.GetText();
				if (obj3 != null)
				{
					goto IL_026c;
				}
			}
			obj3 = "-";
			goto IL_026c;
			IL_026c:
			obj[3] = $"reason={obj3}; attempted={disabledModeManager?.GetFlag() ?? false}; ";
			obj[4] = $"hardware_writes={AmdRuntimeSessionSummaryHelper.CalculateValue()}";
			exceptionHandler.RunAction(string.Concat(obj));
			return disabledModeManager;
		}
		catch (OperationCanceledException)
		{
			ExceptionHandler._exceptionHandler.RunActionString("[AmdStartup] logon apply cancelled; inspect durable journals; hardware_writes=unknown", null);
			return null;
		}
		catch (Exception exception)
		{
			ExceptionHandler._exceptionHandler.RunActionString("[AmdStartup] logon apply composition failed; inspect durable journals; hardware_writes=unknown", exception);
			return null;
		}
	}

	private static string GetText()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			return process.MainModule?.FileName;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
