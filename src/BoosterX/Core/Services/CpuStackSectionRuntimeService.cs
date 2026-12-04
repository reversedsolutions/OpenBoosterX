using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CpuStackSectionRuntimeService : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "runtime";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionRuntime", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionRuntimeDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		IdModelManager idModelManager = await manufacturerModelManager.GetTask2().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		List<TitleModel15> list = new List<TitleModel15>();
		if (idModelManager.GetReadOnlyList().Count > 0)
		{
			IdModel3[] array = idModelManager.GetReadOnlyList().Where((IdModel3 idModel33) => idModel33.GetFlag()).ToArray();
			LocalizedText localizedText = LocalizedText.Create("CpuStackParkedProcessors", Array.Empty<object>());
			LocalizedText localizedText2 = LocalizedText.Create("CpuStackParkedCountFormat", new object[2]
			{
				array.Length,
				idModelManager.GetReadOnlyList().Count
			});
			CoreController2 coreController = new CoreController2();
			coreController.SetBoolean9(array.Length != 0);
			list.Add(new TitleModel15("runtime.parked-count", localizedText, localizedText2, null, coreController));
			LocalizedText localizedText3 = LocalizedText.Create("CpuStackParkedProcessorList", Array.Empty<object>());
			LocalizedText localizedText4 = ((array.Length == 0) ? LocalizedText.Create("CpuStackNone", Array.Empty<object>()) : LocalizedText.CreateString(string.Join(", ", array.Select((IdModel3 idModel34) => idModel34.GetText()))));
			bool? flag = array.Length != 0;
			list.Add(new TitleModel15("runtime.parked-list", localizedText3, localizedText4, null, new CoreController2(null, null, null, null, null, null, null, null, flag)));
			string value = string.Join("; ", idModelManager.GetReadOnlyList().GroupBy((IdModel3 idModel35) => new
			{
				EfficiencyClass = idModel35.GetByte3(),
				SchedulingClass = idModel35.GetByte4()
			}).OrderBy(grouping6 => grouping6.Key.EfficiencyClass)
				.ThenBy(grouping7 => grouping7.Key.SchedulingClass)
				.Select(grouping8 => $"E{grouping8.Key.EfficiencyClass}/S{grouping8.Key.SchedulingClass}: {grouping8.Count()}"));
			LocalizedText localizedText5 = LocalizedText.Create("CpuStackCpuSetClasses", Array.Empty<object>());
			LocalizedText localizedText6 = LocalizedText.CreateString(value);
			flag = true;
			list.Add(new TitleModel15("runtime.cpu-set-classes", localizedText5, localizedText6, null, new CoreController2(null, flag)));
		}
		else
		{
			list.Add(new TitleModel15("runtime.parked-count", LocalizedText.Create("CpuStackParkedProcessors", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), LocalizedText.CreateString(idModelManager.GetText()), CoreController2.GetInstance()));
		}
		if (idModelManager.GetReadOnlyList2().Count > 0)
		{
			uint num = idModelManager.GetReadOnlyList2().Min((NumberModel2 numberModel29) => numberModel29.GetUInt322());
			uint num2 = idModelManager.GetReadOnlyList2().Max((NumberModel2 numberModel210) => numberModel210.GetUInt322());
			uint num3 = idModelManager.GetReadOnlyList2().Min((NumberModel2 numberModel211) => numberModel211.GetUInt323());
			uint num4 = idModelManager.GetReadOnlyList2().Max((NumberModel2 numberModel212) => numberModel212.GetUInt323());
			uint num5 = idModelManager.GetReadOnlyList2().Max((NumberModel2 numberModel213) => numberModel213.GetUInt32());
			string value2 = string.Join("; ", idModelManager.GetReadOnlyList2().Select((NumberModel2 numberModel214) => $"P{numberModel214.Number}: {numberModel214.GetUInt322()}/{numberModel214.GetUInt323()}/{numberModel214.GetUInt32()} MHz, idle {numberModel214.GetUInt325()}/{numberModel214.GetUInt324()}"));
			list.Add(new TitleModel15("runtime.current-mhz", LocalizedText.Create("CpuStackCurrentPerformance", Array.Empty<object>()), LocalizedText.Create("CpuStackMhzRangeFormat", new object[2] { num, num2 }), LocalizedText.Create("CpuStackProcessorPerformanceApiDetail", Array.Empty<object>()), new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true)));
			list.Add(new TitleModel15("runtime.mhz-limit", LocalizedText.Create("CpuStackPerformanceLimit", Array.Empty<object>()), LocalizedText.Create("CpuStackMhzRangeFormat", new object[2] { num3, num4 }), null, new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true)));
			list.Add(new TitleModel15("runtime.maximum-mhz", LocalizedText.Create("CpuStackMaximumFrequency", Array.Empty<object>()), LocalizedText.Create("CpuStackMhzValueFormat", new object[1] { num5 }), null, new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true)));
			list.Add(new TitleModel15("runtime.processor-details", LocalizedText.Create("CpuStackPerProcessorDetails", Array.Empty<object>()), LocalizedText.CreateString(value2), null, new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true)));
		}
		else
		{
			list.Add(new TitleModel15("runtime.current-mhz", LocalizedText.Create("CpuStackCurrentPerformance", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), LocalizedText.CreateString(idModelManager.GetText2()), CoreController2.GetInstance()));
		}
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), list);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}
}
