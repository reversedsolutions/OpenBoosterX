using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal sealed class CpuStackSectionIntelService : ManufacturerModelHandler
{
	internal static readonly IReadOnlyList<TitleModel9> _list = new BoosterX.Core.ArrayReadOnlyList<TitleModel9>(new TitleModel9[6]
	{
		new TitleModel9("intel.ppm", "Intel Processor Power Management (intelppm)", "intelppm"),
		new TitleModel9("intel.ppm-provisioning", "Intel PPM Provisioning", "intel ppm provisioning", "intelppmprov"),
		new TitleModel9("intel.ipf", "Intel Innovation Platform Framework (IPF)", "innovation platform framework", "ipf_acpi", "ipf_cpu", "ipf_uf", "ipf_helper"),
		new TitleModel9("intel.dtt", "Intel Dynamic Tuning Technology (DTT/DPTF)", "dynamic tuning technology", "dynamic platform and thermal framework", "dptf_", "esif_"),
		new TitleModel9("intel.apo", "Intel Application Optimization (APO)", "intel application optimization", "intelapo", "apo host service"),
		new TitleModel9("intel.hfi-support", "Intel HFI supporting components", "intel thread director", "thread director optimization", "hardware feedback interface")
	});

	protected internal override bool IsValidManufacturerModel(ManufacturerModel manufacturerModel)
	{
		return manufacturerModel.IsIntelCpu();
	}

	[SpecialName]
	protected internal override IReadOnlyList<TitleModel9> GetTitleModel9()
	{
		return _list;
	}

	[SpecialName]
	public override string GetText()
	{
		return "intel-stack";
	}

	[SpecialName]
	public override LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionIntel", Array.Empty<object>());
	}

	[SpecialName]
	public override LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionIntelDescription", Array.Empty<object>());
	}
}
