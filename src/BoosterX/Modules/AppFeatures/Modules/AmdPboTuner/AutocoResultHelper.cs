using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AutocoResultHelper
{
	internal static AmdCoSessionService ResolveAmdCoSessionService(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		if (nameModel == null)
		{
			nameModel = NameModelHelper.GetNameModel();
		}
		BoosterX.Modules.Common.Utils.Hardware.DateTimeManager dateTimeManager = (AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input1, null).First((CSummitCPUModeManager cSummitCPUMode25) => cSummitCPUMode25.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore).GetFlag6() ? BoosterX.Modules.Common.Utils.Hardware.DateTimeManager.CreateCpuNameModel(cpuNameModel, input1, (MarginKind)1) : null);
		BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService hardwareSensorService = BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService.Create(dateTimeManager, null, null);
		AmdCoSessionService amdCoSessionService = null;
		amdCoSessionService = new AmdCoSessionService(null, null, async (CommandModel4 commandModel445, CancellationToken cancellationTo45P1) => hardwareSensorService != null && AmdRuntimeHelper.IsValidCpuNameModel(cpuNameModel) && (await hardwareSensorService.ResolveReasonModel3Async(commandModel445, cpuNameModel, cancellationTo45P1)).Status == BlockedMode4.Accepted, delegate
		{
			CoreController36 coreController = FirmwareIntentServiceHelper.ResolveCoreController36(AmdPboRecoveryHelper.QueryWmi(), null);
			SessionIdModel sessionIdModel = amdCoSessionService.GetSessionIdModel();
			bool isEnabled = amdCoSessionService.Validate() && amdCoSessionService.GetText2() == "AutoCO" && sessionIdModel != null && sessionIdModel.Active && sessionIdModel.SessionId.HasValue && !sessionIdModel.RebootRequired && !sessionIdModel.PendingTransactionId.HasValue;
			return coreController.GetReadOnlyList().FirstOrDefault((string value17) => !isEnabled || value17 != "AmdPboProductStartupCurveOptimizerPending");
		});
		amdCoSessionService.ApplyCpuNameModel(cpuNameModel, input1, () => (AmdCoSessionService2.FormatText(cpuNameModel, input1) != null) ? new AmdCoD5ReadOnlyService().ResolveCpuIdentityModel2(cpuNameModel, input1, AmdPboHardwareQualificationService.Validate(), null) : new AmdCoD5ReadOnlyService().ResolveCpuIdentityModel4(cpuNameModel, input1, null), async delegate(CommandModel4 commandModel448, CancellationToken cancellationTo48P1)
		{
			if (!AmdRuntimeHelper.IsValidCpuNameModel(cpuNameModel))
			{
				return new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
				{
					Status = BlockedMode4.Blocked,
					Reason = "LiveIdentityMismatch"
				};
			}
			BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService hardwareSensorService2 = BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService.Create((amdCoSessionService.GetText2() == "AutoCO") ? BoosterX.Modules.Common.Utils.Hardware.DateTimeManager.CreateCpuNameModel(cpuNameModel, input1, (MarginKind)1) : BoosterX.Modules.Common.Utils.Hardware.DateTimeManager.Create(AmdCoSessionService2.GetText2(), DateTime.UtcNow, cpuNameModel), null, null);
			return (hardwareSensorService2 != null) ? (await hardwareSensorService2.ResolveReasonModel3Async(commandModel448, cpuNameModel, cancellationTo48P1)) : new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
			{
				Status = BlockedMode4.Blocked,
				Reason = "HardwareReviewMissing"
			};
		}, (string value49) => AmdCoSessionService2.FormatText2(cpuNameModel, input1, value49) ?? nameModel.GetText(), () => CoreUtility10.IsValidIMarker(new MarkerService2()));
		return amdCoSessionService;
	}

	internal static AmdCoFirstWriteService ResolveAmdCoFirstWriteService(CoreModel coreModel, AutoCoTelemetryService autoCoTelemetryService, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		if (nameModel == null)
		{
			nameModel = NameModelHelper.GetNameModel();
		}
		MarkerService2 markerService2 = new MarkerService2();
		BoosterX.Modules.Common.Utils.Hardware.DateTimeManager dateTimeManager = (CapabilityUnavailableHelper.IsValidCoreModel(coreModel) ? BoosterX.Modules.Common.Utils.Hardware.DateTimeManager.Create(coreModel.GetGuid().ToString(), DateTime.UtcNow, coreModel.GetCpuNameModel()) : null);
		BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService hardwareSensorService = BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService.Create(dateTimeManager, null, delegate
		{
			VersionModel12 versionModel = markerService2.GetVersionModel12();
			return versionModel == null || versionModel.SessionId != coreModel.GetGuid() || !versionModel.CommandAttempted;
		});
		return new AmdCoFirstWriteService(markerService2, async (CommandModel4 commandModel43, CpuNameModel cpuNameModel3P1, CancellationToken cancellationTo3P2) => (hardwareSensorService == null || !AmdRuntimeHelper.IsValidCpuNameModel(cpuNameModel3P1)) ? new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
		{
			Status = BlockedMode4.Blocked,
			Reason = "LiveIdentityMismatch"
		} : (await hardwareSensorService.ResolveReasonModel3Async(commandModel43, cpuNameModel3P1, cancellationTo3P2)), null, null, null, () => FirmwareIntentServiceHelper.ResolveCoreController36(AmdPboRecoveryHelper.QueryWmi(), null).GetText(), (CpuNameModel3 cpuNameModel34, CancellationToken cancellationTo4P1) => autoCoTelemetryService.ResolveUnknownFirmwareOrRuntimeStateModeManagerAsync(ResolveCoreModel2(coreModel), cancellationTo4P1), (string value5, CancellationToken cancellationTo5P1) => autoCoTelemetryService.FormatTextAsync(ResolveCoreModel2(coreModel), value5, cancellationTo5P1), ExceptionHandler._exceptionHandler, () => new AmdCoD5ReadOnlyService().ResolveCpuIdentityModel2(coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), AmdPboHardwareQualificationService.Validate(), null), AmdCoSessionService2.SerializeJsonCoreModel);
	}

	internal static CoreModel2 ResolveCoreModel2(CoreModel coreModel)
	{
		CoreModel2 coreModel2 = new CoreModel2();
		coreModel2.SetGuid(coreModel.GetGuid());
		coreModel2.Core = coreModel.Core;
		coreModel2.SetNumber2(coreModel.Command.GetControlModel().Margin);
		coreModel2.SetAmdAutoCoOption((AmdAutoCoOption)0);
		return coreModel2;
	}

	internal static AutoCoTelemetryService ResolveAutoCoTelemetryService(CoreModel coreModel, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		return ResolveAutoCoTelemetryServiceCpuNameModel(coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), nameModel);
	}

	internal static CoreModel2 ResolveCoreModel2NormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input, int count)
	{
		CoreModel2 coreModel = new CoreModel2();
		coreModel.SetGuid(Guid.NewGuid());
		coreModel.Core = input.GetReadOnlyList().Single((NormalizedCoreIndexModel normalizedCore43) => normalizedCore43.NormalizedCoreIndex == count);
		coreModel.SetAmdAutoCoOption((AmdAutoCoOption)0);
		return coreModel;
	}

	internal static AutoCoTelemetryService ResolveAutoCoTelemetryServiceCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		if (nameModel == null)
		{
			nameModel = NameModelHelper.GetNameModel();
		}
		Lazy<CpuSetTopologyService> lazy = new Lazy<CpuSetTopologyService>(() => CpuSetTopologyService.Create(input1));
		return new AutoCoTelemetryService(input1, new XmlService3(), new ActiveSessionService(), () => WorkerStopTimeoutService.ResolveDateTimeManager2(TimeSpanManager._duration, null), nameModel.GetFunc(), (GroupModel groupModel13) => lazy.Value.ResolveDateTimeManager5(groupModel13), delegate
		{
			NameModel19 nameModel2 = new NameModel19();
			nameModel2.Name = cpuNameModel.CpuName;
			nameModel2.SetText(cpuNameModel.GetText());
			nameModel2.SetInt32(cpuNameModel.GetNullable());
			nameModel2.SetInt322(cpuNameModel.GetNullable2());
			nameModel2.SetInt323(cpuNameModel.GetNullable3());
			nameModel2.SetInt324(cpuNameModel.GetNullable4());
			return AmdCpuStabilityService.ResolveSingleManager3(nameModel2);
		}, null, nameModel.GetText, delegate
		{
			if (lazy.IsValueCreated)
			{
				lazy.Value.Dispose();
			}
		}, ExceptionHandler._exceptionHandler, ApplyCancellationTokenAsync);
	}

	private static Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		return LibreHardwareService.ResolveDateTimeManager4Async(LibreHardwareService.GetDateTimeManager4, delegate
		{
		}, TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(5.0), cancellationToken);
	}

	internal static Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> ResolveReadOnlyList(AmdCoSessionService amdCoSessionService, CpuNameModel cpuNameModel, IReadOnlyList<CSummitCPUModeManager> items)
	{
		if (amdCoSessionService == null)
		{
			throw new ArgumentNullException("service");
		}
		CSummitCPUModeManager cSummitCPUModeManager2 = (items ?? Array.Empty<CSummitCPUModeManager>()).FirstOrDefault((CSummitCPUModeManager cSummitCPUMode30) => cSummitCPUMode30.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore);
		CSummitCPUModeManager cSummitCPUModeManager = (items ?? Array.Empty<CSummitCPUModeManager>()).FirstOrDefault((CSummitCPUModeManager cSummitCPUMode31) => cSummitCPUMode31.GetAmdPboControl() == AmdPboControl.CurveOptimizerAllCore);
		string text = BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel);
		return async delegate(IReadOnlyList<ControlModel> items34, CancellationToken cancellationTo34P1)
		{
			ControlModelManager[] items35 = (items34 ?? Array.Empty<ControlModel>()).Select((ControlModel controlModel35) => MixedCoVectorHelper.ResolveControlModelManagerControlModel(controlModel35, (controlModel35.Control == (MarginKind)0) ? cSummitCPUModeManager : cSummitCPUModeManager2)).ToArray();
			return await amdCoSessionService.RunSynchronizedAsync(text, items35, cancellationTo34P1);
		};
	}

	internal static Func<CoreModel2, CancellationToken, Task<ClassificationModel>> ResolveCoreModel2CpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		if (input1 == null)
		{
			throw new ArgumentNullException("topology");
		}
		if (nameModel == null)
		{
			nameModel = NameModelHelper.GetNameModel();
		}
		NameModel19 nameModel3 = new NameModel19();
		nameModel3.Name = cpuNameModel?.CpuName;
		nameModel3.SetText(cpuNameModel?.GetText());
		nameModel3.SetInt32(cpuNameModel?.GetNullable());
		nameModel3.SetInt322(cpuNameModel?.GetNullable2());
		nameModel3.SetInt323(cpuNameModel?.GetNullable3());
		nameModel3.SetInt324(cpuNameModel?.GetNullable4());
		NameModel19 nameModel2 = nameModel3;
		return async delegate(CoreModel2 coreModel219, CancellationToken cancellationTo19P1)
		{
			using CpuSetTopologyService @object = CpuSetTopologyService.Create(input1);
			using AutoCoTelemetryService autoCoTelemetryService = new AutoCoTelemetryService(input1, new XmlService3(), new ActiveSessionService(), () => WorkerStopTimeoutService.ResolveDateTimeManager2(TimeSpanManager._duration, null), nameModel.GetFunc(), selector5: nameModel.GetText, selector3: @object.ResolveDateTimeManager5, selector4: () => AmdCpuStabilityService.ResolveSingleManager3(nameModel2), timeSpanManager4: null, callback: null, exceptionHandler: null, selector6: ApplyCancellationTokenAsync);
			string text = await autoCoTelemetryService.FormatTextAsync(coreModel219, AmdPboRecoveryHelper.QueryWmi(), cancellationTo19P1);
			if (text != null)
			{
				return new ClassificationModel
				{
					Classification = BoosterX.Core.PassedMode.InfrastructureFailure,
					Status = PassedMode2.TelemetryInsufficient,
					Reason = text
				};
			}
			return await autoCoTelemetryService.ResolveClassificationModelAsync(coreModel219, cancellationTo19P1);
		};
	}

	internal static Func<CoreModel2, CancellationToken, Task<ClassificationModel>> CreateCoreModel2(AmdCoSessionService amdCoSessionService, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		Func<CoreModel2, CancellationToken, Task<ClassificationModel>> factory = ResolveCoreModel2CpuNameModel(cpuNameModel, input2, nameModel);
		return async delegate(CoreModel2 coreModel239, CancellationToken cancellationTo39P1)
		{
			string text = amdCoSessionService.FormatTextBoolean(enabled: false);
			if (text != null)
			{
				return new ClassificationModel
				{
					Classification = BoosterX.Core.PassedMode.InfrastructureFailure,
					Reason = text
				};
			}
			ClassificationModel classificationModel = await factory(coreModel239, cancellationTo39P1);
			text = amdCoSessionService.FormatTextBoolean(enabled: false);
			return (text != null) ? new ClassificationModel
			{
				Classification = BoosterX.Core.PassedMode.InfrastructureFailure,
				Reason = text
			} : classificationModel;
		};
	}

	internal static VersionModel15 ResolveVersionModel15(AmdCoSessionService amdCoSessionService, bool flag, int count2, AlgorithmVersionModel algorithmVersionModel)
	{
		VersionModel15 versionModel = new VersionModel15();
		versionModel.SetString(() => (amdCoSessionService.Validate2() && !(amdCoSessionService.GetText2() != "AutoCO")) ? amdCoSessionService.FormatText("AutoCO") : "AmdCoSessionRecoveryRequired");
		versionModel.SetText(amdCoSessionService.GetText());
		versionModel.SetDateTime(amdCoSessionService.GetDateTime());
		IReadOnlyList<int> @int;
		if (!flag)
		{
			IReadOnlyList<int> readOnlyList = Array.Empty<int>();
			@int = readOnlyList;
		}
		else
		{
			IReadOnlyList<int> readOnlyList = new BoosterX.Core.SingleItemReadOnlyList<int>(count2);
			@int = readOnlyList;
		}
		versionModel.SetInt32(@int);
		versionModel.SetFlag4(flag);
		versionModel.SetNumber(flag ? 8 : (algorithmVersionModel?.Count13 ?? 128));
		versionModel.SetTimeSpan((amdCoSessionService.GetTimeSpan() > TimeSpan.Zero) ? amdCoSessionService.GetTimeSpan() : (flag ? TimeSpan.FromMinutes(10.0) : TimeSpan.FromHours(2.0)));
		return versionModel;
	}

	internal static AmdAutoCoService ResolveAmdAutoCoService(AmdCoSessionService amdCoSessionService, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2, bool flag3, int count4, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel, AlgorithmVersionModel algorithmVersionModel, Func<string> selector)
	{
		if (algorithmVersionModel == null)
		{
			algorithmVersionModel = AlgorithmVersionModelHelper.ResolveAlgorithmVersionModel(AmdAutoCoPreset.Recommended).ResolveAlgorithmVersionModel(AmdPboProductBlockBusyHelper.ResolveControlModel2CpuNameModel(cpuNameModel, AmdPboControl.CurveOptimizerPerCore, null, null, flag4: false, null).Range, AmdAutoCoStartStrategy.Standard, flag2: false, null);
		}
		algorithmVersionModel.RunAction();
		if (nameModel == null)
		{
			nameModel = NameModelHelper.GetNameModel();
		}
		VersionModel15 versionModel = ResolveVersionModel15(amdCoSessionService, flag3, count4, algorithmVersionModel);
		return new AmdAutoCoService(new ScreenPassedService(algorithmVersionModel.ResolveAmdAutoCoSearchPolicyService(flag3)), (IReadOnlyList<ControlModel> items55, CancellationToken cancellationTo55P1) => amdCoSessionService.ResolveGuidManagerAsync(items55, cancellationTo55P1, flag2: true), CreateCoreModel2(amdCoSessionService, cpuNameModel, input2, nameModel), new SessionService(), AmdPboRecoveryHelper.QueryWmi, () => WmiQueryHelper12.ResolveValidationEnvironmentModel(input2), new AmdProfileService(), Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "autoco-result.json"), delegate
		{
			amdCoSessionService.FormatTextBoolean(enabled: false);
			return amdCoSessionService.GetBootIdentityModel2();
		}, versionModel, null, null, algorithmVersionModel, selector, (IReadOnlyList<ControlModel> items58, CancellationToken cancellationTo58P1) => amdCoSessionService.CancelOperationAsync(items58, cancellationTo58P1, flag2: true));
	}
}
