using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CpuStackSectionCpuTopologyService : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "cpu-topology";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionCpuTopology", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionCpuTopologyDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		ManufacturerModel manufacturerModel = await manufacturerModelManager.GetTask().ConfigureAwait(continueOnCapturedContext: false);
		IdModelManager idModelManager = await manufacturerModelManager.GetTask2().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		int num = ((idModelManager.GetNumber() > 0) ? idModelManager.GetNumber() : manufacturerModel.GetNumber());
		int num2 = ((idModelManager.GetReadOnlyList().Count > 0) ? idModelManager.GetReadOnlyList().Count : ((idModelManager.GetNumber3() > 0) ? idModelManager.GetNumber3() : manufacturerModel.GetNumber2()));
		List<TitleModel15> list = new List<TitleModel15>(4);
		list.Add(ResolveTitleModel15("cpu.model", "CpuStackCpuModel", manufacturerModel.Name));
		list.Add(ResolveTitleModel15("cpu.vendor", "CpuStackCpuVendor", manufacturerModel.Manufacturer));
		LocalizedText localizedText = LocalizedText.Create("CpuStackCoresThreads", Array.Empty<object>());
		LocalizedText localizedText2 = ((num <= 0 || num2 <= 0) ? LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()) : LocalizedText.Create("CpuStackCoreThreadFormat", new object[2] { num, num2 }));
		LocalizedText localizedText3 = ((idModelManager.GetText3() == null) ? null : LocalizedText.CreateString(idModelManager.GetText3()));
		CoreController2 coreController;
		if (num > 0 && num2 > 0)
		{
			bool? flag = true;
			coreController = new CoreController2(null, flag);
		}
		else
		{
			coreController = CoreController2.GetInstance();
		}
		list.Add(new TitleModel15("cpu.cores-threads", localizedText, localizedText2, localizedText3, coreController));
		LocalizedText localizedText4 = LocalizedText.Create("CpuStackProcessorPackages", Array.Empty<object>());
		LocalizedText localizedText5 = ((idModelManager.GetNumber2() > 0) ? LocalizedText.CreateString(idModelManager.GetNumber2().ToString()) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		CoreController2 coreController2;
		if (idModelManager.GetNumber2() <= 0)
		{
			coreController2 = CoreController2.GetInstance();
		}
		else
		{
			bool? flag = true;
			coreController2 = new CoreController2(null, flag);
		}
		list.Add(new TitleModel15("cpu.packages", localizedText4, localizedText5, null, coreController2));
		List<TitleModel15> list2 = list;
		IReadOnlyList<IdModel3> readOnlyList = idModelManager.GetReadOnlyList();
		if (readOnlyList.Count == 0)
		{
			list2.Add(new TitleModel15("cpu.heterogeneous", LocalizedText.Create("CpuStackHeterogeneousArchitecture", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), LocalizedText.CreateString(idModelManager.GetText()), CoreController2.GetInstance()));
			list2.Add(new TitleModel15("cpu.efficiency-classes", LocalizedText.Create("CpuStackEfficiencyClasses", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), null, CoreController2.GetInstance()));
		}
		else
		{
			var source = readOnlyList.GroupBy((IdModel3 idModel33) => (idModel33.GetUInt16(), idModel33.GetByte2())).Select((IGrouping<(ushort, byte), IdModel3> grouping4) => new
			{
				Key = grouping4.Key,
				EfficiencyClass = grouping4.First().GetByte3(),
				ThreadCount = grouping4.Count(),
				SchedulingClasses = grouping4.Select((IdModel3 idModel35) => idModel35.GetByte4()).Distinct().OrderBy((byte data6) => data6)
					.ToArray()
			}).ToArray();
			int num3 = source.Select(input7 => input7.EfficiencyClass).Distinct().Count();
			bool flag2 = num3 > 1;
			LocalizedText localizedText6 = LocalizedText.Create("CpuStackHeterogeneousArchitecture", Array.Empty<object>());
			LocalizedText localizedText7 = LocalizedText.Create(flag2 ? "CpuStackHeterogeneousSupported" : "CpuStackHeterogeneousNotSupported", Array.Empty<object>());
			LocalizedText localizedText8 = LocalizedText.Create("CpuStackHeterogeneousEvidenceDetail", Array.Empty<object>());
			CoreController2 coreController3 = new CoreController2();
			coreController3.SetBoolean(flag2);
			list2.Add(new TitleModel15("cpu.heterogeneous", localizedText6, localizedText7, localizedText8, coreController3));
			LocalizedText localizedText9 = LocalizedText.Create("CpuStackEfficiencyClasses", Array.Empty<object>());
			LocalizedText localizedText10 = LocalizedText.CreateString(num3.ToString());
			bool? flag = true;
			list2.Add(new TitleModel15("cpu.efficiency-classes", localizedText9, localizedText10, null, new CoreController2(null, flag)));
			foreach (var item in source.GroupBy(input8 => input8.EfficiencyClass).OrderBy(grouping9 => grouping9.Key))
			{
				int num4 = item.Sum(input10 => input10.ThreadCount);
				string text = string.Join(", ", item.SelectMany(input11 => input11.SchedulingClasses).Distinct().OrderBy((byte data12) => data12));
				string value = $"cpu.efficiency-class.{item.Key}";
				LocalizedText localizedText11 = LocalizedText.Create("CpuStackEfficiencyClassTitleFormat", new object[1] { item.Key });
				LocalizedText localizedText12 = LocalizedText.Create("CpuStackCoreThreadFormat", new object[2]
				{
					item.Count(),
					num4
				});
				LocalizedText localizedText13 = LocalizedText.Create("CpuStackSchedulingClassesFormat", new object[1] { text });
				flag = true;
				list2.Add(new TitleModel15(value, localizedText11, localizedText12, localizedText13, new CoreController2(null, flag)));
			}
		}
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), list2);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static TitleModel15 ResolveTitleModel15(string value, string text, string text2)
	{
		bool flag = !string.IsNullOrWhiteSpace(text2);
		LocalizedText localizedText = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText2 = (flag ? LocalizedText.CreateString(text2) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		CoreController2 coreController;
		if (!flag)
		{
			coreController = CoreController2.GetInstance();
		}
		else
		{
			bool? flag2 = true;
			coreController = new CoreController2(null, flag2);
		}
		return new TitleModel15(value, localizedText, localizedText2, null, coreController);
	}
}
