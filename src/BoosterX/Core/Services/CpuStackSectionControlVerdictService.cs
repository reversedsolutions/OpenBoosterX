using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CpuStackSectionControlVerdictService : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "control-verdict";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionControlVerdict", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionControlVerdictDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		Task<GuidManager4> task = manufacturerModelManager.GetTask4();
		Task<ManufacturerModel> task2 = manufacturerModelManager.GetTask();
		Task<IdModelManager> task3 = manufacturerModelManager.GetTask2();
		Task<IReadOnlyList<SourceModel2>> task4 = manufacturerModelManager.GetTask3();
		Task<DisplayVersionModel> task5 = manufacturerModelManager.GetTask5();
		Task<ErrorModel2> task6 = manufacturerModelManager.GetTask6();
		await Task.WhenAll(task, task2, task3, task4, task5, task6).ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		GuidManager4 guidManager = await task.ConfigureAwait(continueOnCapturedContext: false);
		ManufacturerModel manufacturerModel = await task2.ConfigureAwait(continueOnCapturedContext: false);
		IdModelManager idModelManager = await task3.ConfigureAwait(continueOnCapturedContext: false);
		IReadOnlyList<SourceModel2> items = await task4.ConfigureAwait(continueOnCapturedContext: false);
		DisplayVersionModel displayVersionModel = await task5.ConfigureAwait(continueOnCapturedContext: false);
		ErrorModel2 errorModel = await task6.ConfigureAwait(continueOnCapturedContext: false);
		bool flag = ManufacturerModelHelper2.IsValidManufacturerModel(manufacturerModel, items);
		int num = idModelManager.GetReadOnlyList().Count((IdModel3 idModel33) => idModel33.GetFlag());
		bool flag2 = guidManager.CreateBoolean((TitleKind2)1);
		bool flag3 = guidManager.CreateBoolean((TitleKind2)4);
		bool enabled = guidManager.CreateBoolean((TitleKind2)8);
		bool flag4 = guidManager.CreateBoolean((TitleKind2)16);
		bool num2 = guidManager.CreateTitleModel("ppm.autonomous-mode")?.Validate() ?? false;
		SourcesModel2 sourcesModel = manufacturerModelManager.GetSourcesModel2();
		bool value;
		bool value2 = num2 | (value = errorModel.GetNullable5().GetValueOrDefault() || errorModel.GetNullable11().GetValueOrDefault());
		bool flag5 = errorModel.GetNullable6().GetValueOrDefault() || errorModel.GetNullable7().GetValueOrDefault() || errorModel.GetNullable8().GetValueOrDefault();
		TitleModel titleModel = guidManager.CreateTitleModel("ppm.heterogeneous-policy");
		List<TitleModel15> list = new List<TitleModel15>(5);
		LocalizedText localizedText = ResolveLocalizedText(flag2, value2, flag, sourcesModel.GetSourcesKind());
		string text = ((flag || (guidManager.CreateTitleModel("ppm.autonomous-mode")?.Validate() ?? false)) ? "CpuStackVerdictSharedFrequencyDetail" : "CpuStackVerdictPolicyWithoutVendorDetail");
		bool? flag6 = flag2;
		BoosterX.Core.ArrayReadOnlyList<string> items2 = new BoosterX.Core.ArrayReadOnlyList<string>(new string[3]
		{
			"PowrProf processor policy",
			"CPUID capability",
			flag ? "vendor PnP/service evidence" : "no target vendor evidence"
		});
		bool? flag7 = value;
		list.Add(ResolveTitleModel15String("control.frequency-performance", "CpuStackVerdictFrequencyPerformance", localizedText, text, flag6, flag, LowMode.High, items2, null, flag7));
		list.Add(ResolveTitleModel15String("control.idle-cstates", "CpuStackVerdictIdleCstates", ResolveLocalizedText(enabled: false, null, flag, sourcesModel.GetSourcesKind2()), "CpuStackVerdictIdleDetail", null, flag, LowMode.Unknown, new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "No interpreted idle policy", "ObservedBehaviorProvider pending" }), null, null));
		list.Add(ResolveTitleModel15String("control.core-parking", "CpuStackVerdictCoreParking", ResolveLocalizedText(flag3, null, flag, sourcesModel.GetSourcesKind3()), (idModelManager.GetReadOnlyList().Count > 0) ? "CpuStackVerdictCoreParkingSnapshotDetail" : "CpuStackVerdictCoreParkingUnknownDetail", flag3, flag, flag3 ? LowMode.High : LowMode.Unknown, new BoosterX.Core.ArrayReadOnlyList<string>(new string[2]
		{
			"PowrProf core parking policy",
			"CPU Set snapshot: " + num
		}), null, null));
		list.Add(ResolveTitleModel15(enabled, flag5, flag, titleModel, sourcesModel));
		list.Add(ResolveTitleModel15String("control.power-thermal", "CpuStackVerdictPowerThermal", ResolveLocalizedText(flag4, null, flag, sourcesModel.GetSourcesKind4()), (displayVersionModel.GetNullable2().GetValueOrDefault() || displayVersionModel.GetNullable().GetValueOrDefault()) ? "CpuStackVerdictMobilePowerThermalDetail" : "CpuStackVerdictDesktopPowerThermalDetail", flag4, flag, flag4 ? LowMode.Medium : LowMode.Unknown, new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "PowrProf performance policy", "OEM/firmware identity", "no thermal telemetry" }), null, null));
		List<TitleModel15> items3 = list;
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), items3);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static TitleModel15 ResolveTitleModel15(bool enabled, bool flag, bool flag2, TitleModel titleModel, SourcesModel2 sourcesModel2)
	{
		bool flag3 = titleModel != null && titleModel.GetBoolean2() == false;
		return ResolveTitleModel15String("control.scheduling", "CpuStackVerdictScheduling", ResolveLocalizedText(enabled, flag, flag2, sourcesModel2.GetSourcesKind4()), flag3 ? "CpuStackVerdictSchedulingChangedDetail" : "CpuStackVerdictSchedulingDetail", enabled, flag2, (enabled || flag) ? LowMode.High : LowMode.Unknown, new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "PowrProf scheduling policy", "CPUID scheduling capability", "CPU Set efficiency classes" }), titleModel?.GetBoolean2(), flag);
	}

	private static TitleModel15 ResolveTitleModel15String(string value, string text, LocalizedText localizedText, string text3, bool? flag4, bool flag5, LowMode lowMode, IReadOnlyList<string> items, bool? flag8, bool? flag9)
	{
		LocalizedText localizedText2 = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText3 = LocalizedText.Create(text3, Array.Empty<object>());
		bool? flag10 = (flag5 ? new bool?(true) : null);
		return new TitleModel15(value, localizedText2, localizedText, localizedText3, new CoreController2(flag9, null, flag4, flag10, null, null, null, null, null, flag9: false, null, flag8), lowMode, items.Select(LocalizedText.CreateString).ToArray());
	}

	private static LocalizedText ResolveLocalizedText(bool enabled, bool? flag, bool flag2, SourcesKind sourcesKind)
	{
		return LocalizedText.Create("CpuStackVerdictLayerSummaryFormat", new object[4]
		{
			LocalizedText.Create(enabled ? "CpuStackConfirmed" : "CpuStackVerdictStateNoData", Array.Empty<object>()).GetText3(),
			flag.HasValue ? LocalizedText.Create(flag.Value ? "CpuStackConfiguredOrSupported" : "CpuStackVerdictStateNoData", Array.Empty<object>()).GetText3() : LocalizedText.Create("CpuStackVerdictStateNoData", Array.Empty<object>()).GetText3(),
			LocalizedText.Create(flag2 ? "CpuStackPotential" : "CpuStackVerdictStateNoData", Array.Empty<object>()).GetText3(),
			LocalizedText.Create(FormatText(sourcesKind), Array.Empty<object>()).GetText3()
		});
	}

	private static string FormatText(SourcesKind sourcesKind)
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
