using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class CpuObservedBehaviorSectionProvider : ISourcesModelProvider, ICpuCapabilitiesSection
{
	private readonly SourcesModel2 _sourcesModel2;

	public CpuObservedBehaviorSectionProvider()
		: this(new SourcesModel2())
	{
	}

	internal CpuObservedBehaviorSectionProvider(SourcesModel2 sourcesModel2)
	{
		_sourcesModel2 = sourcesModel2 ?? new SourcesModel2();
	}

	[SpecialName]
	public string GetText()
	{
		return "observed-behavior";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionObservedBehavior", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionObservedBehaviorDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	[SpecialName]
	[CompilerGenerated]
	public SourcesModel2 GetSourcesModel2()
	{
		return _sourcesModel2;
	}

	SourcesModel2 ISourcesModelProvider.GetSourcesModel2()
	{

		return this.GetSourcesModel2();
	}

	public Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		SourcesModel2 sourcesModel = manufacturerModelManager.GetSourcesModel2() ?? GetSourcesModel2();
		return Task.FromResult(new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), new BoosterX.Core.ArrayReadOnlyList<TitleModel15>(new TitleModel15[6]
		{
			ResolveTitleModel15SourcesModel2(sourcesModel),
			ResolveTitleModel153(sourcesModel),
			ResolveTitleModel152(sourcesModel),
			ResolveTitleModel155(sourcesModel),
			ResolveTitleModel154(sourcesModel),
			ResolveTitleModel156(sourcesModel)
		})));
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static TitleModel15 ResolveTitleModel15(string value, string text, SourcesKind sourcesKind, string text3)
	{
		string value2 = sourcesKind switch
		{
			(SourcesKind)1 => "CpuStackObservedStateObserved",
			(SourcesKind)2 => "CpuStackObservedStateNotObserved",
			(SourcesKind)3 => "CpuStackObservedStateFixed",
			(SourcesKind)4 => "CpuStackObservedStateInsufficientData",
			(SourcesKind)5 => "CpuStackUnavailable",
			(SourcesKind)6 => "CpuStackNotSupported",
			_ => "CpuStackUnknown",
		};
		CoreController2 coreController;
		switch (sourcesKind)
		{
		default:
			coreController = new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true);
			break;
		case (SourcesKind)1:
		{
			bool? flag = true;
			coreController = new CoreController2(null, null, null, null, null, null, null, null, flag);
			break;
		}
		case (SourcesKind)2:
		{
			bool? flag = false;
			coreController = new CoreController2(null, null, null, null, null, null, null, null, flag);
			break;
		}
		case (SourcesKind)3:
		{
			bool? flag = true;
			coreController = new CoreController2(null, null, null, null, null, null, null, null, flag);
			break;
		}
		}
		CoreController2 coreController2 = coreController;
		return new TitleModel15(value, LocalizedText.Create(text, Array.Empty<object>()), LocalizedText.Create(value2, Array.Empty<object>()), (sourcesKind == (SourcesKind)0) ? LocalizedText.Create("CpuStackObservedBehaviorPendingDetail", Array.Empty<object>()) : LocalizedText.Create("CpuStackObservedBehaviorEvidenceDetail", Array.Empty<object>()), coreController2, (sourcesKind != 0) ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString((sourcesKind == (SourcesKind)0) ? "No low-level telemetry in this read-only snapshot" : text3)), sourcesKind);
	}

	private static TitleModel15 ResolveTitleModel15SourcesModel2(SourcesModel2 sourcesModel2)
	{
		ReasonModel17 reasonModel = sourcesModel2.GetReasonModel17();
		if (reasonModel == null)
		{
			return ResolveTitleModel15("observed.frequency-scaling", "CpuStackObservedFrequencyScaling", sourcesModel2.GetSourcesKind(), "ObservedBehaviorProvider");
		}
		return new TitleModel15("observed.frequency-scaling", LocalizedText.Create("CpuStackObservedFrequencyScaling", Array.Empty<object>()), LocalizedText.Create(FormatTextSourcesKind(sourcesModel2.GetSourcesKind()), Array.Empty<object>()), LocalizedText.Create("CpuStackObservedFrequencyDetailFormat", new object[7]
		{
			FormatText2(reasonModel.GetNullable()),
			FormatText2(reasonModel.GetNullable2()),
			FormatText2(reasonModel.GetNullable3()),
			FormatText2(reasonModel.GetNullable4()),
			reasonModel.GetNumber(),
			reasonModel.GetNumber2(),
			reasonModel.Reason
		}), ResolveCoreController2(sourcesModel2.GetSourcesKind()), sourcesModel2.GetReasonModel8()?.GetLowMode() ?? LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString(reasonModel.Source ?? "APERF/MPERF")), sourcesModel2.GetSourcesKind());
	}

	private static TitleModel15 ResolveTitleModel152(SourcesModel2 sourcesModel2)
	{
		ReasonModel13 reasonModel = sourcesModel2.GetReasonModel13();
		if (reasonModel == null)
		{
			return ResolveTitleModel15("observed.core-parking", "CpuStackObservedCoreParking", sourcesModel2.GetSourcesKind3(), "ObservedBehaviorProvider");
		}
		LocalizedText localizedText = LocalizedText.Create("CpuStackObservedCoreParking", Array.Empty<object>());
		LocalizedText localizedText2 = LocalizedText.Create(FormatTextSourcesKind(sourcesModel2.GetSourcesKind3()), Array.Empty<object>());
		object[] obj = new object[6]
		{
			reasonModel.GetNumber2(),
			reasonModel.GetNumber3(),
			null,
			null,
			null,
			null
		};
		int? nullable = reasonModel.GetNullable();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_00a2;
			}
		}
		obj2 = "-";
		goto IL_00a2;
		IL_00d0:
		object obj3;
		obj[3] = obj3;
		obj[4] = reasonModel.GetNumber();
		obj[5] = reasonModel.Reason;
		return new TitleModel15("observed.core-parking", localizedText, localizedText2, LocalizedText.Create("CpuStackObservedParkingDetailFormat", obj), ResolveCoreController2(sourcesModel2.GetSourcesKind3()), sourcesModel2.GetReasonModel8()?.GetLowMode() ?? LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("GetSystemCpuSetInformation time series")), sourcesModel2.GetSourcesKind3());
		IL_00a2:
		obj[2] = obj2;
		nullable = reasonModel.GetNullable2();
		if (nullable.HasValue)
		{
			obj3 = nullable.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_00d0;
			}
		}
		obj3 = "-";
		goto IL_00d0;
	}

	private static TitleModel15 ResolveTitleModel153(SourcesModel2 sourcesModel2)
	{
		ReasonModel20 reasonModel = sourcesModel2.GetReasonModel20();
		if (reasonModel == null)
		{
			return new TitleModel15("observed.hardware-autonomous", LocalizedText.Create("CpuStackObservedHardwareAutonomous", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), LocalizedText.Create("CpuStackObservedBehaviorPendingDetail", Array.Empty<object>()), new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true));
		}
		LocalizedText localizedText = LocalizedText.Create("CpuStackObservedHardwareAutonomous", Array.Empty<object>());
		LocalizedText localizedText2 = LocalizedText.CreateString(reasonModel.GetText() ?? "-");
		object[] obj = new object[12]
		{
			FormatTextBoolean(reasonModel.GetNullable()),
			FormatTextBoolean(reasonModel.GetNullable2()),
			FormatTextBoolean(reasonModel.GetNullable3()),
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		byte? nullable = reasonModel.GetNullable4();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_0150;
			}
		}
		obj2 = "-";
		goto IL_0150;
		IL_020c:
		object obj3;
		obj[7] = obj3;
		nullable = reasonModel.GetNullable9();
		object obj4;
		if (nullable.HasValue)
		{
			obj4 = nullable.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_023b;
			}
		}
		obj4 = "-";
		goto IL_023b;
		IL_017f:
		object obj5;
		obj[4] = obj5;
		nullable = reasonModel.GetNullable6();
		object obj6;
		if (nullable.HasValue)
		{
			obj6 = nullable.GetValueOrDefault().ToString();
			if (obj6 != null)
			{
				goto IL_01ae;
			}
		}
		obj6 = "-";
		goto IL_01ae;
		IL_023b:
		obj[8] = obj4;
		nullable = reasonModel.GetNullable10();
		object obj7;
		if (nullable.HasValue)
		{
			obj7 = nullable.GetValueOrDefault().ToString();
			if (obj7 != null)
			{
				goto IL_026b;
			}
		}
		obj7 = "-";
		goto IL_026b;
		IL_029b:
		object obj8;
		obj[10] = obj8;
		obj[11] = reasonModel.Reason;
		LocalizedText localizedText3 = LocalizedText.Create("CpuStackObservedAutonomousDetailFormat", obj);
		bool? nullable2 = reasonModel.GetNullable();
		bool? flag = reasonModel.GetNullable2().HasValue || reasonModel.GetNullable3().HasValue;
		bool? nullable3 = reasonModel.GetNullable2();
		bool? nullable4 = reasonModel.GetNullable3();
		bool flag2 = !reasonModel.GetNullable2().HasValue;
		return new TitleModel15("observed.hardware-autonomous", localizedText, localizedText2, localizedText3, new CoreController2(nullable2, flag, null, null, null, null, nullable3, nullable4, null, flag2), reasonModel.GetNullable2().HasValue ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString(reasonModel.Source ?? "CPUID / PawnIO")));
		IL_026b:
		obj[9] = obj7;
		nullable = reasonModel.GetNullable11();
		if (nullable.HasValue)
		{
			obj8 = nullable.GetValueOrDefault().ToString();
			if (obj8 != null)
			{
				goto IL_029b;
			}
		}
		obj8 = "-";
		goto IL_029b;
		IL_01ae:
		obj[5] = obj6;
		nullable = reasonModel.GetNullable7();
		object obj9;
		if (nullable.HasValue)
		{
			obj9 = nullable.GetValueOrDefault().ToString();
			if (obj9 != null)
			{
				goto IL_01dd;
			}
		}
		obj9 = "-";
		goto IL_01dd;
		IL_0150:
		obj[3] = obj2;
		nullable = reasonModel.GetNullable5();
		if (nullable.HasValue)
		{
			obj5 = nullable.GetValueOrDefault().ToString();
			if (obj5 != null)
			{
				goto IL_017f;
			}
		}
		obj5 = "-";
		goto IL_017f;
		IL_01dd:
		obj[6] = obj9;
		nullable = reasonModel.GetNullable8();
		if (nullable.HasValue)
		{
			obj3 = nullable.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_020c;
			}
		}
		obj3 = "-";
		goto IL_020c;
	}

	private static TitleModel15 ResolveTitleModel154(SourcesModel2 sourcesModel2)
	{
		BoosterX.Core.ReasonModel3 reasonModel = sourcesModel2.GetReasonModel3();
		if (reasonModel == null)
		{
			return ResolveTitleModel15("observed.power-plan-influence", "CpuStackObservedPowerPlanInfluence", sourcesModel2.GetSourcesKind4(), "ObservedBehaviorProvider");
		}
		return new TitleModel15("observed.power-plan-influence", LocalizedText.Create("CpuStackObservedPowerPlanInfluence", Array.Empty<object>()), LocalizedText.Create(FormatTextReasonKind2(sourcesModel2.GetReasonKind2()), Array.Empty<object>()), LocalizedText.CreateString(FormatText(reasonModel)), new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true), sourcesModel2.GetReasonModel8()?.GetLowMode() ?? LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString((reasonModel.GetPowerModeMode() == PowerModeMode.PowerMode) ? "PowerRegisterForEffectivePowerModeNotifications + APERF/MPERF A/B" : "Temporary power scheme EPP + APERF/MPERF A/B")), sourcesModel2.GetSourcesKind4(), sourcesModel2.GetReasonKind2());
	}

	private static string FormatText(BoosterX.Core.ReasonModel3 reasonModel3)
	{
		string text;
		string[] array;
		object obj;
		if (reasonModel3.GetDoubleHandler6() != null && reasonModel3.GetDoubleHandler62() != null)
		{
			text = ((reasonModel3.GetReadOnlyList().Count == 0) ? "none" : string.Join(", ", reasonModel3.GetReadOnlyList().Select((GuidManager2 guidManager23) => $"{guidManager23.GetText()}: {guidManager23.GetUInt32()} -> {guidManager23.GetUInt322()}/{guidManager23.GetUInt323()}")));
			array = new string[48];
			array[0] = $"CPU Power Policy Test. Method: {reasonModel3.GetPowerModeMode()}. ";
			array[1] = "Personality: ";
			array[2] = SystemManagerHelper12.ResolveLocalizedText(reasonModel3.GetNullable5()).GetText3();
			array[3] = ". Original scheme: ";
			Guid? nullable = reasonModel3.GetNullable6();
			if (nullable.HasValue)
			{
				obj = nullable.GetValueOrDefault().ToString("D");
				if (obj != null)
				{
					goto IL_00d3;
				}
			}
			obj = "-";
			goto IL_00d3;
		}
		return reasonModel3.Reason;
		IL_00d3:
		array[4] = (string)obj;
		array[5] = ". Settings: ";
		array[6] = text;
		array[7] = ". ";
		array[8] = reasonModel3.Reason;
		array[9] = " Best Efficiency: ratio ";
		array[10] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable2());
		array[11] = ", effective ";
		array[12] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable());
		array[13] = " MHz, ramp ";
		array[14] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable4());
		array[15] = "%, noise ";
		array[16] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable3());
		array[17] = "%, load ";
		array[18] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable5());
		array[19] = "%, parked ";
		array[20] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable6());
		array[21] = ", CPPC desired ";
		array[22] = FormatTextDouble(reasonModel3.GetDoubleHandler6().GetNullable7());
		array[23] = ", ";
		array[24] = $"samples {reasonModel3.GetDoubleHandler6().GetNumber()}, cores {reasonModel3.GetDoubleHandler6().GetNumber2()}. ";
		array[25] = "Best Performance: ratio ";
		array[26] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable2());
		array[27] = ", effective ";
		array[28] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable());
		array[29] = " MHz, ramp ";
		array[30] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable4());
		array[31] = "%, noise ";
		array[32] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable3());
		array[33] = "%, load ";
		array[34] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable5());
		array[35] = "%, parked ";
		array[36] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable6());
		array[37] = ", CPPC desired ";
		array[38] = FormatTextDouble(reasonModel3.GetDoubleHandler62().GetNullable7());
		array[39] = ", ";
		array[40] = $"samples {reasonModel3.GetDoubleHandler62().GetNumber()}, cores {reasonModel3.GetDoubleHandler62().GetNumber2()}. ";
		array[41] = "Difference ";
		array[42] = FormatTextDouble(reasonModel3.GetNullable3());
		array[43] = "%, core consistency ";
		array[44] = FormatTextDouble(reasonModel3.GetNullable4());
		array[45] = "%, ";
		array[46] = $"preferences confirmed: {reasonModel3.GetFlag2()}, workload comparable: {reasonModel3.GetFlag3()}, ";
		array[47] = $"restore confirmed: {reasonModel3.GetFlag4()}.";
		return string.Concat(array);
	}

	private static string FormatTextReasonKind2(ReasonKind2 reasonKind2)
	{
		switch (reasonKind2)
		{
		default:
			return "CpuStackUnknown";
		case (ReasonKind2)2:
		case (ReasonKind2)3:
			return "CpuStackPowerPolicyFailed";
		case (ReasonKind2)4:
			return "CpuStackPowerPolicyLow";
		case (ReasonKind2)5:
			return "CpuStackPowerPolicyMedium";
		case (ReasonKind2)6:
			return "CpuStackPowerPolicyHigh";
		}
	}

	private static string FormatTextDouble(double? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString("F2");
	}

	private static TitleModel15 ResolveTitleModel155(SourcesModel2 sourcesModel2)
	{
		ReasonModel11 reasonModel115 = sourcesModel2.Sources.FirstOrDefault((ReasonModel11 reasonModel114) => reasonModel114.Id == "deep-idle-residency");
		if (reasonModel115 == null)
		{
			return ResolveTitleModel15("observed.deep-idle", "CpuStackObservedDeepIdle", sourcesModel2.GetSourcesKind2(), "Deep idle residency counters");
		}
		return new TitleModel15("observed.deep-idle", LocalizedText.Create("CpuStackObservedDeepIdle", Array.Empty<object>()), LocalizedText.Create(FormatTextSourcesKind(sourcesModel2.GetSourcesKind2()), Array.Empty<object>()), LocalizedText.CreateString(reasonModel115.Reason), new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true), reasonModel115.GetLowMode(), new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString(reasonModel115.Name)), sourcesModel2.GetSourcesKind2());
	}

	private static TitleModel15 ResolveTitleModel156(SourcesModel2 sourcesModel2)
	{
		ReasonModel8 reasonModel116 = sourcesModel2.GetReasonModel8();
		if (reasonModel116 == null)
		{
			return new TitleModel15("observed.session-quality", LocalizedText.Create("CpuStackObservedSessionQuality", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), null, new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true));
		}
		LocalizedText localizedText = LocalizedText.Create("CpuStackObservedSessionQuality", Array.Empty<object>());
		LocalizedText localizedText2 = LocalizedText.Create("CpuStackConfidenceValueFormat", new object[1] { FormatTextLowMode(reasonModel116.GetLowMode()) });
		object[] obj = new object[9]
		{
			reasonModel116.GetNumber(),
			reasonModel116.GetNumber2(),
			reasonModel116.GetAmount(),
			reasonModel116.GetAmount2(),
			null,
			null,
			null,
			null,
			null
		};
		double? nullable = reasonModel116.GetNullable();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString("F1");
			if (obj2 != null)
			{
				goto IL_015f;
			}
		}
		obj2 = "-";
		goto IL_015f;
		IL_015f:
		obj[4] = obj2;
		obj[5] = reasonModel116.GetNumber3();
		obj[6] = reasonModel116.GetNumber4();
		obj[7] = reasonModel116.GetNumber5();
		obj[8] = reasonModel116.Reason;
		LocalizedText localizedText3 = LocalizedText.Create("CpuStackObservedQualityDetailFormat", obj);
		bool? flag = true;
		return new TitleModel15("observed.session-quality", localizedText, localizedText2, localizedText3, new CoreController2(null, flag), reasonModel116.GetLowMode(), sourcesModel2.Sources.Select((ReasonModel11 reasonModel115) => LocalizedText.CreateString(reasonModel115.Name + ": " + SystemManagerService.FormatTextAvailableMode(reasonModel115.GetAvailableMode()))).ToArray());
	}

	private static CoreController2 ResolveCoreController2(SourcesKind sourcesKind)
	{
		switch (sourcesKind)
		{
		default:
			return new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true);
		case (SourcesKind)1:
		{
			bool? flag = true;
			return new CoreController2(null, null, null, null, null, null, null, null, flag);
		}
		case (SourcesKind)2:
		{
			bool? flag = false;
			return new CoreController2(null, null, null, null, null, null, null, null, flag);
		}
		case (SourcesKind)3:
		{
			bool? flag = true;
			return new CoreController2(null, null, null, null, null, null, null, null, flag);
		}
		}
	}

	private static string FormatText2(double? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F1");
			if (obj != null)
			{
				goto IL_002b;
			}
		}
		obj = "-";
		goto IL_002b;
		IL_002b:
		return (string)obj;
	}

	private static string FormatTextBoolean(bool? enabled)
	{
		if (!enabled.HasValue)
		{
			return LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()).GetText3();
		}
		return LocalizedText.Create(enabled.Value ? "CpuStackYes" : "CpuStackNo", Array.Empty<object>()).GetText3();
	}

	private static string FormatTextLowMode(LowMode lowMode)
	{
		return LocalizedText.Create(lowMode switch
		{
			LowMode.Low => "CpuStackConfidenceLow",
			LowMode.Medium => "CpuStackConfidenceMedium",
			LowMode.High => "CpuStackConfidenceHigh",
			_ => "CpuStackConfidenceUnknown",
		}, Array.Empty<object>()).GetText3();
	}

	private static string FormatTextSourcesKind(SourcesKind sourcesKind)
	{
		return sourcesKind switch
		{
			(SourcesKind)1 => "CpuStackObservedStateObserved",
			(SourcesKind)2 => "CpuStackObservedStateNotObserved",
			(SourcesKind)3 => "CpuStackObservedStateFixed",
			(SourcesKind)4 => "CpuStackObservedStateInsufficientData",
			(SourcesKind)5 => "CpuStackUnavailable",
			(SourcesKind)6 => "CpuStackNotSupported",
			_ => "CpuStackUnknown",
		};
	}
}
