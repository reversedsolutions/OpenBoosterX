using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdStartupGuardHelper2
{
	internal static string FormatText(AmdPboControl amdPboControl)
	{
		return amdPboControl switch
		{
			AmdPboControl.Ppt => "PMTV00540104/PptObserved@0x0C", 
			AmdPboControl.Tdc => "PMTV00540104/TdcObserved@0x24", 
			AmdPboControl.Edc => "PMTV00540104/EdcObserved@0xF8", 
			_ => null, 
		};
	}

	internal static bool IsValidAmdPboControl(AmdPboControl amdPboControl)
	{
		if ((uint)(amdPboControl - 6) <= 1u)
		{
			return true;
		}
		return false;
	}

	internal static string FormatTextAmdPboControl(AmdPboControl amdPboControl)
	{
		return amdPboControl switch
		{
			AmdPboControl.Ppt => "PPT", 
			AmdPboControl.Tdc => "TDC", 
			AmdPboControl.Edc => "EDC", 
			AmdPboControl.ThermalLimit => LocalizationService.GetString("AmdPboProductThermal"), 
			AmdPboControl.Scalar => "Scalar", 
			AmdPboControl.BoostOverride => LocalizationService.GetString("AmdPboProductBoostOverride"), 
			AmdPboControl.CurveOptimizerAllCore => "Curve Optimizer (all-core)", 
			AmdPboControl.CurveOptimizerPerCore => "Curve Optimizer (per-core)", 
			_ => amdPboControl.ToString(), 
		};
	}

	internal static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			if (!value.StartsWith("AmdPbo", StringComparison.Ordinal))
			{
				return value;
			}
			return LocalizationService.GetString(value);
		}
		return null;
	}

	internal static string FormatTextDouble(double? value, string text)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return $"{value.Value:0.#} {text}".TrimEnd();
	}

	internal static string FormatText2(AmdPboControl amdPboControl, bool flag)
	{
		if (!flag)
		{
			if (amdPboControl != AmdPboControl.Edc)
			{
				return "AmdPboObservedReasonUnavailable";
			}
			return "AmdPboObservedReasonNoVerifier";
		}
		return null;
	}

	internal static IReadOnlyList<ToolTipModel> ResolveToolTipModel(IReadOnlyList<CSummitCPUModeManager> items, UnknownNoReliableReaderServiceManager input1, IReadOnlyDictionary<AmdPboControl, int> map)
	{
		List<ToolTipModel> list = new List<ToolTipModel>();
		foreach (CSummitCPUModeManager cSummitCPUModeManager in (items ?? Array.Empty<CSummitCPUModeManager>()).Where((CSummitCPUModeManager cSummitCPUMode5) => !IsValidAmdPboControl(cSummitCPUMode5.GetAmdPboControl())))
		{
			UnknownNoReliableReaderService unknownNoReliableReaderService = input1?.GetReadOnlyList()?.FirstOrDefault((UnknownNoReliableReaderService input13) => input13.GetAmdPboControl() == cSummitCPUModeManager.GetAmdPboControl());
			double? @double = unknownNoReliableReaderService?.GetNullable3();
			int value = 0;
			bool flag = map?.TryGetValue(cSummitCPUModeManager.GetAmdPboControl(), out value) ?? false;
			ToolTipModel toolTipModel = new ToolTipModel();
			toolTipModel.SetAmdPboControl(cSummitCPUModeManager.GetAmdPboControl());
			toolTipModel.Name = FormatTextAmdPboControl(cSummitCPUModeManager.GetAmdPboControl());
			toolTipModel.SetText(cSummitCPUModeManager.GetText());
			toolTipModel.SetTextString(LocalizationService.GetString("AmdPboProductUnknown"));
			toolTipModel.SetText2("AmdPboFirmwareUnknownReason");
			toolTipModel.SetText3(LocalizationService.GetString("AmdPboFirmwareUnknownReason"));
			toolTipModel.SetText4((unknownNoReliableReaderService == null || !unknownNoReliableReaderService.GetNullable2().HasValue) ? LocalizationService.GetString("AmdPboProductNotApplied") : FormatTextDouble(unknownNoReliableReaderService.GetNullable2(), cSummitCPUModeManager.GetText()));
			toolTipModel.SetText5((unknownNoReliableReaderService == null || !unknownNoReliableReaderService.GetNullable2().HasValue) ? "AmdPboProductNotApplied" : null);
			toolTipModel.SetText6(unknownNoReliableReaderService?.GetText2());
			toolTipModel.SetDouble(@double);
			toolTipModel.SetText7(@double.HasValue ? FormatTextDouble(@double.Value, cSummitCPUModeManager.GetText()) : LocalizationService.GetString(FormatText2(cSummitCPUModeManager.GetAmdPboControl(), flag: false)));
			toolTipModel.SetText8(FormatText2(cSummitCPUModeManager.GetAmdPboControl(), @double.HasValue));
			toolTipModel.SetText9(@double.HasValue ? ((string.IsNullOrWhiteSpace(unknownNoReliableReaderService?.GetText3()) || string.Equals(unknownNoReliableReaderService.GetText3(), "Unavailable", StringComparison.Ordinal)) ? FormatText(cSummitCPUModeManager.GetAmdPboControl()) : unknownNoReliableReaderService.GetText3()) : null);
			toolTipModel.SetText10(flag ? FormatTextDouble(value, cSummitCPUModeManager.GetText()) : LocalizationService.GetString("AmdPboProductDesiredNotSet"));
			toolTipModel.SetInt32(flag ? new int?(value) : null);
			toolTipModel.SetText11(flag ? null : "AmdPboProductDesiredNotSet");
			toolTipModel.Status = (cSummitCPUModeManager.GetFlag6() ? LocalizationService.GetString("AmdPboProductAvailable") : LocalizationService.GetString("AmdPboProductNeedsQualification"));
			toolTipModel.SetText12(cSummitCPUModeManager.GetFlag6() ? null : cSummitCPUModeManager.GetText2());
			toolTipModel.ToolTip = (cSummitCPUModeManager.GetFlag6() ? null : FormatTextString(cSummitCPUModeManager.GetText2()));
			toolTipModel.IsEnabled = cSummitCPUModeManager.GetFlag6();
			toolTipModel.SetFlag(cSummitCPUModeManager.GetFlag());
			toolTipModel.SetFlagBoolean(cSummitCPUModeManager.GetFlag2());
			toolTipModel.SetFlag2(cSummitCPUModeManager.GetFlag5());
			toolTipModel.SetFlag3(cSummitCPUModeManager.GetFlag7());
			toolTipModel.SetFlag4(cSummitCPUModeManager.GetFlag9());
			list.Add(toolTipModel);
		}
		return list;
	}

	internal static IReadOnlyList<ValueModel10> ResolveValueModel10(GuidEntry guidEntry)
	{
		object obj;
		if (guidEntry != null)
		{
			obj = guidEntry.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_0015;
			}
		}
		obj = Array.Empty<ValueModel5>();
		goto IL_0015;
		IL_0015:
		return ((IEnumerable<ValueModel5>)obj).Select(delegate(ValueModel5 valueModel56)
		{
			ValueModel10 valueModel57 = new ValueModel10();
			valueModel57.SetAmdPboControl(valueModel56.GetAmdPboControl());
			valueModel57.Value = valueModel56.Value;
			valueModel57.SetFlag(valueModel56.GetFlag2());
			valueModel57.SetText(valueModel56.GetFlag2() ? null : (valueModel56.GetText() ?? "AmdPboProductBlockRuntimeUnqualified"));
			return valueModel57;
		}).ToArray();
	}

	internal static string FormatTextVersionModel17(VersionModel17 versionModel17, ReasonModel16 reasonModel16, CpuNameModel cpuNameModel, IReadOnlyList<CSummitCPUModeManager> items)
	{
		if (versionModel17 == null)
		{
			return "AmdPboProductProfileMissing";
		}
		object obj;
		if (reasonModel16 == null || !reasonModel16.GetFlag())
		{
			if (reasonModel16 != null)
			{
				obj = reasonModel16.Reason;
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			obj = "AmdPboProductProfileMissing";
			goto IL_0041;
		}
		if (versionModel17.SyntheticEvidence)
		{
			return "AmdPboProductSyntheticProfileBlocked";
		}
		Dictionary<string, int> curveOptimizer = versionModel17.CurveOptimizer;
		bool flag;
		if ((flag = curveOptimizer != null && curveOptimizer.Count > 0) && (items == null || !(items.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode11) => cSummitCPUMode11.GetAmdPboControl() == (AmdPboControl)(versionModel17.CurveOptimizer.ContainsKey("all") ? 6 : 7))?.GetFlag6()).GetValueOrDefault()))
		{
			return "AmdPboProductProfileCoPending";
		}
		Dictionary<AmdPboControl, int> controls = versionModel17.Controls;
		if ((controls == null || controls.Count <= 0) && !flag)
		{
			return "AmdPboProductProfileNoExecutable";
		}
		if (versionModel17.Controls.Count == 0)
		{
			return null;
		}
		if (!new HardwareSensorService().ResolveGuidEntry(cpuNameModel, items, versionModel17.Controls.Select(delegate(KeyValuePair<AmdPboControl, int> keyValuePair7)
		{
			ValueModel3 valueModel59 = new ValueModel3();
			valueModel59.SetAmdPboControl(keyValuePair7.Key);
			valueModel59.Value = keyValuePair7.Value;
			return valueModel59;
		})).GetReadOnlyList().All((ValueModel5 valueModel58) => valueModel58.GetFlag2()))
		{
			return "AmdPboProductProfileNoExecutable";
		}
		return null;
		IL_0041:
		return (string)obj;
	}

	internal static string FormatTextBoolean(bool enabled, bool flag, bool flag2, CSummitCPUModeManager cSummitCPUModeManager, bool flag4)
	{
		if (enabled)
		{
			return "AmdPboProductBlockBusy";
		}
		if (flag)
		{
			return "AmdPboProductAutoRecoveryBlocksStart";
		}
		if (!flag2)
		{
			return "AmdPboProductBlockProtocolUnknown";
		}
		object obj;
		if (cSummitCPUModeManager == null || !cSummitCPUModeManager.GetFlag7())
		{
			if (cSummitCPUModeManager != null)
			{
				obj = cSummitCPUModeManager.GetText2();
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			obj = "AmdPboProductCoRuntimeUnqualified";
			goto IL_0041;
		}
		if (!flag4)
		{
			return "AmdPboProductAutoBackendPending";
		}
		return null;
		IL_0041:
		return (string)obj;
	}

	internal static string FormatTextCSummitCPUModeManager(CSummitCPUModeManager cSummitCPUModeManager, bool flag, bool flag2, bool flag3)
	{
		if (flag3)
		{
			return "AmdPboProductBlockBusy";
		}
		if (cSummitCPUModeManager == null)
		{
			return "AmdPboProductBlockProtocolUnknown";
		}
		if (!cSummitCPUModeManager.GetFlag6())
		{
			return cSummitCPUModeManager.GetText2() ?? "AmdPboProductBlockRuntimeUnqualified";
		}
		if (!flag)
		{
			return "AmdPboProductBlockRangeUnknown";
		}
		if (!flag2)
		{
			return "AmdPboProductBlockValueOutOfRange";
		}
		return null;
	}

	internal static string FormatTextCanResumeModel(CanResumeModel canResumeModel, bool flag)
	{
		if (canResumeModel == null || !canResumeModel.CanResume)
		{
			return FormatText3(canResumeModel);
		}
		if (!flag)
		{
			return "AmdPboProductResumeBackendPending";
		}
		return null;
	}

	internal static string FormatText3(CanResumeModel canResumeModel)
	{
		switch (canResumeModel?.GetText())
		{
		default:
			return "AmdPboProductResumeBlocked";
		case "RecoveredCoreTopologyMismatch":
			return "AmdPboProductBlockRangeUnknown";
		case "CurveOptimizerRuntimeUnqualified":
			return "AmdPboProductCoRuntimeUnqualified";
		case "CpuIdentityMismatch":
			return "AmdPboProductResumeIdentityMismatch";
		case null:
		case "NoRecoveredSession":
			return null;
		}
	}

	internal static string FormatTextReasonModel12(ReasonModel12 reasonModel12)
	{
		object obj;
		if (reasonModel12 != null)
		{
			obj = reasonModel12.Reason;
			if (obj != null)
			{
				goto IL_0016;
			}
		}
		obj = "AmdPboProductStartupNotOptedIn";
		goto IL_0016;
		IL_0016:
		return (string)obj;
	}

	internal static bool IsValidReasonModel12(ReasonModel12 reasonModel12, bool flag)
	{
		if (flag)
		{
			if (reasonModel12 == null)
			{
				return false;
			}
			return reasonModel12.State == DisabledMode.ReadyButNotEnabled;
		}
		return false;
	}

	internal static bool Validate(bool enabled, bool flag, bool flag2)
	{
		if (!flag2)
		{
			return enabled || flag;
		}
		return false;
	}

	internal static bool ValidateBoolean(bool enabled, bool flag, int count2)
	{
		if (!(enabled || flag))
		{
			return count2 > 0;
		}
		return true;
	}

	internal static VersionModel17 ResolveVersionModel17(VersionModel17 versionModel17)
	{
		if (versionModel17 == null)
		{
			return null;
		}
		JObject jObject = JObject.Create3(versionModel17);
		jObject["ApplyAtStartupOptIn"] = true;
		return jObject.Compute3<VersionModel17>();
	}

	internal static string FormatTextAmdStartupOption(AmdStartupOption amdStartupOption, string text)
	{
		return amdStartupOption switch
		{
			(AmdStartupOption)6 => "AmdPboProductStartupEmergencyDisabled", 
			(AmdStartupOption)0 => "AmdPboProductStartupDisabledNow", 
			(AmdStartupOption)12 => "AmdPboProductStartupRearmed", 
			(AmdStartupOption)11 => "AmdPboProductStartupRegistered", 
			_ => string.IsNullOrWhiteSpace(text) ? "AmdPboProductStartupRegistrationFailed" : text, 
		};
	}

	internal static bool IsValidReasonModel122(ReasonModel12 reasonModel12)
	{
		return false;
	}

	internal static ReasonModel25 ResolveReasonModel25(VersionModel17 versionModel17)
	{
		return AmdBiosSupportHelper.ResolveReasonModel25(versionModel17, flag: true, flag2: false, flag3: false);
	}

	internal static AmdAutoCoService ResolveAmdAutoCoService(Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> selector, Func<CoreModel2, CancellationToken, Task<ClassificationModel>> selector2, NormalizedCoreIndexModelManager input2, string text3, string text4, Func<ValidationEnvironmentModel> selector3, Func<string> selector4, Func<BootIdentityModel2> selector5, AlgorithmVersionModel algorithmVersionModel)
	{
		return new AmdAutoCoService(new ScreenPassedService(algorithmVersionModel?.ResolveAmdAutoCoSearchPolicyService(enabled: false)), selector, selector2, new SessionService(text3, text4), selector4 ?? new Func<string>(AmdCpuStabilityHelper.QueryWmi), selector3 ?? ((Func<ValidationEnvironmentModel>)(() => WmiQueryHelper12.ResolveValidationEnvironmentModel(input2))), null, null, selector5, null, (text3 == null) ? ((Func<string>)(() => FirmwareIntentServiceHelper.ResolveCoreController36(AmdCpuStabilityHelper.QueryWmi(), null).GetText())) : null, null, algorithmVersionModel);
	}

	internal static string FormatTextAmdWindowsValidationScope(AmdWindowsValidationScope amdWindowsValidationScope)
	{
		return amdWindowsValidationScope switch
		{
			AmdWindowsValidationScope.WindowsRuntimeValidated => "AmdPboProductValidatedRuntime", 
			AmdWindowsValidationScope.WindowsConservativeValidated => "AmdPboProductValidatedConservative", 
			AmdWindowsValidationScope.Failed => "AmdPboProductValidationFailed", 
			_ => "AmdPboProductNeedsValidation", 
		};
	}
}
