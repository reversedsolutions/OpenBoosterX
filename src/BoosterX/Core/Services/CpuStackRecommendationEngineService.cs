using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class CpuStackRecommendationEngineService
{
	private sealed class SubEntry : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			if (sectionsModel.Sections.SelectMany((TitleModel8 titleModel83) => titleModel83.Findings).Any(delegate(TitleModel15 titleModel154)
			{
				if (titleModel154.Id.StartsWith("observed.", StringComparison.Ordinal))
				{
					SourcesKind? nullable = titleModel154.GetNullable();
					return (nullable.GetValueOrDefault() == (SourcesKind)0) & nullable.HasValue;
				}
				return false;
			}))
			{
				yield return ResolveTitleModel15String("recommendations.behavior-unknown", "CpuStackRecommendationBehaviorUnknown", "CpuStackRecommendationBehaviorUnknownValue", "CpuStackRecommendationBehaviorUnknownDetail", LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<string>("ObservedBehaviorProvider pending"), Array.Empty<object>());
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry2 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			TitleModel15 titleModel1521 = ResolveTitleModel15(sectionsModel, "control.frequency-performance");
			TitleModel15 titleModel1522 = ResolveTitleModel15(sectionsModel, "hardware.windows-autonomous-policy");
			TitleModel15 titleModel1523 = ResolveTitleModel15(sectionsModel, "capability.intel-hwp");
			TitleModel15 titleModel1524 = ResolveTitleModel15(sectionsModel, "capability.amd-cppc");
			TitleModel15[] array = sectionsModel.Sections.SelectMany((TitleModel8 titleModel817) => titleModel817.Findings).Where((TitleModel15 titleModel1518) => (titleModel1518.Id.StartsWith("intel.", StringComparison.Ordinal) || titleModel1518.Id.StartsWith("amd.", StringComparison.Ordinal)) && titleModel1518.GetCoreController2().GetNullable4().GetValueOrDefault()).ToArray();
			if (titleModel1521 == null || !titleModel1521.GetCoreController2().GetNullable3().GetValueOrDefault())
			{
				yield break;
			}
			bool flag = (titleModel1523 != null && titleModel1523.GetCoreController2().GetNullable().GetValueOrDefault()) || (titleModel1524?.GetCoreController2().GetNullable().GetValueOrDefault() ?? false);
			bool flag2 = titleModel1522?.GetCoreController2().GetNullable3().GetValueOrDefault() ?? false;
			bool flag3 = array.Length != 0;
			if (flag || flag2 || flag3)
			{
				List<string> list = new List<string>(1) { "Windows PPM configured" };
				if (flag)
				{
					list.Add("CPUID capability");
				}
				if (flag2)
				{
					list.Add("autonomous policy configured");
				}
				if (flag3)
				{
					list.Add("vendor component installed");
				}
				if (array.Any((TitleModel15 titleModel1519) => titleModel1519.GetCoreController2().GetNullable5().GetValueOrDefault()))
				{
					list.Add("vendor component healthy");
				}
				if (array.Any((TitleModel15 titleModel1520) => titleModel1520.GetCoreController2().GetNullable6().GetValueOrDefault()))
				{
					list.Add("vendor component operational");
				}
				yield return ResolveTitleModel15String("recommendations.shared-control", "CpuStackRecommendationSharedControl", "CpuStackRecommendationSharedControlValue", "CpuStackRecommendationSharedControlDetail", LowMode.High, list, Array.Empty<object>());
			}
			if (!flag3)
			{
				yield return ResolveTitleModel15String("recommendations.windows-ppm-direct", "CpuStackRecommendationWindowsPpmDirect", "CpuStackRecommendationWindowsPpmDirectValue", "CpuStackRecommendationWindowsPpmDirectDetail", LowMode.Medium, new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "Windows PPM configured", "no target vendor stack evidence" }), Array.Empty<object>());
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry3 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			TitleModel15 titleModel = ResolveTitleModel15(sectionsModel, "observed.frequency-scaling");
			if (titleModel != null && titleModel.GetNullable().GetValueOrDefault() == (SourcesKind)1)
			{
				yield return ResolveTitleModel15String("recommendations.frequency-scaling-observed", "CpuStackRecommendationFrequencyObserved", "CpuStackRecommendationFrequencyObservedValue", "CpuStackRecommendationFrequencyObservedDetail", titleModel.GetLowMode(), new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "APERF/MPERF time series", "CPU load time series" }), Array.Empty<object>());
			}
			else if (titleModel != null && titleModel.GetNullable().GetValueOrDefault() == (SourcesKind)3)
			{
				yield return ResolveTitleModel15String("recommendations.frequency-near-fixed", "CpuStackRecommendationFrequencyFixed", "CpuStackRecommendationFrequencyFixedValue", "CpuStackRecommendationFrequencyFixedDetail", titleModel.GetLowMode(), new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "APERF/MPERF time series", "sufficient load range" }), Array.Empty<object>());
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry4 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			TitleModel15 titleModel = ResolveTitleModel15(sectionsModel, "ppm.heterogeneous-policy");
			if (titleModel != null && titleModel.GetCoreController2().GetNullable11() == false)
			{
				yield return ResolveTitleModel15String("recommendations.heterogeneous-policy-nondefault", "CpuStackRecommendationHeterogeneousPolicy", "CpuStackRecommendationHeterogeneousPolicyValue", "CpuStackRecommendationHeterogeneousPolicyDetail", LowMode.High, new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "PowerRead*DefaultIndex", "PowerRead*ValueIndex" }), Array.Empty<object>());
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry5 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			TitleModel15[] array = sectionsModel.Sections.SelectMany((TitleModel8 titleModel854) => titleModel854.Findings).Where((TitleModel15 titleModel1555) => titleModel1555.GetCoreController2().GetNullable10().GetValueOrDefault()).ToArray();
			if (array.Length != 0)
			{
				yield return ResolveTitleModel15String("recommendations.group-policy", "CpuStackRecommendationGroupPolicy", "CpuStackRecommendationGroupPolicyValueFormat", "CpuStackRecommendationGroupPolicyDetail", LowMode.High, new BoosterX.Core.ArrayReadOnlyList<string>(new string[2]
				{
					"PowerSettingAccessCheck",
					array.Length.ToString()
				}), new object[1] { array.Length });
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry6 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			TitleModel15 titleModel = ResolveTitleModel15(sectionsModel, "observed.core-parking");
			if (titleModel != null && titleModel.GetNullable().GetValueOrDefault() == (SourcesKind)1)
			{
				yield return ResolveTitleModel15String("recommendations.parking-observed", "CpuStackRecommendationParkingObserved", "CpuStackRecommendationParkingObservedValue", "CpuStackRecommendationParkingObservedDetail", titleModel.GetLowMode(), new BoosterX.Core.SingleItemReadOnlyList<string>("GetSystemCpuSetInformation time series"), Array.Empty<object>());
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry7 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			TitleModel15 titleModel = ResolveTitleModel15(sectionsModel, "observed.hardware-autonomous");
			TitleModel15 titleModel2 = ResolveTitleModel15(sectionsModel, "observed.frequency-scaling");
			if (titleModel != null && titleModel.GetCoreController2().GetNullable7().GetValueOrDefault() && titleModel.GetCoreController2().GetNullable8().GetValueOrDefault() && titleModel2 != null && titleModel2.GetNullable().GetValueOrDefault() == (SourcesKind)1)
			{
				yield return ResolveTitleModel15String("recommendations.autonomous-observed", "CpuStackRecommendationAutonomousObserved", "CpuStackRecommendationAutonomousObservedValue", "CpuStackRecommendationAutonomousObservedDetail", LowMode.High, new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "CPUID capability", "PawnIO read-only request state", "APERF/MPERF time series" }), Array.Empty<object>());
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry8 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			int num = sectionsModel.Sections.Count((TitleModel8 titleModel882) => titleModel882.GetFlag());
			if (num != 0)
			{
				yield return ResolveTitleModel15String("recommendations.incomplete-sources", "CpuStackIncompleteSources", "CpuStackIncompleteSourcesFormat", "CpuStackRefreshForRetry", LowMode.High, new BoosterX.Core.SingleItemReadOnlyList<string>("provider isolation"), new object[1] { num });
			}
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private sealed class SubEntry9 : ITitleModelProvider
	{
		public IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel)
		{
			yield return ResolveTitleModel15String("recommendations.evidence-boundary", "CpuStackEvidenceBoundary", "CpuStackEvidenceBoundaryValue", "CpuStackReadOnlyBoundaryDetail", LowMode.High, new BoosterX.Core.SingleItemReadOnlyList<string>("read-only Windows APIs"), Array.Empty<object>());
		}

		IEnumerable<TitleModel15> ITitleModelProvider.CreateTitleModel15(SectionsModel sectionsModel)
		{

			return this.CreateTitleModel15(sectionsModel);
		}
	}

	private readonly IReadOnlyList<ITitleModelProvider> _list;

	public CpuStackRecommendationEngineService(IReadOnlyList<ITitleModelProvider> items)
	{
		_list = items ?? Array.Empty<ITitleModelProvider>();
	}

	public static CpuStackRecommendationEngineService Create()
	{
		return new CpuStackRecommendationEngineService(new BoosterX.Core.ArrayReadOnlyList<ITitleModelProvider>(new ITitleModelProvider[9]
		{
			new SubEntry2(),
			new SubEntry5(),
			new SubEntry4(),
			new SubEntry3(),
			new SubEntry6(),
			new SubEntry7(),
			new SubEntry(),
			new SubEntry8(),
			new SubEntry9()
		}));
	}

	public TitleModel8 ResolveTitleModel8(SectionsModel sectionsModel)
	{
		List<TitleModel15> list = _list.SelectMany((ITitleModelProvider titleModelProv51) => titleModelProv51.CreateTitleModel15(sectionsModel) ?? Array.Empty<TitleModel15>()).ToList();
		if (list.Count == 0)
		{
			list.Add(new TitleModel15("recommendations.placeholder", LocalizedText.Create("CpuStackRecommendationEngine", Array.Empty<object>()), LocalizedText.Create("CpuStackNoRecommendations", Array.Empty<object>()), null, CoreController2.GetInstance()));
		}
		return new TitleModel8("diagnostics-recommendations", LocalizedText.Create("CpuStackSectionDiagnostics", Array.Empty<object>()), LocalizedText.Create("CpuStackSectionDiagnosticsDescription", Array.Empty<object>()), list);
	}

	public unsafe PowerPlanTitleModel ResolvePowerPlanTitleModel(SectionsModel sectionsModel)
	{
		TitleModel15 titleModel1549 = ResolveTitleModel15(sectionsModel, "control.frequency-performance");
		TitleModel15 titleModel1550 = ResolveTitleModel15(sectionsModel, "hardware.windows-autonomous-policy");
		TitleModel15 titleModel1551 = ResolveTitleModel15(sectionsModel, "observed.frequency-scaling");
		TitleModel15 titleModel1552 = ResolveTitleModel15(sectionsModel, "observed.hardware-autonomous");
		bool flag = titleModel1549?.GetCoreController2().GetNullable3().GetValueOrDefault() ?? false;
		bool num = (titleModel1550 != null && titleModel1550.GetCoreController2().GetNullable3().GetValueOrDefault()) || (titleModel1552 != null && titleModel1552.GetCoreController2().GetNullable7().GetValueOrDefault() && titleModel1552.GetCoreController2().GetNullable8().GetValueOrDefault());
		bool flag2 = sectionsModel.Sections.SelectMany((TitleModel8 titleModel847) => titleModel847.Findings).Where(delegate(TitleModel15 titleModel1548)
		{
			bool flag4;
			if (flag4 = titleModel1548.Id.StartsWith("intel.", StringComparison.Ordinal) || titleModel1548.Id.StartsWith("amd.", StringComparison.Ordinal))
			{
				string id = titleModel1548.Id;
				bool flag5 = ((id == "intel.ppm" || id == "amd.ppm") ? true : false);
				flag4 = !flag5;
			}
			return flag4 && titleModel1548.GetCoreController2().GetNullable4().GetValueOrDefault();
		}).ToArray()
			.Length != 0;
		PowerPlanTitleKind powerPlanTitleKind;
		(string, string) tuple;
		if (num)
		{
			if (!flag2)
			{
				if (!flag)
				{
					goto IL_0134;
				}
				powerPlanTitleKind = (PowerPlanTitleKind)1;
				tuple = ("CpuStackSummaryControlHardware", "CpuStackSummaryControlHardwareDetail");
			}
			else
			{
				powerPlanTitleKind = (PowerPlanTitleKind)3;
				tuple = ("CpuStackSummaryControlMixed", "CpuStackSummaryControlMixedDetail");
			}
		}
		else if (!flag2)
		{
			if (!flag)
			{
				goto IL_0134;
			}
			powerPlanTitleKind = (PowerPlanTitleKind)0;
			tuple = ("CpuStackSummaryControlWindows", "CpuStackSummaryControlWindowsDetail");
		}
		else
		{
			powerPlanTitleKind = (PowerPlanTitleKind)2;
			tuple = ("CpuStackSummaryControlVendor", "CpuStackSummaryControlVendorDetail");
		}
		goto IL_0171;
		IL_0171:
		var (value, value2) = tuple;
		PowerPlanTitleKind2 powerPlanTitleKind3;
		PowerPlanTitleKind2 powerPlanTitleKind2;
		switch (titleModel1551?.GetNullable())
		{
		case (SourcesKind)1:
			powerPlanTitleKind2 = (PowerPlanTitleKind2)0;
			powerPlanTitleKind3 = (PowerPlanTitleKind2)0;
			tuple = ("CpuStackSummaryBehaviorDynamic", "CpuStackSummaryBehaviorDynamicDetail");
			break;
		case (SourcesKind)3:
			powerPlanTitleKind2 = (PowerPlanTitleKind2)1;
			powerPlanTitleKind3 = (PowerPlanTitleKind2)1;
			tuple = ("CpuStackSummaryBehaviorFixed", "CpuStackSummaryBehaviorFixedDetail");
			break;
		case (SourcesKind)4:
			powerPlanTitleKind2 = (PowerPlanTitleKind2)2;
			powerPlanTitleKind3 = (PowerPlanTitleKind2)2;
			tuple = ("CpuStackSummaryBehaviorInsufficient", "CpuStackSummaryBehaviorInsufficientDetail");
			break;
		case (SourcesKind)5:
		case (SourcesKind)6:
			powerPlanTitleKind2 = (PowerPlanTitleKind2)3;
			powerPlanTitleKind3 = (PowerPlanTitleKind2)3;
			tuple = ("CpuStackSummaryBehaviorUnavailable", "CpuStackSummaryBehaviorUnavailableDetail");
			break;
		default:
			powerPlanTitleKind2 = (PowerPlanTitleKind2)4;
			powerPlanTitleKind3 = (PowerPlanTitleKind2)4;
			tuple = ("CpuStackSummaryNotTested", "CpuStackSummaryBehaviorNotTestedDetail");
			break;
		}
		(string, string) tuple3 = tuple;
		string item = tuple3.Item1;
		string item2 = tuple3.Item2;
		TitleModel15 titleModel1553 = ResolveTitleModel15(sectionsModel, "observed.power-plan-influence");
		ReasonKind2? reasonKind = titleModel1553?.GetNullable2();
		ReasonKind2 reasonKind2;
		if (reasonKind.HasValue)
		{
			reasonKind2 = reasonKind.GetValueOrDefault();
		}
		else
		{
			ReasonKind2 reasonKind3;
			switch (titleModel1553?.GetNullable())
			{
			case (SourcesKind)5:
			case (SourcesKind)6:
				reasonKind3 = (ReasonKind2)3;
				break;
			case (SourcesKind)4:
				reasonKind3 = (ReasonKind2)2;
				break;
			default:
				reasonKind3 = (ReasonKind2)0;
				break;
			}
			reasonKind2 = reasonKind3;
		}
		ReasonKind2 reasonKind4 = reasonKind2;
		object obj = reasonKind4 switch
		{
			(ReasonKind2)1 => ("CpuStackSummaryUnknown", "CpuStackSummaryPowerPlanUnknownDetail"),
			(ReasonKind2)2 => ("CpuStackSummaryPowerPlanInsufficient", "CpuStackSummaryPowerPlanInsufficientDetail"),
			(ReasonKind2)3 => ("CpuStackSummaryPowerPlanUnavailable", "CpuStackSummaryPowerPlanUnavailableDetail"),
			(ReasonKind2)4 => ("CpuStackSummaryPowerPlanLow", "CpuStackSummaryPowerPlanLowDetail"),
			(ReasonKind2)5 => ("CpuStackSummaryPowerPlanMedium", "CpuStackSummaryPowerPlanMediumDetail"),
			(ReasonKind2)6 => ("CpuStackSummaryPowerPlanHigh", "CpuStackSummaryPowerPlanHighDetail"),
			_ => ("CpuStackSummaryNotTested", "CpuStackSummaryPowerPlanDetail"),
		};
		string item3 = ((ValueTuple<string, string>*)(&obj))->Item1;
		string item4 = ((ValueTuple<string, string>*)(&obj))->Item2;
		powerPlanTitleKind2 = powerPlanTitleKind3;
		switch (reasonKind4)
		{
		case (ReasonKind2)6:
			tuple = ("CpuStackSummaryRecommendationPowerHigh", "CpuStackSummaryRecommendationPowerHighDetail");
			break;
		case (ReasonKind2)5:
			tuple = ("CpuStackSummaryRecommendationPowerMedium", "CpuStackSummaryRecommendationPowerMediumDetail");
			break;
		default:
		{
			int num2;
			if (powerPlanTitleKind2 != (PowerPlanTitleKind2)1)
			{
				num2 = 4;
			}
			else
			{
				if (reasonKind4 == (ReasonKind2)4)
				{
					tuple = ("CpuStackSummaryRecommendationFixedLow", "CpuStackSummaryRecommendationFixedLowDetail");
					break;
				}
				num2 = 3;
			}
			if (reasonKind4 != (ReasonKind2)4)
			{
				if (num2 == 3)
				{
					tuple = ("CpuStackSummaryRecommendationFixed", "CpuStackSummaryRecommendationFixedDetail");
					break;
				}
				if (num2 == 4)
				{
					if (powerPlanTitleKind2 != 0)
					{
						if ((uint)(powerPlanTitleKind2 - 2) <= 1u)
						{
							tuple = ("CpuStackSummaryRecommendationRetry", "CpuStackSummaryRecommendationRetryDetail");
							break;
						}
					}
					else if ((powerPlanTitleKind == (PowerPlanTitleKind)1 || powerPlanTitleKind == (PowerPlanTitleKind)3) ? true : false)
					{
						tuple = ("CpuStackSummaryRecommendationNormal", "CpuStackSummaryRecommendationNormalDetail");
						break;
					}
					bool flag3 = (uint)(reasonKind4 - 1) <= 2u;
					tuple = ((!flag3) ? ((!flag2) ? ((powerPlanTitleKind != 0) ? ("CpuStackSummaryRecommendationWait", "CpuStackSummaryRecommendationWaitDetail") : ("CpuStackSummaryRecommendationWindows", "CpuStackSummaryRecommendationWindowsDetail")) : ("CpuStackSummaryRecommendationVendor", "CpuStackSummaryRecommendationVendorDetail")) : ("CpuStackSummaryRecommendationRetry", "CpuStackSummaryRecommendationRetryDetail"));
					break;
				}
			}
			tuple = ("CpuStackSummaryRecommendationPowerLow", "CpuStackSummaryRecommendationPowerLowDetail");
			break;
		}
		}
		(string, string) tuple4 = tuple;
		string item5 = tuple4.Item1;
		string item6 = tuple4.Item2;
		PowerPlanTitleModel powerPlanTitleModel = new PowerPlanTitleModel();
		powerPlanTitleModel.SetPowerPlanTitleKind(powerPlanTitleKind);
		powerPlanTitleModel.SetPowerPlanTitleKind2(powerPlanTitleKind3);
		powerPlanTitleModel.SetReasonKind2(reasonKind4);
		powerPlanTitleModel.SetLocalizedText(LocalizedText.Create(value, Array.Empty<object>()));
		powerPlanTitleModel.SetLocalizedText2(LocalizedText.Create(value2, Array.Empty<object>()));
		powerPlanTitleModel.SetLocalizedText3(LocalizedText.Create(item, Array.Empty<object>()));
		powerPlanTitleModel.SetLocalizedText4(LocalizedText.Create(item2, Array.Empty<object>()));
		powerPlanTitleModel.PowerPlanTitle = LocalizedText.Create(item3, Array.Empty<object>());
		powerPlanTitleModel.PowerPlanDetail = LocalizedText.Create(item4, Array.Empty<object>());
		powerPlanTitleModel.RecommendationTitle = LocalizedText.Create(item5, Array.Empty<object>());
		powerPlanTitleModel.RecommendationDetail = LocalizedText.Create(item6, Array.Empty<object>());
		return powerPlanTitleModel;
		IL_0134:
		powerPlanTitleKind = (PowerPlanTitleKind)4;
		tuple = ("CpuStackSummaryUnknown", "CpuStackSummaryControlUnknownDetail");
		goto IL_0171;
	}

	private static TitleModel15 ResolveTitleModel15(SectionsModel sectionsModel, string text)
	{
		return sectionsModel.Sections.SelectMany((TitleModel8 titleModel849) => titleModel849.Findings).FirstOrDefault((TitleModel15 titleModel1514) => string.Equals(titleModel1514.Id, text, StringComparison.Ordinal));
	}

	private static TitleModel15 ResolveTitleModel15String(string value, string text, string text2, string text3, LowMode lowMode, IReadOnlyList<string> items, object[] args)
	{
		LocalizedText localizedText = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText2 = LocalizedText.Create(text2, args);
		LocalizedText localizedText3 = LocalizedText.Create(text3, Array.Empty<object>());
		bool flag = lowMode == LowMode.Unknown;
		return new TitleModel15(value, localizedText, localizedText2, localizedText3, new CoreController2(null, null, null, null, null, null, null, null, null, flag), lowMode, items.Select(LocalizedText.CreateString).ToArray());
	}
}
