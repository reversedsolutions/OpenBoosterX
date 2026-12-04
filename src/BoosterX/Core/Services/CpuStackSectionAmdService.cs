using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal sealed class CpuStackSectionAmdService : ManufacturerModelHandler
{
	internal static readonly IReadOnlyList<TitleModel9> _list = new BoosterX.Core.ArrayReadOnlyList<TitleModel9>(new TitleModel9[6]
	{
		new TitleModel9("amd.ppm", "AMD Processor Power Management (amdppm)", "amdppm"),
		new TitleModel9("amd.ppm-provisioning", "AMD PPM Provisioning", "amd ppm provisioning", "amdppmprov"),
		new TitleModel9("amd.pmf", "AMD Platform Management Framework (PMF)", "amd platform management framework", "amdpmf"),
		new TitleModel9("amd.micropep", "AMD MicroPEP", "amd micro pep", "amdmicropep", "amdpep"),
		new TitleModel9("amd.3d-vcache", "AMD 3D V-Cache Performance Optimizer", "3d v-cache performance optimizer", "amd3dvcache", "3dvcache"),
		new TitleModel9("amd.hetero", "AMD Heterogeneous / OEM Provisioning", "amd hetero", "amdhetero", "amd oem provisioning", "amdppmoem")
	});

	protected internal override bool IsValidManufacturerModel(ManufacturerModel manufacturerModel)
	{
		return manufacturerModel.IsAmdCpu();
	}

	[SpecialName]
	protected internal override IReadOnlyList<TitleModel9> GetTitleModel9()
	{
		return _list;
	}

	[SpecialName]
	public override string GetText()
	{
		return "amd-stack";
	}

	[SpecialName]
	public override LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionAmd", Array.Empty<object>());
	}

	[SpecialName]
	public override LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionAmdDescription", Array.Empty<object>());
	}
}
