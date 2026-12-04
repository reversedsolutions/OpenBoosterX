using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class ManufacturerModelHelper2
{
	public static bool IsValidManufacturerModel(ManufacturerModel manufacturerModel, IReadOnlyList<SourceModel2> items)
	{
		IReadOnlyList<TitleModel9> source;
		if (!manufacturerModel.IsIntelCpu())
		{
			if (!manufacturerModel.IsAmdCpu())
			{
				IReadOnlyList<TitleModel9> readOnlyList = Array.Empty<TitleModel9>();
				source = readOnlyList;
			}
			else
			{
				source = CpuStackSectionAmdService._list;
			}
		}
		else
		{
			source = CpuStackSectionIntelService._list;
		}
		return source.Any((TitleModel9 titleModel97) => items.Select((SourceModel2 sourceModel22) => SourceModelHelper.ResolveSourcesModel(sourceModel22, titleModel97)).Any((SourcesModel sourcesModel5) => sourcesModel5.Validate()));
	}
}
