using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class SourceModelHelper
{
	public static bool IsValidSourceModel2(SourceModel2 sourceModel2, TitleModel9 titleModel9)
	{
		return ResolveSourcesModel(sourceModel2, titleModel9).GetLowMode() != LowMode.Unknown;
	}

	internal static bool Validate(string value, TitleModel9 titleModel9)
	{
		if (titleModel9 != null && !string.IsNullOrWhiteSpace(value))
		{
			return titleModel9.GetReadOnlyList().Any((string value4) => !string.IsNullOrWhiteSpace(value4) && value.IndexOf(value4, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		return false;
	}

	public static SourcesModel ResolveSourcesModel(SourceModel2 sourceModel2, TitleModel9 titleModel9)
	{
		if (sourceModel2 != null && titleModel9 != null)
		{
			List<string> list = new List<string>();
			int count = 0;
			AddEntry(sourceModel2.ServiceName, titleModel9.GetReadOnlyList(), "service", 4, ref count, list);
			AddEntry(sourceModel2.GetText(), titleModel9.GetReadOnlyList(), "hardware-id", 4, ref count, list);
			AddEntry(sourceModel2.GetText6(), titleModel9.GetReadOnlyList(), "inf", 3, ref count, list);
			AddEntry(sourceModel2.GetText3(), titleModel9.GetReadOnlyList(), "driver-key", 3, ref count, list);
			AddEntry(sourceModel2.InstanceId, titleModel9.GetReadOnlyList(), "pnp-identity", 2, ref count, list);
			AddEntry(sourceModel2.Name, titleModel9.GetReadOnlyList(), "device-name", 2, ref count, list);
			AddEntry(sourceModel2.GetText4(), titleModel9.GetReadOnlyList(), "driver-provider", 2, ref count, list);
			AddEntry(sourceModel2.GetText7(), titleModel9.GetReadOnlyList(), "image-path", 1, ref count, list);
			if (count > 0 && !string.IsNullOrWhiteSpace(sourceModel2.GetText5()))
			{
				list.Add("driver-version");
			}
			if (count > 0 && sourceModel2.Source == PnpDeviceMode.PnpDevice)
			{
				if (sourceModel2.GetNullable2().GetValueOrDefault())
				{
					count++;
					list.Add("pnp-present");
				}
				if (sourceModel2.GetNullable3().GetValueOrDefault())
				{
					list.Add("device-healthy");
				}
			}
			if (count > 0 && sourceModel2.GetNullable4().GetValueOrDefault())
			{
				list.Add("operational");
			}
			LowMode lowMode = ((count >= 4) ? ((count >= 7) ? LowMode.High : LowMode.Medium) : ((count > 0) ? LowMode.Low : LowMode.Unknown));
			LowMode lowMode2 = lowMode;
			SourcesModel sourcesModel = new SourcesModel();
			sourcesModel.SetSourceModel2(sourceModel2);
			sourcesModel.SetLowMode(lowMode2);
			sourcesModel.Sources = list.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
			return sourcesModel;
		}
		return new SourcesModel();
	}

	private static void AddEntry(string value, IReadOnlyList<string> items, string text2, int count3, ref int count4, ICollection<string> items2)
	{
		if (!string.IsNullOrWhiteSpace(value) && items.Any((string value2) => !string.IsNullOrWhiteSpace(value2) && value.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0))
		{
			count4 += count3;
			items2.Add(text2);
		}
	}
}
